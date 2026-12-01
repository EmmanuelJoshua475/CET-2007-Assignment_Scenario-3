# CET2007 teaching reference

Numbers below are one-based **PDF pages**, including title pages. Some slide footers use different numbering. Each row groups related teaching points and identifies the example from which the technique can be recovered. Demonstration-only segments and closing slides supply no implementation evidence.

## Week 1 · OOP fundamentals and system design · Week1.pdf

| Pages | Topic | What the material demonstrates |
|---|---|---|
| 1–5, 42 | Design and maintenance | Clear responsibilities help teams change, scale, test and debug software. The long Main that reads and prints personal details becomes Person and Greeting.SayHello. Tangled code creates technical debt. The Knight Capital case and AI design poll illustrate why checking design matters. |
| 6–10 | Instances, initialisation and overloads | Car describes state and Drive, while a particular car is an instance. Student objects carry distinct names and IDs. A constructor has the class name, no return type and runs on new. Employee has parameterless and three-argument forms. A missing two-argument signature fails to compile. A parameterless constructor is supplied implicitly only when no constructor is declared. The Car activity contrasts BMW/White defaults with two console inputs. |
| 11–16 | Encapsulation and naming | BankAccount hides balance and permits nonnegative amounts through its setter. Explicit Get/Set methods map to properties. A private name field backs Name, an auto-property supplies its own storage, and Student.ID has a private setter. Visual Studio’s Encapsulate Field refactoring and employee property assignment, readback and salary formatting demonstrate use. |
| 17–21 | Dependency, association and cardinality | A method parameter or static call creates a dependency (dashed arrow towards supplier). A stored reference is a solid association. Property refers to one Address and one Agent. Student and Module may navigate each way using collections. Mark each end: 0, 0..1, 1, *, 1..*, exact counts or bounded ranges. Aggregation and composition are introduced by their hollow and filled diamonds. |
| 22–30 | Generalisation | Identify shared state and behaviour before specialising. Open triangle points to the base. Carnivore → Feline → Cat illustrates transitive ancestry. C# uses a colon and base constructor arguments. Employee carries name, department, salary and salary changes. PartTimeEmployee adds hours and annual-pay calculation without repeating inherited members. |
| 31–40 | Translate a multi-class description | Derive Branch location, staff count and staff operations from the bank description. An Employee has salary and pay-change operations. A BankBranch refers to 0..10 employees via an array. The end role or the attribute can name that reference. Show parameterised constructors, named parameters, types, returns and navigation. The ten-person cap belongs to the bank example. |
| 41 | Demonstration marker | Excluded. |


## Week 2 · Design and development foundations · Week2.pdf

| Pages | Topic | What the material demonstrates |
|---|---|---|
| 1–5, 41 | Reuse and hierarchy | The recap asks learners to identify objects, constructors, output and UML relationships. Student inherits Person.Name and adds StudentId. Shared behaviour can be used polymorphically. Too many inheritance dependencies restrict change. |
| 6–11 | Base construction and public interface | Base initialisation runs first. When only a parameterised base constructor exists, the child must supply values through base(...). PartTimeEmployee forwards name, department and salary, initialising hours locally. Student inherits Introduce without redefining it. The car-controls analogy distinguishes public operations from hidden implementation. |
| 12–19 | Interface contracts and realisation | C# classes can implement several signature-only contracts and inherit one base class. Guitar.Play fulfils IPlayable. Circle and Rectangle calculate area differently. Employee and Contractor implement Pay with salary and hourly calculations. The contractor listing contains a stray Width assignment. The car diagram uses a dashed open triangle for implementation, and solid triangles for inheritance. Worker and Expenditure illustrate hierarchy alongside association. |
| 20–23 | Whole–part relationships | Put the diamond at the whole. A university aggregates independently existing students. A fleet aggregates cars. Composition represents shared lifetime, as with the car/engine and drawing/shapes examples. Use ownership evidence before choosing a diamond. |
| 24–28 | Sequence notation | Place actors/objects across the top, time down dashed lifelines, calls towards recipients, replies back, optional activation bars during execution. Shopping-cart/inventory, login and module registration diagrams trace order. Student→SystemApp→Database validation returns a result for display. Diagram significant messages and results, leaving out individual console reads. |
| 29–34 | Version control | Git stores local snapshots. GitHub hosts repositories. Visual Studio shows diffs and Git Changes. Pull teammates’ changes before editing, commit a descriptive change locally, push and synchronise. “Add Student class with constructor” identifies a recoverable change. |
| 35–39 | Agile planning | Small collaborative iterations can respond to change. User stories identify role, feature and benefit, illustrated by student password recovery and lecturer brief upload. Trello cards move through To Do, In Progress and Done. |
| 40 | Demonstration marker | Excluded. |


