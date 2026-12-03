// created 2026-11-22
// last updated 2026-11-30 by nia
// main function, all crud happens here!
#include "database.hpp"

#include <bsoncxx/json.hpp>
#include <bsoncxx/builder/basic/document.hpp>
#include <iostream>
#include <vector>

using bsoncxx::builder::basic::kvp;
using bsoncxx::builder::basic::make_document;

int main()
{
    try
    {
        // connect to database "sample_mflix"
        MongoDatabase mongo("sample_mflix");
        auto& client = mongo.getClient();
        // ping the client and set the database
        const auto ping_cmd = make_document(kvp("ping", 1));
        auto& db = mongo.getDatabase();
        db.run_command(ping_cmd.view());
        std::cout << "Pinged your deployment. You successfully connected to MongoDB!" << std::endl;

        // set the collection
        auto collection = db["movies"];
        /* **************
            CREATE/INSERT:
        *************** */
        std::cout << "***************\nCREATE/INSERT:\n***************\n";
        // example movie
        auto movie = make_document(
            kvp("runtime", 500),
            kvp("title", "How to Make an Example Document in MongoDB"),
            kvp("year", 2028),
            kvp("rated", "r"),
            kvp("metacritic", 4), // the critics did NOT like this one
            kvp("type", "movie")
        );
        // insert movie into the collection
        collection.insert_one(movie.view());
        std::cout << "Successfully inserted one movie!\n";

        std::vector<bsoncxx::document::value> movieVector; // make a vector for multiple movies
        // more example movies, with less data to save space
        auto example1 = make_document(
            kvp("title", "Short Example, a Short Film"),
            kvp("year", 2030)
        );
        auto example2 = make_document(
            kvp("title", "Example 2: Electric Boogaloo")
        );
        movieVector.push_back(example1);
        movieVector.push_back(example2);
        collection.insert_many(movieVector); // show that we can insert multiple movies into the collection
        std::cout << "Successfully inserted multiple movies!\n";
        /* ***********
            READ/FIND:
        ************* */
        std::cout << "***************\nREAD/FIND:\n***************\n";
        mongocxx::options::find opts{}; // specifies which field to return, as we are only interested in the title
        opts.projection(make_document(
            kvp("_id", 0) // specifically tells the find() function to not display the id
        ));
        // try to find our inserted records from earlier
        auto cursor = collection.find(make_document(
            kvp("title", make_document(
                kvp("$regex", "Example")
            ))
        ), opts);
        if (cursor.begin() != cursor.end()) // if its not empty, print everything
        {
            for(auto&& doc : cursor)
            {
                std::cout << bsoncxx::to_json(doc) << std::endl;
            }
        } else // no matching records found
        {
            std::cout << "No records found.\n";
        }

        // example query
        std::cout << "\nMovies released in 2009 with IMDB rating over 8.4:";
        opts.projection(make_document(
            kvp("_id", 0), // specifically tells the find() function to not display the id
            kvp("title", 1), // do display the title
            kvp("imdb.rating", 1), // do display the imdb rating
            kvp("year", 1) // display the year
        ));
        // try to find real movies based on an actual query that might be wanted by a user:
        // all movies with imdb ratings over 8.4 that were also released in 2009
        cursor = collection.find(make_document(
            kvp("year", 2009),
            kvp("imdb.rating", make_document(
                kvp("$gt", 8.4)
            ))
        ), opts);
        // display the records as json   
        if (cursor.begin() != cursor.end())
        {
            for(auto&& doc : cursor)
            {
                std::cout << bsoncxx::to_json(doc) << std::endl;
            }
        } else
        {
            std::cout << "No records found.\n";
        }
        
        std::cout << "\n All movies directed by either Christopher Nolan or Stanley Kubrick\n";
        opts.projection(make_document(
            kvp("_id", 0), // specifically tells the find() function to not display the id
            kvp("title", 1), // do display the title
            kvp("directors", 1) // do display the directors
        ));
        // one more example, all movies by either christopher nolan or stanley kubrick
        cursor = collection.find(
            make_document(kvp(
                "$or", bsoncxx::v_noabi::builder::basic::make_array( // use or and make an array
                    make_document(kvp("directors", make_document(
                        kvp("$regex", "Christopher Nolan")
                    ))),
                    make_document(kvp("directors", make_document(
                        kvp("$regex", "Stanley Kubrick")
                    )))
                )
            )), opts
        );
        // display results
        if (cursor.begin() != cursor.end())
        {
            for(auto&& doc : cursor)
            {
                std::cout << bsoncxx::to_json(doc) << std::endl;
            }
        } else
        {
            std::cout << "No records found.\n";
        }

        /* ****************
            UPDATE/REPLACE:
        ****************** */
        std::cout << "***************\nUPDATE/REPLACE:\n***************\n";

        // update one using a query filter, delete commands also use filters
        auto query_filter = make_document(kvp("title", "Short Example, a Short Film"));
        // update_doc tells the update_one/update_many commands exactly how to update the documents
        auto update_doc = make_document(kvp("$set", make_document(
            kvp("title", "Short Example, a Slightly Short Film")
        )));
        collection.update_one(query_filter.view(), update_doc.view());

        // update many, all our example movies
        query_filter = make_document(
            kvp("title", make_document(
                kvp("$regex", "Example")
            ))
        );
        update_doc = make_document(kvp("$set", make_document(
            kvp("year", 2080)
        )));
        collection.update_many(query_filter.view(), update_doc.view());

        // display the example films to show that they have been modified
        opts.projection(make_document(
            kvp("_id", 0), // specifically tells the find() function to not display the id
            kvp("title", 1), // do display the title
            kvp("year", 1) // display the year
        ));

        // prove we did by display the documents we updated
        cursor = collection.find(make_document(
            kvp("title", make_document(
                kvp("$regex", "Example")
            ))
        ), opts);
        if (cursor.begin() != cursor.end())
        {
            for(auto&& doc : cursor)
            {
                std::cout << bsoncxx::to_json(doc) << std::endl;
            }
        } else
        {
            std::cout << "No records found.\n";
        }

        /* ********
            DELETE:
        ********* */
        std::cout << "***************\nDELETE:\n***************\n";
        // delete the first documents from the beginning
        // delete_one only deletes the first instance it finds
        collection.delete_one(make_document(
            kvp("title", "How to Make an Example Document in MongoDB")
        ));
        // delete all instances matching the criteria
        collection.delete_many(make_document(
            kvp("year", make_document(
                kvp("$gt", 2040)
            ))
        ));
        // attempt to find the documents to show they were deleted
        cursor = collection.find(make_document(
            kvp("year", make_document(
                kvp("$gt", 2040)
            ))
        ), opts);
        if (cursor.begin() != cursor.end())
        {
            for(auto&& doc : cursor)
            {
                std::cout << bsoncxx::to_json(doc) << std::endl;
            }
        } else
        {
            std::cout << "No records found.\n";
        }
    } catch (const std::exception& error)
    {
        std::cerr << "MongoDB error: " << error.what() << '\n';
        return 1;
    }
}