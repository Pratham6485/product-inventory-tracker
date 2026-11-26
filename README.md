# Product Inventory Tracker API

A RESTful backend API built with **C#**, **ASP.NET Core Web API (.NET 8)**, **Entity Framework Core**, and **SQLite** for managing product inventory records.

## Features
- **Full CRUD Endpoints:** Create, read (all and by ID), update, and delete product records (`GET`, `POST`, `PUT`, `DELETE` under `/api/products`).
- **SQLite Persistence:** Uses Entity Framework Core with automatic database creation (`inventory.db`) and unique SKU indexing.
- **Validation & Error Handling:** Data-annotation validation on request DTOs, duplicate SKU conflict checks (`409 Conflict`), not-found responses (`404 Not Found`), and global exception handling.
- **Swagger UI:** Interactive API testing enabled out of the box at `/swagger`.

## Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

## Setup & Run
```bash
dotnet restore
dotnet run
```
Once running, open the Swagger UI URL printed in your terminal (typically `http://localhost:5000/swagger` or `https://localhost:5001/swagger`) to test all endpoints.
