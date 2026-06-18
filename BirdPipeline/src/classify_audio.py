import argparse
import os
from datetime import datetime, timezone
from io import BytesIO
from pathlib import Path

import requests
from dotenv import load_dotenv
from minio import Minio
from pymongo import MongoClient, ASCENDING


BASE_DIR = Path(__file__).resolve().parents[1]
load_dotenv(BASE_DIR / ".env")


def must(name: str) -> str:
    v = os.getenv(name)
    if v is None or str(v).strip() == "":
        raise SystemExit(f"Missing {name} in .env")
    return v


MONGO_HOST = must("MONGO_HOST")
MONGO_PORT = int(must("MONGO_PORT"))
MONGO_USER = must("MONGO_USER")
MONGO_PASSWORD = must("MONGO_PASSWORD")
MONGO_DB = must("MONGO_DB")

MINIO_ENDPOINT = must("MINIO_ENDPOINT")
MINIO_ACCESS_KEY = must("MINIO_ACCESS_KEY")
MINIO_SECRET_KEY = must("MINIO_SECRET_KEY")
MINIO_BUCKET = must("MINIO_BUCKET")

URL = "https://aves.regoch.net/api/classify"


def extract_predictions(x):
    if isinstance(x, list):
        preds = x
    elif isinstance(x, dict):
        preds = x.get("predictions") or x.get("results") or x.get("classes") or []
    else:
        preds = []

    out = []
    for p in preds:
        if not isinstance(p, dict):
            continue
        taxon_id = p.get("taxonId") or p.get("key") or p.get("id")
        conf = p.get("confidence") or p.get("score") or p.get("probability")
        label = p.get("scientificName") or p.get("name") or p.get("label")
        out.append({"taxonId": taxon_id, "confidence": conf, "label": label, "raw": p})
    return out


def best_prediction(preds):
    if not preds:
        return None

    def cval(p):
        try:
            return float(p.get("confidence"))
        except Exception:
            return -1.0

    return sorted(preds, key=cval, reverse=True)[0]


parser = argparse.ArgumentParser()
parser.add_argument("--limit", type=int, default=50)
args = parser.parse_args()

mongo = MongoClient(f"mongodb://{MONGO_USER}:{MONGO_PASSWORD}@{MONGO_HOST}:{MONGO_PORT}/?authSource=admin")
db = mongo[MONGO_DB]
audio_col = db["audio_files"]
tax_col = db["taxonomy"]
cls_col = db["classifications"]

cls_col.create_index([("audioFileId", ASCENDING)])
cls_col.create_index([("topPrediction.taxonId", ASCENDING)])

s3 = Minio(MINIO_ENDPOINT, access_key=MINIO_ACCESS_KEY, secret_key=MINIO_SECRET_KEY, secure=False)

pending = list(audio_col.find(
    {"classification.status": "pending"},
    {"bucket": 1, "objectKey": 1, "originalFileName": 1, "location": 1}
).limit(args.limit))

done = 0
failed = 0

for item in pending:
    audio_id = item["_id"]
    object_key = item["objectKey"]
    filename = item.get("originalFileName") or "audio"

    try:
        obj = s3.get_object(MINIO_BUCKET, object_key)
        data = obj.read()
        obj.close()
        obj.release_conn()
    except Exception as ex:
        failed += 1
        audio_col.update_one({"_id": audio_id}, {"$set": {"classification": {"status": "failed", "error": str(ex)}}})
        continue

    try:
        r = requests.post(URL, files={"file": (filename, BytesIO(data))}, timeout=180)
        r.raise_for_status()
        resp = r.json()
    except Exception as ex:
        failed += 1
        audio_col.update_one({"_id": audio_id}, {"$set": {"classification": {"status": "failed", "error": str(ex)}}})
        continue

    preds = extract_predictions(resp)
    top = best_prediction(preds)

    taxonomy = None
    if top and top.get("taxonId") is not None:
        taxonomy = tax_col.find_one({"taxonId": top["taxonId"]}, {"_id": 0})

    cls_doc = {
        "audioFileId": audio_id,
        "bucket": MINIO_BUCKET,
        "objectKey": object_key,
        "location": item.get("location"),
        "requestedAtUtc": datetime.now(timezone.utc),
        "classifierUrl": URL,
        "rawResponse": resp,
        "predictions": preds,
        "topPrediction": top,
        "taxonomy": taxonomy,
    }

    res = cls_col.insert_one(cls_doc)

    audio_col.update_one(
        {"_id": audio_id},
        {"$set": {"classification": {"status": "done", "classifiedAtUtc": datetime.now(timezone.utc), "classificationId": res.inserted_id}}}
    )

    done += 1

print(f"done={done} failed={failed} processed={len(pending)}")