## Week 3 · Object-oriented programming · Week3.pdf

| Pages | Topic | What the material demonstrates |
|---|---|---|
| 1–6, 39 | Prior design and encapsulation | Recaps inheritance, contracts, Git, UML and Agile. Custom Age setter accepts 0 through 120 and protects a private field. Subclasses may rely on valid inherited state. |
| 7–12 | Overrides and output | Animal.MakeSound is virtual. Dog and Cat override the matching signature with compatible visibility. The compiler rejects missing virtual or a private override. Car and Motorbike customise StartEngine. Overriding object.ToString makes WriteLine(car) print the Toyota Corolla description. |
| 13–19, 36–37 | Runtime polymorphism | A base reference or array can hold different concrete animals or shapes. A foreach call dispatches to the actual instance. Circle/Square.Draw and their UML show the relationship. Other examples include button clicks, enemy attacks and payment processing. |
| 20–25 | Abstract base | Abstract Shape cannot be constructed. A concrete child must implement its abstract Draw, whereas a virtual method supplies a default. Shared state and concrete behaviour can coexist with required operations. CardPayment and CashPayment process the same amount differently through Payment[] and are shown under an abstract UML class. |
| 26–31 | Interface dispatch and design choice | An IShape array can call both implementations of Draw. Choose a base for shared state/implementation and an interface for a shared capability. A concrete class can fulfil multiple roles. The Shape/IColorable diagram combines solid generalisations and dashed realisations. |
| 32–37 | Compile-time overloads | Same name with a different parameter count, type or type order. Return type alone cannot select an overload. Calculator.Add accepts two integers, two doubles or three integers. PrintMessage optionally repeats, and MessagePrinter constructors select default or supplied text. WriteLine, Math.Max and IndexOf exemplify library overloads. |
| 38 | Demonstration marker | Excluded. |


## Week 4 · Exception handling · Week4.pdf

| Pages | Topic | What the material demonstrates |
|---|---|---|
| 1–10, 43 | Error conditions and hierarchy | After an OOP recap, examples cover bad input, divide by zero, missing files, bad indices, network failure and integer overflow. A thrown exception searches for a matching handler. Unhandled failures terminate execution. Exception heads the hierarchy. The tables match invalid arguments, format, arithmetic, casts, array type/index/rank, invalid operation, aborted/cancelled operations, printer settings, invalid data/I/O, member access, missing implementation, null, memory and stack failures to named types. |
| 11–20 | Guards, scope and specific catches | Distance/time demonstrates zero divisors and malformed integer input. Check frequent predictable conditions directly. Put fallible work in try, initialise the result on each continuing path, and catch specific types before their parents. Message gives a concise explanation and ToString supplies diagnostic detail. |
| 21–25 | Recovery and cleanup | Handle a failure where useful recovery is possible. Finally closes the StreamReader even when reading fails. The speed example retries with while until valid input, distinguishes formatting and division errors, then prints the result. |
| 26–31 | Propagation and rethrow | PriceList.DisplayPrice indexes an array and the caller handles an invalid subscript. A custom message travels with the exception. Main→A→B→C illustrates unwinding through multiple handlers. Bare throw preserves the original throw location when rethrowing. |
| 32–38 | Domain exceptions | Derive a lightweight named ...Exception from Exception and forward message or inner exception to base. InvalidAge, negative balances and excessive heat illustrate domain meaning. Temperature validates before assignment. Above 40 or below −5 throws TooHot/TooCold, and catching outside the test loop ends iteration. Prefer an existing type when it describes the failure. |
| 39–41 | Operational guidance | Document throwing methods, keep diagnostics and user feedback meaningful, clean resources, and avoid swallowing errors. Check input, storage and business constraints separately. |
| 42 | Demonstration marker | Excluded. |


## Week 5 · Design patterns and documentation · Week 5.pdf

