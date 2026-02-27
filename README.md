# Proiect2026 - General Knowledge Quiz Application

## Project Description
**Proiect2026** is a desktop application developed in **C#** utilizing the **Windows Forms** framework. The primary objective of this software is to evaluate users' general knowledge through an interactive questionnaire system. The application facilitates efficient question management, real-time progress monitoring, and the archival of scores within a global ranking system.

## Key Features
* **Authentication System:** A dedicated module for user identification and session management.
* **Evaluation Engine:** Dynamic question generation from an external database, featuring shuffling algorithms to ensure variety and prevent pattern recognition.
* **Administration Module:** A secure interface designed for loading data from text files and exporting database states into binary format.
* **Ranking System:** Real-time visualization of the top 10 performances, algorithmically sorted using LINQ technologies.
* **Data Persistence:** Robust storage of scoring information in flat files (`.txt`) and question database management via binary serialization.



## Technical Architecture and Programming Concepts
The project is structured to adhere to software engineering best practices, utilizing the following core concepts:

### 1. Object-Oriented Programming (OOP)
* **Abstraction and Inheritance:** Utilization of the `intrebare` abstract class as a fundamental template for various evaluation item types.
* **Polymorphism:** Implementation of the `verificarespuns` method via overriding, enabling specific validation logic for the `intrebaregrila` class.
* **Interfaces:** Use of the `ievaluabil` interface to establish a formal contract for answer validation behaviors.

### 2. Data Management
* **Generic Collections:** Employment of `List<T>` for efficient and dynamic object manipulation in memory.
* **LINQ (Language Integrated Query):** Application of Lambda expressions to perform advanced sorting and filtering of dataset records within the ranking module.
* **Serialization:** Implementation of the `BinaryFormatter` class to maintain object state across sessions in an efficient binary format.

### 3. Control Flow and Exception Handling
* **Custom Exceptions:** Definition of the `quizexception` class to manage and resolve error scenarios specific to the application's business logic.
* **Input Validation:** Rigorous verification of data integrity for all user-provided information within login and administration forms.

## Setup and Execution
1. Ensure that the **.NET Framework** or **Visual Studio** is installed on your workstation.
2. Clone the repository to your local directory.
3. Open the `Proiect2026.sln` solution file.
4. Execute the **Build & Run** command to launch the application.
