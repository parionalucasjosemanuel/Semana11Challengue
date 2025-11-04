# Ming Company Operations API

@summary: A simple ASP.NET Core Web API to manage mining operations for Ming Company.
@author: Jose Manuel Pariona Lucas (U202119257)

## Description
This project implements a minimal REST API that allows creating, listing and deleting mining operations
following the requirements provided in the assignment (Semana11 - CRUD.pdf).

## Features
- Create operation (POST /api/operations)
- List operations (GET /api/operations)
- Delete operation (DELETE /api/operations/{id}) — only allowed if the operation was completed more than 30 days ago
- Business rule: no operation can be created with a future date
- In-memory repository for simplicity

## Tech
- .NET 7+ (compatible)
- C#
- Minimal dependencies (no external DB; in-memory storage)

## How to run
1. Install .NET SDK (7 or 8).
2. `cd ming-company-api`
3. `dotnet restore`
4. `dotnet run`
5. Use `curl` or Postman to call the endpoints:
   - POST /api/operations
   - GET /api/operations
   - DELETE /api/operations/{id}

## Author
Jose Manuel Pariona Lucas — U202119257
http://localhost:5000/swagger

https://localhost:5001/swagger