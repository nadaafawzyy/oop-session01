# OOP 01 – Smart Delivery Management System

A C# console application built for the Route Academy ASP.NET course. It manages shipments, delivery addresses, prices, and shipment searching using **structs**, encapsulation, constructor overloading, and indexers.

## Features

### DeliveryAddress (struct)
- Fields: `City`, `Street`, `BuildingNumber`
- Constructor that initializes all fields
- `GetFullAddress()` returns the full address as one string
- Demonstrates **value-type copy behavior**: copying the struct and changing the copy does not affect the original

### Shipment (struct)
- Private fields: `TrackingCode`, `Description`, `Weight`, `DeliveryFee`
- Properties with validation (an invalid value keeps the previous valid one):
  | Property | Access | Validation |
  |---|---|---|
  | `TrackingCode` | read-only from outside | not null, empty, or whitespace |
  | `Description` | read/write | not null, empty, or whitespace |
  | `Weight` | read/write | greater than 0 |
  | `DeliveryFee` | public get, private set | greater than 0 |
  | `Destination` | read/write | none |
  | `EstimatedCost` | calculated (not stored) | `DeliveryFee + (Weight × 5)` |
- Constructor overloading:
  - `Shipment(trackingCode)` uses defaults (`"Unknown"`, weight 1, fee 50, default address)
  - `Shipment(trackingCode, description, weight, deliveryFee, destination)`
- Methods: `UpdateDeliveryFee(decimal newFee)` and `PrintShipment()`

### DeliveryCenter (struct)
- Private `Shipment[]` array that stores up to **10 shipments**
- Integer indexer: get/replace a shipment by position (invalid index: getter returns `default`, setter does nothing)
- String indexer: find the first shipment by tracking code (returns `default` if not found)
- `AddShipment()` returns `true` if added, `false` if the center is full

## Program Flow (Main)
1. Create a `DeliveryCenter`
2. Read data for three shipments from the user
3. Add them to the center
4. Print all shipments using the integer indexer
5. Ask for a tracking code and search with the string indexer
6. Print the shipment if found, otherwise `Shipment not found.`
7. Demonstrate the `DeliveryAddress` struct copy behavior

## Concepts Practiced
- Structs vs classes (value vs reference types)
- Encapsulation (private fields, public properties, private setters)
- Input validation
- Constructor overloading
- Calculated properties
- Indexers (int and string)
- Arrays

## Requirements
- .NET SDK 8.0 or later
- Visual Studio 2022 or VS Code

## How to Run
```bash
cd Assignment1
dotnet run
```

## Author
Nada Fawzy Younis
