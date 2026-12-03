// Created 2026-10-11 by hosevana
// Test code to setup connecting to atlas
// last edited: 2026-11-30 by nia
// CODE IS WORKING AS OF 2026-11-30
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
        // get environment variables
        String db_username = System.getenv("MONGO_USER");
        String db_password = System.getenv("MONGO_PASS");
        String uri = "mongodb+srv://" + db_username + ":" + db_password 
        + "@project-cluster.2a5curs.mongodb.net/";
        // get client
        try (MongoClient mongoClient = MongoClients.create(uri))
        {
            // get database
            MongoDatabase db = mongoClient.getDatabase("sample_mflix");
            // get collection
            MongoCollection<Document> collection = db.getCollection("movies");
            // ping and connect
            db.runCommand(new Document("ping", 1));
            System.out.println("Connected to MongoDB");

            // create commands
            System.out.println("Create");
            // create a document, which can then be added to the collection
            Document doc1 = new Document("title", "How to Make an Example Document in MongoDB")
                .append("year", 2028).append("runtime", 500).append("rated", "r")
                .append("metacritic", 4).append("type", "movie");
            collection.insertOne(doc1);
            // we can also add lists of documents
            List<Document> docs = new ArrayList<>();
            Document docTemp = new Document("title", "Short Example, a Short Film")
                .append("year", 2030);
            docs.add(docTemp); 
            docTemp = new Document("title", "Example 2: Electric Boogaloo");
            docs.add(docTemp);
            collection.insertMany(docs);
            
            // read commands
            System.out.println("Read");
            // make a filter, this is the query that we use for searching, updating, and deleting
            Bson filter = Filters.regex("title", "Example");
            // a projection tells the returned result to only print the fields specified
            // except for the id, which has to specifically exluced like below
            Bson projection = Projections.fields(Projections.excludeId());
            // returns an interable of documents, using the filter and projection
            FindIterable<Document> result = collection.find(filter).projection(projection);
            if (result.first() == null) // no matching documents
            {
                System.out.println("No matching documents");
            } else
            {
                // loop through the results and print them all as json
                for (Document document : result)
                    {
                    System.out.println(document.toJson());
                }
            }

            // actual query example
            System.out.println("Movies in 2009 with IMDB score > 8.4");
            // search for the necessary query using .and; to only search one condition
            // remove the .and and only inlcude the one part
            filter = Filters.and(Filters.eq("year", 2009),
                Filters.gt("imdb.rating", 8.4));
            // only display the title, year, and imdb rating, not the id
            projection = Projections.fields(
                Projections.include("title", "year", "imdb.rating"),
                Projections.excludeId()
            );
            // return to result using filter and projection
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

            // second query example, using .in
            System.out.println("Movies with directors either Christopher Nolan or Stanley Kubrick");
            filter = Filters.in(
                "directors", "Stanley Kubrick", "Christopher Nolan"
            );
            // only display title and directors
            projection = Projections.fields(
                Projections.include("title", "directors"),
                Projections.excludeId()
            );
            // return to result using filter and projection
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

            // update commands
            System.out.println("Update");
            // make a filter that determines which documents to update
            filter = Filters.eq("title", "Short Example, a Short Film");
            // Bson update variable, tells the .update() command how to replace the field
            Bson update = Updates.set("title", "Short Example, a Slightly Short Film");
            collection.updateOne(filter, update);
            filter = Filters.regex("title", "Example");
            // Updates.set() can insert non existing or replace existing values
            update = Updates.set("year", 2080);
            collection.updateMany(filter, update);

            // prove that we did update the documents by displaying them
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

            // delete commands
            System.out.println("Delete");
            // use filters to delete documents
            filter = Filters.eq("title", "How to Make an Example Document in MongoDB");
            collection.deleteOne(filter);
            filter = Filters.eq("year", 2080);
            collection.deleteMany(filter);

            // prove we did it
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
            // exit the connection
            System.exit(0);
        }
    }
}