# Movie Library Management System

**D201 Advanced Programming — Assessment 1**
**Student:** Your Full Name
**Lecturer:** Shawn Rasheed
**Due Date:** 5th May

---

## Project Overview
A Windows desktop application built in C# and WPF that manages a movie library
for a small film club. Users can add, search, sort, borrow and return movies.

---

## How to Run
1. Open `MovieLibrarySystem.sln` in Visual Studio 2022
2. Press F5 to build and run
3. The app loads with 10 sample movies ready to use

---

## Features
- Add new movies with ID, Title, Director, Genre and Year
- Search movies by title (Linear Search) or by ID (Binary Search)
- Sort movies by Title (Bubble Sort) or by Release Year (Merge Sort)
- Borrow movies — unavailable movies add user to a waiting queue
- Return movies — automatically assigns to next person in queue
- Export and Import movie data as JSON files

---

## Data Structures Used
| Structure | File | Purpose |
|---|---|---|
| Linked List | MovieLinkedList.cs | Stores all movies in order |
| Hash Table | MovieHashtable.cs | Fast lookup by Movie ID |
| Queue | BorrowQueue.cs | Waiting list — First In First Out |

---

## Algorithms Used
| Algorithm | Type | Used For |
|---|---|---|
| Linear Search | Week 4 | Search movies by title |
| Binary Search | Week 4 | Search movies by ID |
| Bubble Sort | Week 2 | Sort movies by title A to Z |
| Merge Sort | Week 2 | Sort movies by release year |

---

## Project Structure

---

## Testing
- 31 unit tests using xUnit
- Run tests: open Test Explorer in Visual Studio and click Run All

---

## Git Workflow
- feature/movie-model — Movie class and data structures
- feature/ui — WPF MainWindow UI
- feature/tests — xUnit unit tests
- v1.0 — Final release tag

---

## Technologies
- C# / WPF / .NET 9.0 (Windows)
- xUnit for unit testing
- System.Text.Json for export/import
