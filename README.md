# Mini Shop

A simple ASP.NET Core MVC web application built as a beginner lab project for displaying, searching, and filtering products.

## What the Project Does

- **Product List (`/Products`)**: Displays a list of products (`Id`, `Name`, `Price`, `Category`) from an in-memory static list.
- **Product Details (`/Products/Details/{id}`)**: Shows full details for a selected product, including its `Description`.
- **Search**: Search products by keyword using the search form (`?search=...`). Shows `"No products found"` when no items match.
- **Category Filter**: Click any category name to filter the list to products in that category (`?category=...`), or reset back to `/Products` to see all items.

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download) (or compatible .NET SDK)

## How to Run

1. Open a terminal in the project folder (`Shop`):
   ```powershell
   dotnet run
   ```
2. Open your browser and go to the URL shown in the terminal (for example `http://localhost:5035/Products`).
