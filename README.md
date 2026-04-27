# CSharp-Order-Event-System

A console-based Order Notification System built in C# using delegates and events.

## Problem Statement

When an order is placed, multiple services like Email, SMS, and Logger should be notified automatically. Services can subscribe and unsubscribe at any time without changing the order processing code.

## Project Structure

CSharp-Order-Event-System/
├── Order.cs
├── OrderProcessor.cs
├── Program.cs
├── Services/
│   ├── EmailService.cs
│   ├── SMSService.cs
│   └── LoggerService.cs
└── CSharp-Order-Event-System.csproj

## Concepts Used

- Delegate
- Multicast Delegate
- Events
- Subscribe and Unsubscribe
- Loose Coupling

## How to Run

git clone https://github.com/YOUR_USERNAME/CSharp-Order-Event-System.git
cd CSharp-Order-Event-System
dotnet run

## Sample Output
--- Placing Order 101 ---
Order Placed: 101
Email sent to Chetan Khajuria for Order ID: 101
SMS sent to Chetan Khajuria for Order ID: 101
Order logged successfully. Order ID: 101, Amount: 1500

--- Placing Order 102 (SMS unsubscribed) ---
Order Placed: 102
Email sent to Chetan Khajuria for Order ID: 102
Order logged successfully. Order ID: 102, Amount: 2500

--- Placing Order 103 (SMS re-subscribed) ---
Order Placed: 103
Email sent to Chetan Khajuria for Order ID: 103
SMS sent to Chetan Khajuria for Order ID: 103
Order logged successfully. Order ID: 103, Amount: 3200

