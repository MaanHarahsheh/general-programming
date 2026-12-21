# Programming Exercises in C++, C#, Java and Python

Compare independent programs for strings, object-oriented design and standard input with a small CMake build and Java design-pattern examples. Runnable exercises keep their own entry points. The index includes the current exercises and learning drafts.

[C#](#c-console) · [C++](#c-fundamentals) · [Java](#java) · [Python](#python) · [Problem solving](#problem-solving) · [CMake and patterns](#cmake-and-design-patterns)

## C# console

Run the console solution in Visual Studio. 

| Project | Description | Concepts demonstrated | Status |
|---|---|---|---|
| [Oop And String Exercises](C%23/Object-Oriented-Programming/oop-and-string-exercises) | Work through a console example using types and strings. | C# classes and string operations | Console run recorded |

## C++ fundamentals

Open one Visual Studio solution at a time. Compile each standalone array experiment separately.

| Project | Description | Concepts demonstrated | Status |
|---|---|---|---|
| [Likes Formatter](C%2B%2B/Experiments/likes-formatter-draft) | Format a list of names as a short phrase. | Branching and string construction | Verified for zero, one, two, three and larger groups of names |
| [Vector Array Experiments](C%2B%2B/Experiments/vector-array-experiments) | Compare two independent array experiments. | Array indexing and iteration | Both examples ran |
| Bracket Validation And Shapes | The complete annotated C++ project is now in the `cheat-sheets` collection. | Character processing and types | Build recorded |
| [Vector Sum Comparison](C%2B%2B/Fundamentals/vector-sum-comparison) | Compare implementations of a vector sum. | Iteration and accumulation | Fixture produced 20 |

## Java

Compile each exercise’s source tree on its own. Several examples use the same entry-point names in different directories.

| Project | Description | Concepts demonstrated | Status |
|---|---|---|---|
| [Generic Stack Transfer](Java/Generics/generic-stack-transfer-draft) | Transfer elements from a stack to a stack of a compatible supertype. | Generics and wildcard types | LIFO operations, empty-stack behavior and mixed types verified |
| [Boxed Integer Identity](Java/Fundamentals/boxed-integer-identity) | Compare boxed integers and references. | Boxing and identity | Console run recorded |
| [Exception Handling And Finally](Java/Exception-Handling/exception-handling-and-finally) | Follow control flow through an exception. | Exceptions and finally | Console run recorded |
| [Regex String Splitting](Java/Fundamentals/regex-string-splitting) | Split a string with a pattern. | Regular expressions | Console run recorded |
| [Abstract Shapes And Paint Interface](Java/Object-Oriented-Programming/abstract-shapes-and-paint-interface) | Explore shape implementations and a painting interface. | Abstraction and polymorphism | Compiled and launched |
| [Inheritance And Method Overloading](Java/Object-Oriented-Programming/inheritance-and-method-overloading) | Compare inherited types and overloaded methods. | Inheritance and overload resolution | Compiled and launched |
| [Interface And Abstract Class Hierarchy](Java/Object-Oriented-Programming/interface-and-abstract-class-hierarchy) | Trace a hierarchy of letter-named types. | Interfaces and abstract classes | Compiled and launched |
| [Numeric Method Overloading](Java/Object-Oriented-Programming/numeric-method-overloading) | Compare overloads with numeric arguments. | Method selection | Compiled and launched |

## Python

| Project | Description | Concepts demonstrated | Status |
|---|---|---|---|
| [Scratch script](Python/Experiments/test%231.py) | Compare the active expression with commented examples. | Expressions and experiments | Printed 1 |

Run the scratch script with Python 3.

## Problem solving

Compile each C++ solution separately. Read from standard input and compare the output with its fixture.

| Project | Description | Concepts demonstrated | Status |
|---|---|---|---|
| [Team](C%2B%2B/Problem-Solving/team) | Count decisions with a majority of positive votes. | Counting input triples | Sample produced 2 |
| [Watermelon](C%2B%2B/Problem-Solving/watermelon) | Decide whether two positive even parts can sum to a weight. | Parity and boundary cases | Sample produced YES |
| [Waytoolongwords](C%2B%2B/Problem-Solving/way-too-long-words) | Abbreviate words exceeding the length threshold. | String length and indexing | Samples produced word and l10n |

## CMake and design patterns

| Project | Description | Concepts demonstrated | Status |
|---|---|---|---|
| [Hello CMake](C%2B%2B/Build-Systems/cmake-hello-world) | Configure and build a small executable. | CMake targets and package discovery | Printed Hello CMake. |
| [Java pattern examples](Java/Design-Patterns/design-pattern-examples/src) | Compare the implemented Factory, Builder, Composite and Singleton with an empty Adapter stub. | Object-oriented roles and construction | Compiled; App printed its greeting |

## Build examples

From [the CMake example](C%2B%2B/Build-Systems/cmake-hello-world), run `cmake -S . -B build` and `cmake --build build --config Debug`. Its configuration requires a discoverable SDL3 package even though the program prints only a greeting. If discovery fails, supply the directory containing SDL3Config.cmake with the CMake SDL3_DIR cache variable, for example `cmake -S . -B build -DSDL3_DIR="C:/path/to/share/sdl3"`. The checked-in x64-debug Ninja preset also works from a Visual Studio x64 Developer PowerShell with Ninja on PATH. Configure with `cmake --preset x64-debug -DSDL3_DIR="C:/path/to/share/sdl3"`, then build with `cmake --build out/build/x64-debug`. Replace the example SDL3 directory with the location of your installed package. With a multi-configuration Visual Studio build, run the generated CMakeProjectTest.exe under build/CMakeProjectTest/Debug.

For the Java patterns, compile all sources in `src` into one output directory and run `App`. The recorded console run checks the entry point. Separate tests exercised the implemented factory, builder, composite and singleton behaviors.


## Five Java pattern studies

| Pattern | Where to look | What the code establishes |
|---|---|---|
| Abstract Factory | [App.java](Java/Design-Patterns/design-pattern-examples/src/App.java) | Standard and advanced factories create matching CPU and motherboard objects. The demonstration inside main is commented out. |
| Adapter | [Adapter.java](Java/Design-Patterns/design-pattern-examples/src/Adapter.java) | Empty class declaration. No adaptee, wrapped call or interface conversion is implemented. |
| Builder | [Person.java](Java/Design-Patterns/design-pattern-examples/src/Person.java) | The active nested Builder collects attributes and creates a Person. The separate PersonBuilder.java contains commented code. |
| Composite | [Composite.java](Java/Design-Patterns/design-pattern-examples/src/Composite.java) | The composite holds children through Component. Leaf rejects child operations. |
| Singleton | [Singleton.java](Java/Design-Patterns/design-pattern-examples/src/Singleton.java) | getInstance uses lazy initialization and a synchronized double check. The instance field is volatile for safe publication. A test using eight worker threads returned the same object in 64 calls. |


## Try one program per language

From the repository root, use Visual Studio Developer PowerShell for the C++ compiler. The console example targets .NET 8, Java requires a JDK, and the scratch script uses Python 3. Install only the tools needed for the example you choose. Run each command for that example separately. Create a scratch directory for compiled output.

```powershell
$out = Join-Path $env:TEMP "programming-examples"
New-Item -ItemType Directory -Force $out | Out-Null
dotnet run --project "C#/Object-Oriented-Programming/oop-and-string-exercises/ConsoleApp1.csproj"
cl /nologo /EHsc "C++/Problem-Solving/watermelon/Source.cpp" /Fo"$out/watermelon.obj" /Fe"$out/watermelon.exe"
"8" | & "$out/watermelon.exe"
javac -d $out "Java/Fundamentals/boxed-integer-identity/src/App.java"
java -cp $out App
python "Python/Experiments/test#1.py"
```

The Watermelon input above should print `YES`. The Python scratch script printed `1` in the recorded run.



## Author

Maa'n Harahsheh.

## License

The [MIT License](LICENSE) covers the author's exercise implementations in `C++/Experiments/`, `C++/Fundamentals/`, `C++/Problem-Solving/`, `C#/Object-Oriented-Programming/oop-and-string-exercises/Program.cs` and `Python/Experiments/test#1.py`. Java course material, build-system samples, assignment text and generated project files are outside this grant. The grant applies to original code authored by Maa'n Harahsheh. Third-party libraries, images, artwork, audio and other externally supplied materials retain their own terms.
