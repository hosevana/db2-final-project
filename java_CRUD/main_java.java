// Created 2026-10-11 by hosevana
// Test code to setup connecting to atlas
// last edited: 2026-11-15 by hosevana
// CODE IS WORKING AS OF 2026-11-15
import com.mongodb.client.MongoClient;
import com.mongodb.client.MongoClients;
import com.mongodb.client.MongoCollection;
import com.mongodb.client.MongoDatabase;
import com.mongodb.client.FindIterable;
import com.mongodb.client.model.Filters;
import com.mongodb.client.model.Projections;
import com.mongodb.client.model.Updates;

import org.bson.Document;
import org.bson.conversions.Bson;


import java.util.ArrayList;
import java.util.List;

public class main_java {
    public static void main(String[] args) {
        String db_username = System.getenv("MONGO_USER");
        String db_password = System.getenv("MONGO_PASS");
        String uri = "mongodb+srv://" + db_username + ":" + db_password 
        + "@project-cluster.2a5curs.mongodb.net/";
        try (MongoClient mongoClient = MongoClients.create(uri))
        {
            MongoDatabase db = mongoClient.getDatabase("sample_mflix");
            MongoCollection<Document> collection = db.getCollection("movies");
            db.runCommand(new Document("ping", 1));
            System.out.println("Connected to MongoDB");

            System.out.println("Create");
            Document doc1 = new Document("title", "How to Make an Example Document in MongoDB")
                .append("year", 2028).append("runtime", 500).append("rated", "r")
                .append("metacritic", 4).append("type", "movie");
            collection.insertOne(doc1);
            List<Document> docs = new ArrayList<>();
            Document docTemp = new Document("title", "Short Example, a Short Film")
                .append("year", 2030);
            docs.add(docTemp); 
            docTemp = new Document("title", "Example 2: Electric Boogaloo");
            docs.add(docTemp);
            collection.insertMany(docs);
            
            System.out.println("Read");
            Bson filter = Filters.regex("title", "Example");
            Bson projection = Projections.fields(Projections.excludeId());
            FindIterable<Document> result = collection.find(filter).projection(projection);
            if (result.first() == null)
            {
                System.out.println("No matching documents");
            } else
            {
                for (Document document : result)
                    {
                    System.out.println(document.toJson());
                }
            }

            System.out.println("Movies in 2009 with IMDB score >8.4");
            filter = Filters.and(Filters.eq("year", 2009), Filters.gt("imdb.rating", 8.4));
            projection = Projections.fields(
                Projections.include("title", "year", "imdb.rating"),
                Projections.excludeId()
            );
            result = collection.find(filter).projection(projection);
            if (result.first() == null)
            {
                System.out.println("No matching documents");
            } else
            {
                for (Document document : result)
                    {
                    System.out.println(document.toJson());
                }
            }

            System.out.println("Movies with directors either Christopher Nolan or Stanley Kubrick");
            filter = Filters.or(
                Filters.regex("directors", "Christopher Nolan"), 
                Filters.regex("directors", "Stanely Kubrick")
            );
            projection = Projections.fields(
                Projections.include("title", "directors"),
                Projections.excludeId()
            );
            result = collection.find(filter).projection(projection);
            if (result.first() == null)
            {
                System.out.println("No matching documents");
            } else
            {
                for (Document document : result)
                    {
                    System.out.println(document.toJson());
                }
            }

            System.out.println("Update");

            filter = Filters.eq("title", "Short Example, a Short Film");
            Bson update = Updates.set("title", "Short Example, a Slightly Short Film");
            collection.updateOne(filter, update);
            filter = Filters.regex("title", "Example");
            update = Updates.set("year", 2080);
            collection.updateMany(filter, update);

            filter = Filters.regex("title", "Example");
            projection = Projections.fields(Projections.excludeId());
            result = collection.find(filter).projection(projection);
            if (result.first() == null)
            {
                System.out.println("No matching documents");
            } else
            {
                for (Document document : result)
                    {
                    System.out.println(document.toJson());
                }
            }

            System.out.println("Delete");
            filter = Filters.eq("title", "How to Make an Example Document in MongoDB");
            collection.deleteOne(filter);
            filter = Filters.eq("year", 2080);
            collection.deleteMany(filter);

            filter = Filters.regex("title", "Example");
            result = collection.find(filter).projection(projection);
            if (result.first() == null)
            {
                System.out.println("No matching documents");
            } else
            {
                for (Document document : result)
                    {
                    System.out.println(document.toJson());
                }
            }
            System.exit(0);
        }
    }
}