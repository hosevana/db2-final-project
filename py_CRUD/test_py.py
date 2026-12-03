# Created 2026-10-11 by hosevana 
# test code to set up connection to atlas
# last edited: 2026-11-30 by nia
# CODE WORKING AS OF 2026-11-30

import os
import asyncio
import json
from pymongo import AsyncMongoClient

# get the environment variables
username = os.environ.get("MONGO_USER")
password = os.environ.get("MONGO_PASS")

async def main():
    # uri connection string
    uri = f"mongodb+srv://{username}:{password}@project-cluster.2a5curs.mongodb.net/"
    client = AsyncMongoClient(uri) # find the client and ping it
    await client.admin.command("ping")
    print("Connected successfully")
    
    # get the database and collection
    db = client["sample_mflix"]
    collection = db["movies"]

    # create commands
    print("Create")
    # python can use json directly, we insert a new document
    await collection.insert_one({
        "title": "How to Make an Example Document in MongoDB",
        "year": 2030,
        "runtime": 500,
        "rated": "r",
        "metacritic": 4,
        "type": "movie"
    })
    # we can also insert a list of json documents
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
    if await cursor.to_list(length=1): # if documents exist, print them
        async for document in cursor:
            print(document)
    else:
        print("No matching documents") # no documents

    # example query
    print("Movies in 2009 with IMDB rating > 8.4")
    # the find queries can be the same or similar to the actual MongoDB queries
    # because python can work with json directly
    cursor = collection.find({
        "year": 2009,
        "imdb.rating": {"$gt": 8.4}    
    }, {"_id": 0, "title": 1, "year": 1, "imdb.rating": 1})
    # the second parameter tells the cursor which fields to print or not print
    # 1 means do print, 0 means dont print
    if await cursor.to_list(length=1):
        async for document in cursor:
            print(document)
    else:
        print("No matching documents")

    # second example query, using $or and json arrays
    print("Movies directed by Christopher Nolan or Stanley Kubrick")
    cursor = collection.find({
        "$or": [
            {"directors": {"$regex": "Christopher Nolan"}},
            {"directors": {"$regex": "Stanley Kubrick"}}
        ]
    }, {"_id": 0, "title": 1, "directors": 1}) # only display title and directors
    if await cursor.to_list(length=1):
        async for document in cursor:
            print(document)
    else:
        print("No matching documents")

    # update commands
    print("Update")
    # use a query filter to determine which records to update
    query_filter = {"title": "Short Example, a Short Film"}
    # tell the update_one/many() commands how to update the records
    # $set will replace the specified value or add a new one if one doesnt already exist
    update_doc = {"$set": {"title": "Short Example, a Slightly Short Film"}}
    await collection.update_one(query_filter, update_doc)
    
    query_filter = {"title": {"$regex": "Example"}}
    update_doc = {"$set": {"year": 2080}}
    await collection.update_many(query_filter, update_doc)

    # prove we update everything
    cursor = collection.find({"year": 2080}, {"_id": 0})
    if await cursor.to_list(length=1):
        async for document in cursor:
            print(document)
    else:
        print("No matching documents")

    # delete commands
    print("Delete")
    # pass a filter to determine what to delete
    await collection.delete_one({"title": "How to Make an Example Document in MongoDB"})
    await collection.delete_many({"year": {"$gt": 2028}})
    # prove we deleted the files
    cursor = collection.find({"year": {"$gt": 2028}}, {"_id": 0})
    if await cursor.to_list(length=1):
        async for document in cursor:
            print(document)
    else:
        print("No matching documents")

    await client.close()

asyncio.run(main())