| Pages | Topic | What the material demonstrates |
|---|---|---|
| 1–9, 45 | Patterns and background | The exception recap introduces sensor-offline and out-of-range errors carrying context. A pattern records a recurring design problem and reusable arrangement of objects. The architecture analogy traces Alexander, Beck/Cunningham and the Gang of Four. OOP supplies the mechanisms that make the arrangements possible. |
| 10–16 | Pattern descriptions and families | Record intent, motivation, class structure and example. Creational patterns govern construction (Singleton, Factory, Builder), structural patterns arrange objects (Adapter, Decorator, Proxy), and behavioural patterns organise collaboration (Observer, Strategy, Command). The material also identifies anti-patterns and later concurrency/distribution families. |
| 17–21 | Static members and Singleton | MathHelper.Add illustrates a stateless static method. For one shared registry use a private constructor, private static field and public static Instance getter or GetInstance method. The lazy getter initialises once in the example. Two registry references compare equal after adding Alice and Bob. Logger/configuration/database sharing motivate the pattern. |
| 22–25 | Factory | Centralise subtype selection behind a creation method returning a common product. Generic A/B factory uses a switch. StudentFactory returns an undergraduate or postgraduate supporting DisplayInfo and throws ArgumentException for an unsupported type. Clients use the shared contract. |
| 26–30 | Observer | Attach subscribers through IObserver, keep references and notify via Update when state changes. A later subscriber receives later changes. CoursePortal registers students in a bounded array and announces an assignment to Alice and Bob. Detach is identified as an extension. |
| 31–37, 42–43 | Documentation types and upkeep | README gives purpose, features and run instructions. Inline comments explain decisions, UML shows structure, a versioned wiki can separate design, implementation, tests, debugging and contributions. Screens show enabling, creating and linking wiki pages. Keep names consistent and explanations current. |
| 38–41 | XML comments | Use triple-slash summaries and parameter/return documentation on classes, interfaces and methods. Enable XML documentation output under project Build. The generated file accompanies the assembly and IntelliSense displays summaries; DocFX/Sandcastle can consume the file. |
| 44 | Demonstration marker | Excluded. |


## Week 6 · Collections and generics · Week 6.pdf

| Pages | Topic | What the material demonstrates |
|---|---|---|
| 1–10, 41 | Collection families and type safety | The recap links patterns with documentation. Dynamic collections support add/remove/search. ArrayList/Hashtable store object. Casting a string to int fails at run time. List<int> rejects it at compile time. Generic types improve reuse and avoid boxing value types. Sorted, linked, unique and concurrent collections serve different access patterns. |
| 11–17 | Type parameters and interfaces | Box<T> stores one item, DisplayItem<T> is a generic method, Pair<TKey,TValue> holds two types, Locker<T> stores a book title or key ID. The interface figure distinguishes enumeration, collection count/add/remove, indexed IList and keyed IDictionary. |
| 18–24 | List<T> | Index access and appending suit ordered data. Middle inserts/removals shift items. Capacity reserves space and Count measures actual items. Add, Insert, Remove, Clear, Contains, Find, ForEach and Sort operate on the typed list. Copy even integers from an array. Remove Sara from a student list and display a List<Car> with ToString and Count. |
| 25–28 | Dictionary<TKey,TValue> | Keys are unique with average constant-time lookup. Examples map student IDs to names or Student instances and names to grades. Use Add, indexer, Remove, Count, Keys/Values, Comparer, ContainsKey/Value or TryGetValue. The grades example updates Alice and checks an absent David safely. |
| 29–32 | Queue<T> | FIFO tasks and print jobs use Enqueue, Peek and Dequeue. Check Count before draining. Customers are served in arrival order. PrintJob stores ID and document name. Clear, Contains, ToArray, TrimExcess and enumeration support inspection and maintenance. |
| 33–36 | Stack<T> | Push, Peek and Pop implement LIFO. Undo actions in reverse order and pop WebPage objects from navigation history. The same Count, Clear, Contains, ToArray, TrimExcess and enumeration vocabulary applies. |
| 37–39 | Selection rules | Use back/forward stacks and a capped queue for the last ten visits. LinkedList supports middle edits, SortedDictionary uses an ordered tree, SortedList trades loading costs for indexed storage, HashSet keeps unique values. Match type parameters and operations to the stored type and avoid needless generic abstractions. |
| 40 | Demonstration marker | Excluded. |


## Week 7 · File handling and data persistence · Week7.pdf

