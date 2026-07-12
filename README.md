# 🎯 Design Patterns in C# (.NET)

A complete collection of commonly used **Design Patterns** implemented in **C#** with simple examples and real-world scenarios.

This repository is created for learning and understanding the fundamentals of **Object-Oriented Design (OOD)** and **Design Patterns** used in modern software development.

---

# 📖 What are Design Patterns?

Design Patterns are **proven and reusable solutions** to common software design problems.

They are not ready-made code but **best practices** that help developers write:

- Clean Code
- Reusable Code
- Maintainable Code
- Scalable Applications
- Loosely Coupled Architecture

Most enterprise applications built using **.NET, Java, Angular, React, Spring Boot, ASP.NET Core, WPF, MAUI** etc. use Design Patterns.

---

# 📂 Project Structure

```
DesignPatterns
│
├── BehavioralDesignPatterns
│
├── CreationalDesignPatterns
│   ├── BuilderPattern
│   ├── FactoryPattern
│   └── SingletonPattern
│
└── StructuralDesignPatterns
    ├── AdapterPattern
    └── DecoratorPattern
```

---

# Design Pattern Categories

Design Patterns are divided into three major categories.

| Category | Purpose |
|----------|----------|
| Creational | How objects are created |
| Structural | How classes and objects are connected |
| Behavioral | How objects communicate |

---

# 1️⃣ Creational Design Patterns

Creational Design Patterns focus on **object creation mechanisms**.

Instead of creating objects directly using the **new** keyword everywhere, these patterns provide flexible ways to create objects.

## Included Patterns

### ✅ Singleton Pattern

### Purpose

Ensure only **one instance** of a class exists throughout the application.

### Real World Example

- Logger
- Configuration Manager
- Database Connection
- Cache Manager
- Printer Manager

### Benefits

- Only one object is created
- Saves memory
- Global access point
- Thread-safe implementation possible

---

## ✅ Factory Pattern

### Purpose

Creates objects without exposing object creation logic to the client.

### Real World Example

Notification System

- Email Notification
- SMS Notification
- WhatsApp Notification

Instead of writing

```csharp
new EmailNotification();
```

We simply call

```csharp
NotificationFactory.Create("Email");
```

### Benefits

- Loose Coupling
- Easy to extend
- Centralized object creation
- Easy maintenance

---

## ✅ Builder Pattern

### Purpose

Creates complex objects step-by-step.

### Real World Example

Building a Computer

- Processor
- RAM
- Storage
- Graphics Card
- Bluetooth

Instead of creating a huge constructor,

Builder creates the object gradually.

### Benefits

- Readable code
- Fluent API
- Avoids huge constructors
- Flexible object creation

---

# 2️⃣ Structural Design Patterns

Structural Patterns explain **how classes and objects work together**.

These patterns improve flexibility while connecting different components.

## Included Patterns

### ✅ Adapter Pattern

### Purpose

Allows two incompatible interfaces to work together.

### Real World Example

USB Type-C Adapter

Your laptop supports USB-C.

Your pendrive supports USB-A.

Adapter connects both.

Software Example

- Payment Gateway Integration
- Third-party APIs
- Legacy Code Integration

### Benefits

- Reuse existing classes
- Easy integration
- No modification in existing code

---

## ✅ Decorator Pattern

### Purpose

Adds new functionality to an object dynamically without modifying existing code.

### Real World Example

Coffee Shop

Basic Coffee

↓

Add Milk

↓

Add Sugar

↓

Add Chocolate

Every decorator adds new behavior.

### Benefits

- Open Closed Principle
- Flexible
- Dynamic functionality
- No code modification

---

# 3️⃣ Behavioral Design Patterns

Behavioral Patterns define how objects communicate with each other.

These patterns simplify communication between multiple objects.

> 🚧 Coming Soon

Patterns planned for implementation:

- Strategy Pattern
- Observer Pattern
- Command Pattern
- State Pattern
- Mediator Pattern
- Chain of Responsibility
- Template Method
- Visitor Pattern
- Iterator Pattern
- Memento Pattern

---

# Real World Mapping

| Problem | Design Pattern |
|----------|----------------|
| One Database Connection | Singleton |
| Notification Creation | Factory |
| Computer Builder | Builder |
| Third-party API Integration | Adapter |
| Coffee Customization | Decorator |
| Payment Method Selection | Strategy |
| YouTube Subscribers | Observer |
| Undo / Redo | Command |

---

# SOLID Principles Used

These examples are based on SOLID principles.

- Single Responsibility Principle
- Open Closed Principle
- Liskov Substitution Principle
- Interface Segregation Principle
- Dependency Inversion Principle

---

# Technologies

- C#
- .NET
- Object-Oriented Programming (OOP)
- Visual Studio

---

# Learning Roadmap

✅ Singleton

✅ Factory

✅ Builder

✅ Adapter

✅ Decorator

⬜ Strategy

⬜ Observer

⬜ Command

⬜ State

⬜ Facade

⬜ Proxy

⬜ Composite

⬜ Bridge

⬜ Flyweight

⬜ Chain of Responsibility

⬜ Mediator

⬜ Template Method

⬜ Visitor

⬜ Iterator

⬜ Memento

---

# Why Learn Design Patterns?

Learning Design Patterns helps developers to

- Write clean architecture
- Build scalable applications
- Crack software interviews
- Understand enterprise-level code
- Improve code reusability
- Reduce code duplication
- Follow industry best practices

---

# Repository Goal

This repository aims to provide

- Beginner-friendly examples
- Real-world scenarios
- Clean C# implementation
- Well-structured projects
- Easy-to-understand code

Perfect for students, freshers, and experienced .NET developers.

---

# Author

**Nilesh Chaudhari**

⭐ If you found this repository helpful, don't forget to Star the repository!
