# C-Sharp-App-Interfaces

## Overview

This project demonstrates a simple **C# console application** that manages **todos and passwords**. It uses **interfaces** to define common behaviours and showcases **polymorphism, encapsulation, and array management**.

There are two main components:

1. **TodoList** – manages a list of tasks with a fixed size.
2. **PasswordManager** – manages a password with visibility options and secure updates.

Both classes implement the interfaces **`IDisplayable`** (for displaying content) and **`IResetable`** (for resetting state).

---

## Coding Concepts Demonstrated

- **Interfaces:** `IDisplayable` and `IResetable` define a contract for display and reset functionality.  
- **Encapsulation:** The password is stored in a private backing field `_password` and accessed safely through methods.  
- **Polymorphism:** Both `TodoList` and `PasswordManager` implement the same interfaces but behave differently when `Display()` or `Reset()` is called.  
- **Arrays:** `TodoList` uses a fixed-size array to store todos, with safe bounds checking.  
- **Conditional logic:** Passwords are validated to ensure security constraints.  

---

## Files

| File | Purpose |
|------|---------|
| `Program.cs` | Demonstrates usage of `TodoList` and `PasswordManager` |
| `TodoList.cs` | Implements a fixed-size todo list with display and reset functionality |
| `PasswordManager.cs` | Stores and manages a password with hidden/display option |
| `IDisplayable.cs` | Interface that defines `Display()` and `HeaderSymbol` property |
| `IResetable.cs` | Interface that defines `Reset()` method |

---

## Example Output

```
Todos
--------
Code
Eat
Sleep
[]
[]

Todos
--------
[]
[]
[]
[]
[]

Todos
--------
Read a book
Play a game
Eat
Wash dishes
Go grocery shopping

Password
--------
********

Todos
--------
Read a book
Play a game
Eat
Wash dishes
Go grocery shopping

Password changed: True
```
