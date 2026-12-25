# Smart Delivery Management System - Assignment 04

C# Console Application (.NET 8). This project continues Assignment 03 and keeps its existing functionality while adding abstraction, abstract members, interfaces, and interface polymorphism.

## Included
- Abstract `Shipment` class with shared properties, validation, and constructors.
- Abstract `EstimatedCost` property and `PrintShipment()` method.
- `StandardShipment`, `ExpressShipment`, and `InternationalShipment` implementations.
- `ITrackable` and `IInsurable` interfaces.
- `DeliveryReport` methods accepting interface parameters.
- `DeliveryCenter.PrintTrackingStatuses()`.
- `ITrackable[]` and `IInsurable[]` examples in `Main()`.
- Assignment 03 features retained: DeliveryAddress, Driver, validation, fee/weight updates and overloads, indexers, add/remove, helper, shipment-array polymorphism, CompletedShipment, PriorityInternationalShipment, and customs report.
- Theoretical answers are included as comments at the top of `Program.cs`.

## Run
Open the `.csproj` in Visual Studio, or run `dotnet run` from this folder with the .NET 8 SDK installed.
