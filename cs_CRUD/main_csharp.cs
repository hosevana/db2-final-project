// Created 2026-10-11 by hosevana
// Test code to setup the git and codespaces
// Last edited 2026-12-02 by nia
// code work 2026-12-2

using MongoDB.Driver;
using MongoDB.Bson;

var username = Environment.GetEnvironmentVariable("MONGO_USER");
var password = Environment.GetEnvironmentVariable("MONGO_PASS");

string connectionUri = $"mongodb+srv://{username}:{password}@project-cluster.2a5curs.mongodb.net/";

var settings = MongoClientSettings.FromConnectionString(connectionUri);

// Create a new client and connect to the server
var client = new MongoClient(settings);

try {
    var db = client.GetDatabase("sample_mflix");
    var collection = db.GetCollection<BsonDocument>("movies");
    // ping the console and confirm connection
    var result = db.RunCommand<BsonDocument>(new BsonDocument("ping", 1));
    Console.WriteLine("Pinged your deployment. You successfully connected to MongoDB!");
    Create();
    // create a Bson Document to add to the collection
    var movie = new BsonDocument
    {
        {"title", "How to Make an Example Document in MongoDB"},
        {"year", 2030},
        {"runtime", 500},
        {"rated", "r"},
        {"metacritic", 4},
        {"type", "movie"}
    };
    collection.InsertOne(movie); // add to collection
    // create a list of movies to test inserting many
    List<BsonDocument> movies =
    [
        new BsonDocument
        {
            {"title", "Short Example, a Short Film"},
            {"year", 2030}
        },
        new BsonDocument
        {
            {"title", "Example 2: Electric Boogaloo"}
        },
    ];
    collection.InsertMany(movies);
    // read operations
    Read();
    // create a filter to search through, this is the query
    var filter = Builders<BsonDocument>.Filter
        .Regex("title", "Example");
    // projections tell the result variable to display only the variables specified
    // _id is the exception, _id needs to be explicitly excluded, such as below
    var projection = Builders<BsonDocument>.Projection
        .Exclude("_id");
    // find using the query and return a list
    var results = collection.Find(filter).Project(projection).ToList();
    if (results.Count == 0) // nothing found
    {
        Console.WriteLine("No matching documents found.");
    } else
    {
        // print each document
        foreach (BsonDocument doc in results)
        {
            Console.WriteLine(doc.ToJson());
        }
    }

    // actual query example
    Console.WriteLine("Movies from 2009 with IMDB rating > 8.4");
    // search for the necessary query using .And, to only search one condition
    // remove the .And and only inlcude the one part
    filter = Builders<BsonDocument>.Filter.And(
        Builders<BsonDocument>.Filter.Gt("imdb.rating", 8.4),
        Builders<BsonDocument>.Filter.Eq("year", 2009)
    );
    // projection to only display the title, year, and imdb rating
    projection = Builders<BsonDocument>.Projection
        .Include("title")
        .Include("year")
        .Include("imdb.rating")
        .Exclude("_id");
    // return as a list
    results = collection.Find(filter).Project(projection).ToList();
    if (results.Count == 0)
    {
        Console.WriteLine("No matching documents found.");
    } else
    {
        foreach (BsonDocument doc in results)
        {
            Console.WriteLine(doc.ToJson());
        }
    }

    // second query example, using or
    // filters are used during update and delete as well
    Console.WriteLine("Movies directed by either Christopher Nolan or Stanley Kubrick");
    filter = Builders<BsonDocument>.Filter.Or(
        Builders<BsonDocument>.Filter.StringIn("directors", "Christopher Nolan"),
        Builders<BsonDocument>.Filter.StringIn("directors", "Stanley Kubrick")
    );
    // only display title, director
    projection = Builders<BsonDocument>.Projection
        .Include("title")
        .Include("directors")
        .Exclude("_id");
    // find and return as list
    results = collection.Find(filter).Project(projection).ToList();
    if (results.Count == 0)
    {
        Console.WriteLine("No matching documents found.");
    } else
    {
        foreach (BsonDocument doc in results)
        {
            Console.WriteLine(doc.ToJson());
        }
    }
    // update commands
    Update();
    // filter for the second example
    filter = Builders<BsonDocument>.Filter
        .Eq("title", "Short Example, a Short Film");
    // tell the command how to update the returned documents
    var update = Builders<BsonDocument>.Update.Set("title", "Short Example, a Slightly Short Film");
    collection.UpdateOne(filter, update);
    filter = Builders<BsonDocument>.Filter
        .Regex("title", "Example");
    update = Builders<BsonDocument>.Update.Set("year", 2080);
    // updateoptions is necessary to insert when the key "title" doesnt already exist;
    collection.UpdateMany(filter, update, new UpdateOptions { IsUpsert = true });
    // prove we did it by making a filter and searching using it and displaying the results
    filter = Builders<BsonDocument>.Filter
        .Regex("title", "Example");
    projection = Builders<BsonDocument>.Projection
        .Exclude("_id");
    results = collection.Find(filter).Project(projection).ToList();
    if (results.Count == 0)
    {
        Console.WriteLine("No matching documents found.");
    } else
    {
        foreach (BsonDocument doc in results)
        {
            Console.WriteLine(doc.ToJson());
        }
    }

    // delete commands
    Delete();
    // delete works by using a filter and deleting all found documents
    filter = Builders<BsonDocument>.Filter
        .Eq("title", "How to Make an Example Document in MongoDB");
    filter = Builders<BsonDocument>.Filter
        .Gt("year", 2028);
    collection.DeleteMany(filter);
    //prove we did delete the documents by searching for them
    filter = Builders<BsonDocument>.Filter
        .Regex("title", "Example");
    results = collection.Find(filter).Project(projection).ToList();
    if (results.Count == 0)
    {
        Console.WriteLine("No matching documents found.");
    } else
    {
        foreach (BsonDocument doc in results)
        {
            Console.WriteLine(doc.ToJson());
        }
    }

} catch (Exception ex) {
    Console.WriteLine(ex);
}

static void Create()
{
    Console.WriteLine("Create");
}
static void Update()
{
    Console.WriteLine("Update");
}
static void Read()
{
    Console.WriteLine("Read");
}
static void Delete()
{
    Console.WriteLine("Delete");
}