# Reflection: Using Microsoft Copilot to Build InventoryHub

## 1. Generating integration code
Copilot generated the first version of the `/api/productlist` Minimal API endpoint in ServerApp and the `FetchProducts.razor` component in ClientApp, including the `HttpClient` call and the table that renders the products. I refined the generated code by moving the API call into a `ProductService`, reading the API base URL from `wwwroot/appsettings.json` instead of hard-coding it, and adding loading and empty states.

## 2. Debugging integration issues
- **CORS error**: the browser blocked requests from the client (`localhost:5256`) to the API (`localhost:5000`). Copilot explained the error and suggested a CORS policy. I restricted it to the client origins listed in `appsettings.json` and to GET requests only, instead of allowing any origin.
- **404 Not Found**: the client called `/api/products` while the server exposed `/api/productlist`. Copilot helped me spot the mismatch, and I aligned both sides.
- **Unhandled failures**: if the server was down or slow, the page crashed. Copilot suggested try-catch blocks, so the page now shows clear messages for network errors, timeouts and invalid JSON, and the `HttpClient` has a 10-second timeout.

## 3. Structuring JSON
Copilot proposed a standardized JSON structure with a nested `category` object (`id` and `name`) for each product. I defined matching `Product` and `Category` records on both the server and the client so System.Text.Json can deserialize the response automatically, and I made `Category` nullable on the client so missing data doesn't break the UI.

## 4. Optimizing performance
Copilot recommended several optimizations, which I implemented and tested:
- Server-side caching with `IMemoryCache` (5-minute expiration) so the product list isn't rebuilt on every request.
- A `Cache-Control` header and Brotli/Gzip response compression to reduce payload size.
- Client-side caching in `ProductService` (1 minute) to avoid redundant API calls when navigating back to the page, plus a Refresh button that forces fresh data.
- A `CancellationTokenSource` that cancels a previous request when a new one starts, preventing duplicate or out-of-order responses.

## What I learned
Copilot sped up boilerplate and helped me diagnose errors quickly, especially the CORS and routing issues. However, I reviewed every suggestion before using it. For example, I tightened the CORS policy instead of accepting "allow any origin", and I tested each change with curl and the browser to confirm it worked. Copilot works best as an assistant, and the developer remains responsible for the final design and security decisions.
