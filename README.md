# InventoryHub

A full-stack inventory management app for small businesses, built with **ASP.NET Core Minimal API** (ServerApp) and **Blazor WebAssembly** (ClientApp) with the help of Microsoft Copilot.

## Project structure

```
InventoryHub/
├── ServerApp/            Minimal API back-end
│   ├── Models/Product.cs
│   └── Program.cs        CORS, caching, compression, /api/productlist
└── ClientApp/            Blazor WebAssembly front-end
    ├── Models/Product.cs
    ├── Services/ProductService.cs
    ├── Pages/FetchProducts.razor
    └── wwwroot/appsettings.json   ApiBaseUrl
```

## API

`GET /api/productlist` returns:

```json
[
  {
    "id": 1,
    "name": "Laptop",
    "price": 1200.50,
    "stock": 25,
    "category": { "id": 101, "name": "Electronics" }
  }
]
```

## Features

- Front-end and back-end integration through `HttpClient` and a typed `ProductService`
- CORS policy limited to the ClientApp origins and GET requests
- Nested JSON structure with matching models on both sides
- Error handling for network failures, timeouts and invalid JSON
- Performance: server memory cache, `Cache-Control` header, Brotli/Gzip compression, client-side cache, and request cancellation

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

Open `http://localhost:5256/fetchproducts`.

## Copilot reflection

See [REFLECTION.md](REFLECTION.md) for how Copilot assisted with each step.
