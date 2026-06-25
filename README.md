# StackOverflowLite API

A lightweight StackOverflow clone backend API built with **.NET 10**, following **Clean Architecture** principles and the **CQRS (Command Query Responsibility Segregation)** pattern using MediatR.

## Tech Stack

* **Framework:** .NET 10 Web API
* **Architecture:** Clean Architecture (Domain, Application, Infrastructure, Persistence, Presentation/API)
* **Pattern:** CQRS with MediatR
* **Database:** PostgreSQL with Entity Framework Core
* **Authentication:** JWT (JSON Web Token)

---

## Features

* **User Management:** Secure user registration and login with token-based JWT authentication.
* **Questions (CRUD):** Ask questions with titles, descriptions, and tags. Anyone can view questions.
* **Answers System:** Post answers to specific questions.
* **Accept Answer:** The author of a question can mark an answer as "Accepted".
* **Voting System:** Authenticated users can upvote or downvote both questions and answers.
* **Tagging System:** Relational tagging system to categorise questions.

---

## Required Environment Variables & Configuration

Open `StackOverflowLite.API/appsettings.json` and ensure the following configurations are set correctly:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost; Port=5432; Database=StackOverflowLiteDb; Username=postgres; Password=YOUR_PASSWORD"
  },
  "JwtSettings": {
    "Secret": "SuperSecretKeyForStackOverflowLiteApi2026!@#"
  }
}
```

## How to Run Locally

### Prerequisites

* .NET 10 SDK installed
* PostgreSQL database running locally

### Steps to Run

Clone the repository (if downloading from GitHub).

Navigate to the project root directory:

```bash
cd StackOverflowLite
```

Apply Database Migrations:

Run the following command to create the database and tables:

```bash
dotnet ef database update --project StackOverflowLite.Persistence\StackOverflowLite.Persistence.csproj --startup-project StackOverflowLite.API\StackOverflowLite.API.csproj
```

Run the API Project:

```bash
dotnet run --project StackOverflowLite.API\StackOverflowLite.API.csproj
```

Open your browser and navigate to `http://localhost:5118/swagger` to explore the API endpoints (or check your local port in the terminal).

## API Endpoints Guide

### 1. Authentication

* `POST /api/Auth/register` - Register a new user account.
* `POST /api/Auth/login` - Authenticate user and receive a JWT Bearer Token.

### 2. Questions

* `POST /api/Questions` - Create a new question with tags (Requires Token).
* `GET /api/Questions` - Retrieve a list of all questions with their scores and tags (Public).
* `PATCH /api/Questions/{id}/vote?isUpvote=true` - Upvote or downvote a question (Requires Token).

### 3. Answers

* `POST /api/Answers` - Post an answer to a specific question (Requires Token).
* `GET /api/Answers/question/{questionId}` - Get all answers for a specific question (Public).
* `PATCH /api/Answers/{id}/vote?isUpvote=true` - Upvote or downvote an answer (Requires Token).
* `PATCH /api/Answers/{answerId}/accept` - Mark an answer as accepted (Only the question author can execute).
