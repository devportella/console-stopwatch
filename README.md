# Console Stopwatch

A clean and functional stopwatch application built with C#.  
This project was created to practise console development, input parsing, modular methods, and overall logic structure in .NET.

![Demo](./demo-console-stopwatch.gif)

## 📚 Tech Stack

- C#
- .NET 8
- Console Application
- .NET CLI

## 🚀 Features

- Input parsing with minute/second suffixes (e.g., `10s`, `5m`)
- Countdown with 1-second intervals
- Pre-start sequence ("Ready", "Set", "Go")
- Validation for invalid or malformed input
- Modular structure using separate methods (`Run`, `TryParseDurationToSeconds`, `Start`, `PreStart`, `Notify`)
- Full-screen refresh for a smooth countdown effect
- Clear user messages and behaviour

## 🧠 What I practised in this project

- Clean method organisation
- Defensive programming
- Parsing and validation
- Loop structures (`for`, `while`)
- Separation of responsibilities
- Console UI design
- C# range and index operators (`[..]`, `[^1]`)
- Logical flow and structured error handling

## 📦 How to run

Ensure you have the .NET SDK installed (version 8 or above recommended):

```bash
dotnet run