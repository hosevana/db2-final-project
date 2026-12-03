// created 2026-11-22
// last updated 2026-11-22 by hosevana
// definitions for class MongoDatabase, automatically sets up connection
#include "database.hpp"

#include <cstdlib>
#include <stdexcept>
#include <string>

namespace
{
    mongocxx::uri makeUri() {
        // get environment variables 
        const char* username = std::getenv("MONGO_USER");
        const char* password = std::getenv("MONGO_PASS");
        // make sure they exist
        if (username == nullptr || username[0] == '\0')
        {
            throw std::runtime_error("Username not set/not found");
        }
        if (password == nullptr || password[0] == '\0')
        {
            throw std::runtime_error("Password not set/notfound");
        }
        // make uri string
        const std::string connection =
            "mongodb+srv://" +
            std::string(username) + ":" +
            std::string(password) +
            "@project-cluster.2a5curs.mongodb.net/";
        return mongocxx::uri(connection);
}
}

// setup mongo instance, default to database "admin"
MongoDatabase::MongoDatabase()
    : instance_{},
      uri_{makeUri()},
      client_{uri_},
      database_{client_[ "admin" ]} {}

// setup mongo instance with a specific database
MongoDatabase::MongoDatabase(std::string database)
    : instance_{},
      uri_{makeUri()},
      client_{uri_},
      database_{client_[ database ]} {}

// return the client instance
mongocxx::client& MongoDatabase::getClient()
{
    return client_;
}

// return the database instance
mongocxx::database& MongoDatabase::getDatabase()
{
    return database_;
}