| Pages | Topic | What the material demonstrates |
|---|---|---|
| 1–10, 36 | Persistence and layering | After the collections recap and evaluation, the lecture distinguishes volatile state from files, databases and cloud storage. The taught interface is a basic console. Isolate presentation, business rules and persistence. File.ReadAllText/WriteAllText round-trip info.txt. StreamReader/Writer handle lines, FileStream handles bytes. |
| 11–19, 23 | JSON round-trip | Install System.Text.Json through NuGet and rebuild. Public Student properties become JSON keys. Prepare a typed list, serialize with WriteIndented, write text, read text and Deserialize<List<Student>>. An existing file must match names and types. A grade example explores JsonInclude and field options. Prefer simple public data and verify round trips. |
| 20–22 | Object graph coverage | Serialising a root reaches its referenced objects. One module misses disconnected students/modules. AllModules includes empty modules, and a University root with both collections reaches unenrolled students too. External resources have distinct lifetimes and require separate handling. |
| 24–28 | File failures and logging | Missing file, permissions, empty/malformed data and incompatible property values need distinct responses. The sample creates an empty list file for a missing file and illustrates resetting malformed JSON. A static Logger appends dated lines. Repeated successful loads, a renamed file and a wrongly typed Name demonstrate diagnostic history. |
| 29–34 | Shared logger and end-to-end design | A privately constructed singleton writes timestamped messages to console and appends to a file. Caller logs successful load, first use and malformed JSON. The pipeline joins collections, serialisation, I/O and deserialisation with traceable outcomes. |
| 35 | Demonstration marker | Excluded. |


## Week 8 · Algorithms and computational efficiency · week8.pdf

| Pages | Topic | What the material demonstrates |
|---|---|---|
| 1–9, 45 | Algorithms and growth | Following the file/JSON recap, tea, GPS and email illustrate stepwise procedures. Data size and algorithm choice affect latency and cost. Big-O describes growth. Constant indexing, logarithmic halving, linear scans and quadratic nested loops diverge as input grows. At 10,000 items a quadratic count can reach 100 million. |
| 10–20 | Search | Linear search checks unsorted items in order, stops at first match and can return −1 when absent. The figure finds 5 after five checks. Binary search needs ordered input and moves left/right past the midpoint. The iterative example seeks 9, the recursive version seeks 89 and stops when bounds cross. Both can succeed in one comparison. Worst cases are linear or logarithmic, respectively. About 14 comparisons suffice for 10,000 sorted IDs. |
| 21–26, 40 | Ordering and bubble sort | Order grades, prices or scores for display and later search. Bubble sort repeatedly swaps adjacent inversions. The 5,3,8,1 trace ends 1,3,5,8. The listed nested-loop version is quadratic even on sorted input. The stated linear best case requires early exit after a swap-free pass. |
| 27–30, 40 | Insertion sort | Like arranging cards, grow a sorted prefix, shift larger elements and insert the key. Trace 3,1,4,2. Sorted input is linear, average and worst are quadratic. |
| 31–35, 40 | Merge sort | Recursively divide 6,3,8,5, merge by two indices and append the remainder. Choosing left on ties preserves order. O(n log n) time across cases and O(n) auxiliary space. |
| 36–40 | Quicksort | Partition 9,3,7,1,6 around the last pivot, advance a boundary for smaller/equal values, place pivot then recurse on either side. Diagrams identify pivot, scan and fixed segment. Typical O(n log n), worst O(n²) with poor pivots. Typical recursion depth is logarithmic. |
| 41–43 | Built-in sorting and comparison | Array.Sort/List.Sort use a hybrid of quick, heap and insertion sorts. IComparable<T>.CompareTo returns negative/zero/positive. Student orders by grade or alternatively name, and Sort uses that rule. |
| 44 | Demonstration marker | Excluded. This deck covers algorithms. It supplies concrete search/order outcomes a user can check, and contains no acceptance-testing procedure. |


## Week 9 · Unit testing and debugging · Week 9.pdf

