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

// Send a ping to confirm a successful connection
try {
    var db = client.GetDatabase("sample_mflix");
    var collection = db.GetCollection<BsonDocument>("movies");
    var result = db.RunCommand<BsonDocument>(new BsonDocument("ping", 1));
    Console.WriteLine("Pinged your deployment. You successfully connected to MongoDB!");
    Create();
    var movie = new BsonDocument
    {
        {"title", "How to Make an Example Document in MongoDB"},
        {"year", 2030},
        {"runtime", 500},
        {"rated", "r"},
        {"metacritic", 4},
        {"type", "movie"}
    };
    collection.InsertOne(movie);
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
    Read();
    var filter = Builders<BsonDocument>.Filter
        .Regex("title", "Example");
    var projection = Builders<BsonDocument>.Projection
        .Exclude("_id");
    var results = collection.Find(filter).Project(projection).ToList();
    if (!results.Any())
    {
        Console.WriteLine("No matching documents found.");
    } else
    {
        foreach (BsonDocument doc in results)
        {
            Console.WriteLine(doc.ToJson());
        }
    }

    Console.WriteLine("Movies from 2009 with IMDB rating > 8.4");
    filter = Builders<BsonDocument>.Filter.And(
        Builders<BsonDocument>.Filter.Gt("imdb.rating", 8.4),
        Builders<BsonDocument>.Filter.Eq("year", 2009)
    );
    projection = Builders<BsonDocument>.Projection
        .Include("title")
        .Include("year")
        .Include("imdb.rating")
        .Exclude("_id");
    results = collection.Find(filter).Project(projection).ToList();
    if (!results.Any())
    {
        Console.WriteLine("No matching documents found.");
    } else
    {
        foreach (BsonDocument doc in results)
        {
            Console.WriteLine(doc.ToJson());
        }
    }

    projection = Builders<BsonDocument>.Projection
        .Include("title")
        .Include("directors")
        .Exclude("_id");
    Console.WriteLine("Movies directed by either Christopher Nolan or Stanley Kubrick");
    filter = Builders<BsonDocument>.Filter.Or(
        Builders<BsonDocument>.Filter.StringIn("directors", "Christopher Nolan"),
        Builders<BsonDocument>.Filter.StringIn("directors", "Stanley Kubrick")
    );
    results = collection.Find(filter).Project(projection).ToList();
    if (!results.Any())
    {
        Console.WriteLine("No matching documents found.");
    } else
    {
        foreach (BsonDocument doc in results)
        {
            Console.WriteLine(doc.ToJson());
        }
    }
    Update();
    filter = Builders<BsonDocument>.Filter
        .Eq("title", "Short Example, a Short Film");
    var update = Builders<BsonDocument>.Update.Set("title", "Short Example, a Slightly Short Film");
    collection.UpdateOne(filter, update);
    filter = Builders<BsonDocument>.Filter
        .Regex("title", "Example");
    update = Builders<BsonDocument>.Update.Set("year", 2080);
    // updateoptions is necessary to insert when the key "title" doesnt already exist;
    collection.UpdateMany(filter, update, new UpdateOptions { IsUpsert = true });
    // prove we did it
    filter = Builders<BsonDocument>.Filter
        .Regex("title", "Example");
    projection = Builders<BsonDocument>.Projection
        .Exclude("_id");
    results = collection.Find(filter).Project(projection).ToList();
    if (!results.Any())
    {
        Console.WriteLine("No matching documents found.");
    } else
    {
        foreach (BsonDocument doc in results)
        {
            Console.WriteLine(doc.ToJson());
        }
    }

    Delete();
    filter = Builders<BsonDocument>.Filter
        .Eq("title", "How to Make an Example Document in MongoDB");
    filter = Builders<BsonDocument>.Filter
        .Gt("year", 2028);
    collection.DeleteMany(filter);
    //prove we did it
    filter = Builders<BsonDocument>.Filter
        .Regex("title", "Example");
    projection = Builders<BsonDocument>.Projection
        .Exclude("_id");
    results = collection.Find(filter).Project(projection).ToList();
    if (!results.Any())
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