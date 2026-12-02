# Created 2026-10-11 by hosevana 
# test code to set up connection to atlas
# last edited: 2026-11-30 by nia
# CODE WORKING AS OF 2026-11-30

import os
import asyncio
import json
from pymongo import AsyncMongoClient

username = os.environ.get("MONGO_USER")
password = os.environ.get("MONGO_PASS")

async def main():
    uri = f"mongodb+srv://{username}:{password}@project-cluster.2a5curs.mongodb.net/"
    client = AsyncMongoClient(uri)
    await client.admin.command("ping")
    print("Connected successfully")
    
    db = client["sample_mflix"]
    collection = db["movies"]

    print("Create")
    await collection.insert_one({
        "title": "How to Make an Example Document in MongoDB",
        "year": 2030,
        "runtime": 500,
        "rated": "r",
        "metacritic": 4,
        "type": "movie"
    })
    movie_list = [
        {
            "title": "How to Make an Example Document in MongoDB",
            "year": 2030,
            "runtime": 500,
            "rated": "r",
            "metacritic": 4,
            "type": "movie"
        },
        {
            "title": "Short Example, a Short Film",
            "year": 2030
        },
        {
            "title": "Example 2: Electric Boogaloo"
        }
    ]
    await collection.insert_many(movie_list)

    # read/find
    print("Read")
    # find example movies
    cursor = collection.find({"title": {"$regex": "Example"}}, {"_id": 0})
    if await cursor.to_list(length=1):
        async for document in cursor:
            print(document)
    else:
        print("No matching documents")

    print("Movies in 2009 with IMDB rating > 8.4")
    cursor = collection.find({
        "year": 2009,
        "imdb.rating": {"$gt": 8.4}    
    }, {"_id": 0, "title": 1, "year": 1, "imdb.rating": 1})
    if await cursor.to_list(length=1):
        async for document in cursor:
            print(document)
    else:
        print("No matching documents")

    print("Movies directed by Christopher Nolan or Stanley Kubrick")
    cursor = collection.find({
        "$or": [
            {"directors": {"$regex": "Christopher Nolan"}},
            {"directors": {"$regex": "Stanley Kubrick"}}
        ]
    }, {"_id": 0, "title": 1, "directors": 1})
    if await cursor.to_list(length=1):
        async for document in cursor:
            print(document)
    else:
        print("No matching documents")

    # update
    print("Update")
    query_filter = {"title": "Short Example, a Short Film"}
    update_doc = {"$set": {"title": "Short Example, a Slightly Short Film"}}
    await collection.update_one(query_filter, update_doc)
    
    query_filter = {"title": {"$regex": "Example"}}
    update_doc = {"$set": {"year": 2080}}
    await collection.update_many(query_filter, update_doc)

    cursor = collection.find({"year": 2080}, {"_id": 0})
    if await cursor.to_list(length=1):
        async for document in cursor:
            print(document)
    else:
        print("No matching documents")
    # delete
    print("Delete")
    await collection.delete_one({"title": "How to Make an Example Document in MongoDB"})
    await collection.delete_many({"year": {"$gt": 2028}})
    cursor = collection.find({"year": {"$gt": 2028}}, {"_id": 0})
    if await cursor.to_list(length=1):
        async for document in cursor:
            print(document)
    else:
        print("No matching documents")

    await client.close()

asyncio.run(main())