| Pages | Topic | What the material demonstrates |
|---|---|---|
| 1–13, 53–56 | Test levels and scope | Algorithm recap leads into repeatable isolated checks of one method or class. Run during development, after fixes, before merging and in CI. Integration observes collaborating components, system tests exercise the whole app, acceptance checks the user’s perspective (p. 7). Performance, security and usability are non-functional. Console calculations, validation, parsing, search and filters are good unit targets. Exercise menu navigation and external files at appropriate higher levels. |
| 14–17 | Data and recording evidence | Exercise normal, erroneous and extreme inputs, including empty/bad credentials and invalid ages. The p. 15 table separates ID, description, type, preconditions, expected and actual results, status and comments. Examples cover login/registration, duplicate email, record retrieval/update/deletion, load timing, input protection and accessibility. Arrange inputs, act once, assert a specific observable outcome. |
| 18–32 | MSTest structure | Public console classes are referenced from a separate unit-test project. Import the namespace, mark TestClass/TestMethod and use Test Explorer. One fixture per subject, TestFixture_ClassTests and Method_Condition_Expected names. GradeCalculator rejects scores outside 0–100 and uses thresholds 70/50/40. Assert.AreEqual compares expected with actual. Other assertions cover equality, identity, type, null, booleans, explicit failure and inconclusive outcomes. |
| 33–39 | Coverage and independence | Grade examples exercise score zero, a grade threshold and an out-of-range exception using a lambda. A removed range check fails the test. Independent tests avoid shared state and sleeps. BiggerNumber needs first greater (7,3→7), second greater (3,7→7) and equality (5,5→0). |
| 40–51 | Debug a boundary failure | F9 sets a breakpoint, Test Explorer Debug/F5 starts debugging, F10 steps over, F11 into and Shift+F11 out. Locals shows in-scope variables, Watch evaluates expressions. At score 50 the ≥40 condition wrongly wins before ≥50. Observe the branch, reorder it and rerun the failing test. |
| 52–54 | Additional cases | Cover search hits/misses, order, filters, empty/single/duplicate collections, null strings, missing/empty/malformed files and correct extraction. UI, API, storage and external services are examples of broader integration/end-to-end targets. |
| 55 | Demonstration marker | Excluded. |


## Week 10 · Integration, TDD, CI/CD and debugging · Week 10.pdf

| Pages | Topic | What the material demonstrates |
|---|---|---|
| 1–10, 52 | Test collaboration | The pyramid puts unit tests at the base, integration in the middle and end-to-end tests at the top. Use real collaborators or realistic fakes. Arrange services and seed data, perform the workflow, then assert the resulting state. Tests around changes and merges expose incorrect assumptions. |
| 11–20 | Order workflow | OrderService receives inventory/payment interfaces in its constructor, checks quantity and available stock, reserves stock and charges the total. With 2 units at 50, the fake payment records 100. Fake inventory uses a dictionary. Unknown IDs, wrong call order and incorrect data can break a collaboration. Verify each claimed side effect explicitly. |
| 21–29 | Test-driven development | Red specifies a missing behaviour, green supplies minimum working code, refactor improves structure with tests passing. Reject quantity zero with an exception assertion. Discount examples propose 10% applied and bounds. Predictable rules suit TDD. Exploratory graphical designs can be harder to specify first. |
| 30–42 | CI and CD | CI builds and tests changes. CD automates release. GitHub Actions, Azure DevOps, Jenkins, GitLab CI and CircleCI are named. Place YAML in .github/workflows, trigger for pushes/PRs, check out a clean Windows runner. For .NET Framework the illustrated route is setup-msbuild, NuGet restore, MSBuild Release and VSTest on the test DLL. Modern SDK projects use a separate dotnet toolchain. |
| 43–46 | Interpret pipeline evidence | Check test names, counts, traces, paths and runner setup. Slides contrast a broken code change, a passing correction and environment configuration errors. Alerts may use GitHub, email or team messaging. |
| 47–50 | Call stack | Debug the failing integration test. The top frame is the current location, lower frames show callers. An invalid inventory ID demonstrates tracing ReserveStock→PlaceOrder→test→runner. Use Locals/Watch and rerun after fixing the cause. |
| 51 | Third-last PDF page | Live coding demonstration skipped. |

### Week 10 testing in University Room Booking

| PDF pages | Practice | Evidence in the final project |
|---|---|---|
| 4–10 | Separate isolated rules, collaborating components and whole workflows. Arrange the conditions, perform an action and assert an observable result. | U-17 calls `BookingRules.Overlaps` with touching intervals in both orders. I-02 combines `BookingService` with `MemoryStore`. S-01 starts the executable, books a session and restarts it. The four A cases are scripted staff workflows. |
| 10–20 | Use a realistic fake to control a dependency and real components when persistence is the behaviour under test. | I-02 sets `FailSave = true`, expects `StorageException`, checks that zero reservations were published, then enables saving and checks that the retry stores one. I-05 saves to a GUID-named directory, reopens a real `JsonBookingStore` and checks the restored module and log text. |
| 21–29 | TDD requires a failing test before implementation, a minimal passing change and a subsequent refactor with tests still passing. | The current suite records expected behaviour and regression results. The evidence reviewed does not establish a historical red–green–refactor sequence. |
| 30–46 | Use the Windows/.NET Framework pipeline, build in Release and run the test assembly. Inspect the result count and failures. | `.github/workflows/dotnet-ci.yml` configures MSBuild restore/build, VSTest on `BookingTests/bin/Release/UniversityBookingTests.dll`, a discovery-count check and the console suite. The local Release rerun on 1 December 2026 passed 20 unit, five integration, five system and four scripted acceptance cases. A hosted run is unverified. |
| 47–50 | In Debug configuration, inspect Call Stack and Watch at a dependency boundary. | For practice, debug I-02 with a breakpoint on the throw in `MemoryStore.Save` in `BookingTests/TestData.cs`. Inspect `FailSave`, `data.Bookings.Count` and the `BookingService.CreateBooking` frame. Continuing should satisfy the expected-exception assertion. The injected failure is intentional. |

