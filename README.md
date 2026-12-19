
# C# Design Patterns

![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge)
![Unity](https://img.shields.io/badge/Unity-000000?style=for-the-badge&logo=unity)
![License](https://img.shields.io/badge/License-MIT-blue?style=for-the-badge)
![Status](https://img.shields.io/badge/Status-In_Development-orange?style=for-the-badge)

## Overview

A collection of practical design pattern implementations
in C# using Unity.

This repository demonstrates my understanding of object-oriented
programming, SOLID principles, software architecture, and
design patterns through hands-on learning projects.

## Design Patterns

| Pattern | Category | Status |
|---|---|---|
| Singleton | Creational | Completed |
| Simple Factory | Creational | Completed |
| Observer | Behavioral | Planned |
| Strategy | Behavioral | Planned |
| State | Behavioral | Planned |

## Singleton Pattern

A centralized balance management system that provides
access to a single shared instance.

### Features

- Private constructor
- Lazy initialization
- Shared instance management
- Encapsulation
- Deposit and withdrawal operations
- Transaction validation
- Reference equality verification

### Test Scenarios

- Initial balance verification
- Shared instance verification
- Valid deposits and withdrawals
- Invalid transaction handling
- Shared balance consistency

Source: [SingletonDemo.cs](Singleton/SingletonDemo.cs)

## Simple Factory Pattern

A notification creation system that centralizes object
creation and separates it from object usage.

### Features

- Interface-based architecture
- Enum-based object selection
- Polymorphism
- Email, SMS, and Push notification implementations
- Independent object creation
- Exception handling

### Test Scenarios

- Notification object creation
- Object type verification
- Notification behavior
- Reference equality verification
- Invalid enum handling
- Continued execution after an exception

Source: [FactoryDemo.cs](Factory/FactoryDemo.cs)

## Technologies and Concepts

- C#
- Unity
- Object-Oriented Programming (OOP)
- SOLID Principles
- Design Patterns
- Interfaces and Polymorphism
- Exception Handling
- Manual Test Scenarios

## Repository Structure

    CSharp-Design-Patterns/
    ├── Singleton/
    │   └── SingletonDemo.cs
    ├── Factory/
    │   └── FactoryDemo.cs
    ├── .gitignore
    ├── LICENSE
    └── README.md

## How to Run

1. Clone or download this repository.
2. Open or create a Unity project.
3. Copy the C# scripts into the Assets folder.
4. Create an empty GameObject.
5. Attach the desired demo script.
6. Open the component context menu in the Inspector.
7. Select Run Singleton Tests or Run Factory Tests.
8. Review the results in the Unity Console.

For the Singleton demo, use a fresh scripting session
with an initial balance of 1000.

## Testing Status

## Testing Status

All 20 manual test scenarios have been successfully
validated in Unity.

| Pattern | Passed | Total | Status |
|---|---|---|---|
| Singleton | 10 | 10 | Passed |
| Simple Factory | 10 | 10 | Passed |
| Total | 20 | 20 | 100% |

Both English portfolio implementations have been tested.


## Limitations

- This repository contains educational examples.
- The Singleton implementation is not thread-safe.
- Notifications are simulated through the Unity Console.
- A complete Unity project is not included.
- Test scenarios are manual, not automated unit tests.

## Future Improvements

- Observer Pattern
- Strategy Pattern
- State Pattern
- Automated unit testing
- Additional practical examples

## Author

Gökalp Baygın

Aspiring Unity Game Developer and C#/.NET Developer.

GitHub: https://github.com/GokalpBaygin

## License

This project is licensed under the MIT License.
