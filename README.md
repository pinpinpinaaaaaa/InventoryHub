# InventoryHub

A full-stack inventory management app for small businesses, built with **ASP.NET Core Minimal API** (ServerApp) and **Blazor WebAssembly** (ClientApp) with the help of Microsoft Copilot.

## Features

- **Landing page** with live stats pulled from the API (products, categories, units in stock, items to restock)
- **Inventory dashboard** with stat tiles (total products, inventory value, low stock, out of stock)
- **Search and category filter**
- **Full CRUD**: add and edit products in a validated form, and delete them with a confirmation dialog
- Stock badges that flag low-stock (5 or fewer) and out-of-stock items
- Responsive layout for desktop and mobile

## Project structure

```
InventoryHub/
├── ServerApp/                     Minimal API back-end
│   ├── Models/Product.cs          Product, Category, ProductInput (validation)
│   ├── Services/ProductStore.cs   Thread-safe in-memory store
│   └── Program.cs                 CORS, caching, compression, endpoints
└── ClientApp/                     Blazor WebAssembly front-end
    ├── Models/Product.cs
    ├── Services/ProductService.cs HttpClient calls, client cache, error handling
    ├── Pages/Home.razor           Landing page
    ├── Pages/FetchProducts.razor  Inventory dashboard
    └── wwwroot/appsettings.json   ApiBaseUrl
```

## API

| Method | Route | Description |
|---|---|---|
| GET | `/api/productlist` | List all products |
| GET | `/api/productlist/{id}` | Get one product |
| POST | `/api/productlist` | Create a product |
| PUT | `/api/productlist/{id}` | Update a product |
| DELETE | `/api/productlist/{id}` | Delete a product |
| GET | `/api/categories` | List categories |

Example product JSON:

```json
{
  "id": 1,
  "name": "Laptop",
  "price": 1200.50,
  "stock": 25,
  "category": { "id": 101, "name": "Electronics" }
}
```

Invalid input returns `400` with a ValidationProblem response that lists the errors for each field.

## Performance and reliability

- Server memory cache for the product list, invalidated on every write
- Brotli/Gzip response compression
- Client-side cache in `ProductService` with a manual Refresh button
- Request cancellation to prevent duplicate or out-of-order responses
- CORS limited to the ClientApp origins and the methods the app uses
- Clear error messages for network failures, timeouts and invalid JSON

## Run locally

Requires the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0).

```bash
# Terminal 1
cd ServerApp
dotnet run          # http://localhost:5000

# Terminal 2
cd ClientApp
dotnet run          # http://localhost:5256
```

Open `http://localhost:5256`.

## Copilot reflection

See [REFLECTION.md](REFLECTION.md) for how Copilot assisted with each step.
