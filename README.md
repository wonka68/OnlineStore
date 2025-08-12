# OnlineStore
REST API that provides a basic online store

## Features

- Add single or multiple items to the basket
- Remove items from the basket
- Apply discount codes (excluding discounted products)
- Calculate total cost (with or without VAT)
- Add shipping cost (UK or international)
- Load product catalog from `products.json`
- Discountable products defined in catalog

## Setup Instructions

### 1. Clone the Repository

git clone https://github.com/wonka68/OnlineStore.git

### 2. Ensure .NET SDK Is Installed

dotnet --version

(Ensure .NET8 or above is installed)

### 3. Restore Dependencies

dotnet restore

### 4. Run the API

dotnet run

The API will be available at:
http://localhost:5176

There is a .http file in the OnlineStore.API folder:
OnlineStore.API.http

This can be used to test the API endpoints.
