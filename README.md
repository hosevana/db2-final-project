# db2-final-project
Final Project for Integrated Database Systems

## Connection Instructions
Note: Tested on Windows 10, should also work on Windows 11, as Codespaces are a separate VM that GitHub runs.

Start a Codespace on GitHub with this repository. This make take some time, as the environment setup instructions include installing vcpkg, which can be bulky.
### Python:
  Open a terminal and enter the following commands to run the python project: 
  ```sh
  python -m pip install pymongo
  python py_CRUD/test_py.py
  ```
  This installs the pymongo dependency and runs the test code.
  After this has been run once, to run the code again, you only need to run:
  ```sh
  python py_CRUD/test_py.py
  ```
  Or you can run `cd py_CRUD` and only have to run this part:
  ```sh
  python test_py.py
  ```
### C#:
  Open a terminal and enter the following commands to run the C# project: 
  ```sh
  cd cs_CRUD
  dotnet add package MongoDB.Driver
  dotnet run
  ```
  This installs the MongoDB.Driver dependency and runs the test code.
  After this has been run once, to run the code again, you only need be in the cs_CRUD/ directory and run:
  ```sh
  dotnet run
  ```
### C++:
  Start a Codespace on Github with this repository.
  Open a terminal and enter the following commands:
  ```sh
  cd cpp_CRUD
  cmake -S . -B build -DCMAKE_TOOLCHAIN_FILE="$HOME/vcpkg/scripts/buildsystems/vcpkg.cmake"
  cmake --build build --target main_cplusplus
  ./build/main_cplusplus
  ```
  It make take some time for the first cmake command to run, as it is installing some bulky dependencies with vcpkg.
  After this has been run once, to run the code again, you only need to be in the cpp_CRUD/ directory and run:
  ```sh
  cmake --build build --target main_cplusplus
  ./build/main_cplusplus
  ```
### Java:
  Start a Codespace on Github with this repository.
  Open a terminal and enter the following command to run the java project.
  ```sh
  mvn -f java_CRUD/pom.xml exec:java
  ```
  This command alone will install dependencies and run the code at the same time. If you have already switched directories with `cd java_CRUD/`, then run:
  ```sh
  mvn -f pom.xml exec:java
  ```
