# 🏗 Singleton Design Pattern - Office Printer Example

## Overview
This project demonstrates the **Singleton Design Pattern** in C#, using an office printer system as a practical example. The pattern ensures that only one instance of a class exists throughout the application's lifetime.

## 🔑 Key Concepts

### What is the Singleton Pattern?
The Singleton pattern restricts a class to have only a single instance and provides a global point of access to that instance. This is useful for managing shared resources like printers, database connections, or configuration managers.

### 💻 Implementation Details

**Private Static Variable**
- `_instance`: Holds the single instance of `OfficePrinter`
- `_lock`: Ensures thread-safety during instance creation

**Private Constructor**
- Prevents external instantiation using `new OfficePrinter()`
- Forces users to access the printer through `GetInstance()`

**Public Static Method**
- `GetInstance()`: The only way to access the printer instance
- Thread-safe implementation using lock mechanism
- Lazy initialization (creates instance on first request)

## How It Works

1. Employees call `OfficePrinter.GetInstance()` instead of creating new instances
2. The method checks if an instance exists; if not, it creates one
3. Subsequent calls return the same instance
4. The `lock` ensures multiple threads can't create duplicate instances simultaneously

## Running the Example

The program simulates two employees (Alice and Bob) requesting access to the printer and verifies they receive the same instance.
