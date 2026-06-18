import argparse
import hashlib
import mimetypes
import os
from datetime import datetime, timezone
from pathlib import Path

from dotenv import load_dotenv
from minio import Minio
from pymongo import MongoClient, ASCENDING, errors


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

OBS_LAT = float(must("OBS_LAT"))
OBS_LON = float(must("OBS_LON"))


def sha256_file(p: Path) -> str:
    h = hashlib.sha256()
    with p.open("rb") as f:
        for chunk in iter(lambda: f.read(1024 * 1024), b""):
            h.update(chunk)
    return h.hexdigest()


parser = argparse.ArgumentParser()
parser.add_argument("--dir", required=True)
parser.add_argument("--lat", type=float, default=OBS_LAT)
parser.add_argument("--lon", type=float, default=OBS_LON)
args = parser.parse_args()

mongo = MongoClient(f"mongodb://{MONGO_USER}:{MONGO_PASSWORD}@{MONGO_HOST}:{MONGO_PORT}/?authSource=admin")
db = mongo[MONGO_DB]
col = db["audio_files"]
col.create_index([("sha256", ASCENDING)], unique=True)
col.create_index([("objectKey", ASCENDING)], unique=True)

s3 = Minio(MINIO_ENDPOINT, access_key=MINIO_ACCESS_KEY, secret_key=MINIO_SECRET_KEY, secure=False)
if not s3.bucket_exists(MINIO_BUCKET):
    s3.make_bucket(MINIO_BUCKET)

root = Path(args.dir).resolve()
if not root.exists() or not root.is_dir():
    raise SystemExit("Invalid --dir")

files = [p for p in root.rglob("*") if p.is_file()]

uploaded = 0
skipped = 0
failed = 0

for p in files:
    digest = sha256_file(p)
    ext = p.suffix.lower()
    object_key = f"audio/{digest}{ext}"

    if col.count_documents({"sha256": digest}, limit=1) > 0:
        skipped += 1
        continue

    content_type, _ = mimetypes.guess_type(str(p))
    if not content_type:
        content_type = "application/octet-stream"

    try:
        s3.fput_object(MINIO_BUCKET, object_key, str(p), content_type=content_type)
    except Exception:
        failed += 1
        continue

    doc = {
        "bucket": MINIO_BUCKET,
        "objectKey": object_key,
        "originalFileName": p.name,
        "sizeBytes": p.stat().st_size,
        "contentType": content_type,
        "sha256": digest,
        "location": {"lat": args.lat, "lon": args.lon},
        "uploadedAtUtc": datetime.now(timezone.utc),
        "classification": {"status": "pending"},
    }

    try:
        col.insert_one(doc)
        uploaded += 1
    except errors.DuplicateKeyError:
        skipped += 1

print(f"uploaded={uploaded} skipped={skipped} failed={failed} total={len(files)}")
 