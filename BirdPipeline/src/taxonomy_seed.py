import os
import sys
from datetime import datetime, timezone

import requests
from dotenv import load_dotenv
from pymongo import MongoClient, ASCENDING, errors


def get_env_or_fail(name: str) -> str:
    v = os.getenv(name)
    if v is None or str(v).strip() == "":
        raise RuntimeError(f"Missing required environment variable: {name}")
    return v


def mongo_client() -> MongoClient:
    host = get_env_or_fail("MONGO_HOST")
    port = int(get_env_or_fail("MONGO_PORT"))
    user = get_env_or_fail("MONGO_USER")
    password = get_env_or_fail("MONGO_PASSWORD")
    uri = f"mongodb://{user}:{password}@{host}:{port}/?authSource=admin"
    return MongoClient(uri)


def normalize_taxon(raw: dict) -> dict:
    taxon_id = raw.get("key") or raw.get("taxonId") or raw.get("id")
    if taxon_id is None:
        raise ValueError("Missing taxon identifier (key/taxonId/id).")

    return {
        "taxonId": int(taxon_id) if str(taxon_id).isdigit() else taxon_id,
        "scientificName": raw.get("scientificName"),
        "canonicalName": raw.get("canonicalName"),
        "rank": raw.get("rank"),
        "family": raw.get("family"),
        "order": raw.get("order"),
        "source": "https://aves.regoch.net/aves.json",
        "ingestedAtUtc": datetime.now(timezone.utc),
    }


def seed_taxonomy():
    load_dotenv()

    db_name = get_env_or_fail("MONGO_DB")
    client = mongo_client()
    db = client[db_name]
    col = db["taxonomy"]

    try:
        col.create_index([("taxonId", ASCENDING)], unique=True)
    except errors.PyMongoError as ex:
        print(f"Failed to create index: {ex}")
        sys.exit(1)

    existing = col.estimated_document_count()
    if existing > 0:
        print(f"taxonomy already seeded (count={existing}). Skipping.")
        return

    url = "https://aves.regoch.net/aves.json"
    r = requests.get(url, timeout=120)
    r.raise_for_status()
    payload = r.json()

    if not isinstance(payload, list) or len(payload) == 0:
        print("No taxonomy data returned.")
        return

    docs = []
    for raw in payload:
        try:
            docs.append(normalize_taxon(raw))
        except ValueError:
            continue

    inserted = 0
    if docs:
        try:
            res = col.insert_many(docs, ordered=False)
            inserted = len(res.inserted_ids)
        except errors.BulkWriteError as bwe:
            inserted = bwe.details.get("nInserted", 0)

    print(f"taxonomy seeding complete. inserted={inserted}")


if __name__ == "__main__":
    seed_taxonomy()