## Week 11 · Revision, software quality, refactoring and maintainability · Week11.pdf

| Pages | Topic | What the material demonstrates |
|---|---|---|
| 1–4 | Design and OOP revision | Constructors initialise object state. Inheritance shares behaviour, overriding specialises it and a base or interface reference permits runtime dispatch. Overloads have different parameter lists. Class diagrams show structure and sequence diagrams show interaction. Git and Kanban boards record different aspects of development. |
| 5–6 | Exceptions, patterns and documentation | A domain exception can preserve a meaningful reason. Handle expected problems at a point where recovery or reporting is possible, and use finally for cleanup. Factory selects a product, Observer distributes updates and Singleton controls access to one instance. XML documentation, a README and a wiki serve different readers. |
| 7–9 | Data, persistence and algorithms | Choose collections by access needs: ordered lists, keyed dictionaries, FIFO queues or LIFO stacks. JSON reconstructs saved state and logs record events. Search and sort choices depend on input order, data size and comparison costs. |
| 10–11 | Testing and debugging | Apply Arrange–Act–Assert to normal, boundary and invalid cases. Use breakpoints, Locals, Watch and stepping for a rule, and Call Stack for cross-component failures. Re-run the suite after a fix. CI can repeat the build and tests on a push. |
| 12–18 | Quality and readable code | Assess whether another developer can understand and safely change a working program. The diagrams relate maintainability, usability, functionality, reliability and efficiency. A name such as `CalculateStudentAverage` makes the operation clearer than `ProcessData`. Check layout, nesting, method size and focus. |
| 19–23 | Code smells | Large classes, duplicated rules and long conditional chains are prompts for inspection. In the lecture’s example one method reads, validates, calculates and saves. Split responsibilities where this improves clarity, extract genuinely shared logic, and consider dispatch for behaviour that varies by type. |
| 24–31 | Five SOLID review questions | **SRP:** grade calculation, file storage and report printing change for different reasons. **OCP:** can another subtype extend behaviour without rewriting clients? **LSP:** does a subtype honour the parent contract? **ISP:** do clients use the methods their interface requires? **DIP:** can higher-level logic depend on a contract supplied from outside? Use the questions where they clarify an actual decision. |
| 32–35 | Behaviour-preserving refactoring | The `HasPassed(int score)` example extracts the threshold of 50. The caller must still present the original Pass/Fail outcome. The p. 34 diagram lists readability, complexity, maintenance, extensibility and performance motivations. The p. 35 diagram moves from planning and coverage to small tested steps, simplicity, removing duplication, patterns/linters, impact assessment and ongoing review. A performance gain requires measurement. |
| 36–38 | Change in small increments | Rename for intent, extract methods, simplify branches or remove unused code in small, meaningful commits. Run regression tests frequently so an unintended change can be traced to a small edit. The diagram relates this discipline to red–green–refactor. |
| 39–42 | UML, documentation and history | Check that diagrams still show the implemented relationships and that responsibilities remain understandable. A concise README should explain purpose, usage and design decisions. Meaningful commits let a reviewer follow the development sequence. |
| 43–46 | Submission preparation and recap | Review confusing or unused code, run tests and check documentation. Allow time to verify any late change. The closing pages emphasise readable structure, consistency and evidence of review. Page 46 is a closing slide. |

**Booking-system examples for revision.** `BookingService` accepts `IBookingStore`, which enables the failure exercised in I-02. `ComputerLab.CheckSuitability` reuses the common check and adds the workstation rule. `RoomFactory.Create` keeps subtype construction in one place, although a new type still needs a factory branch. U-07 and U-08 check either side of the workstation limit. These examples support discussion of the present design. They do not establish a historical refactor or introduce additional marking requirements.

