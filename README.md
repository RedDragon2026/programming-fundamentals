# Programming Fundamentals

Francisco Padilla | Academic C# coursework, 2024. Original program logic preserved; administrative comments omitted. Project files and documentation added for portfolio use.

| Project | Skills |
|---|---|
| [Sales transaction](sales-transaction/) | Classes, constructors, operator overloading |
| [Grocery items](grocery-items/) | Dictionaries, tuples, method overloading |
| [Credit test](credit-test/) | Boolean conditions (classroom example, not lending guidance) |
| [Final assignment](final-assignment/) | Object arrays, sorting, partial input validation |
| [Airbnb vacation](airbnb-vacation/) | Methods, conditional logic and arrays; original and revised versions |

## Run
Install the .NET 8 SDK and run `dotnet run --project path/to/App.csproj` for one project at a time. Compilation has not been verified here.

## Security review
Use synthetic inputs only. Improve numeric parsing, reject negative values, validate complete dates, and use decimal for monetary calculations. These are recommendations, not implemented features.
