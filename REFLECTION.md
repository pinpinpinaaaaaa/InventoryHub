# Reflection: Using Microsoft Copilot to Build InventoryHub

## 1. Generating integration code
Copilot generated the first version of the `/api/productlist` Minimal API endpoint in ServerApp and the `FetchProducts.razor` component in ClientApp, including the `HttpClient` call and the table that renders the products. I refined the generated code by moving the API calls into a `ProductService`, reading the API base URL from `wwwroot/appsettings.json` instead of hard-coding it, and adding loading and empty states. I then extended the integration with Copilot's help to full CRUD: POST, PUT and DELETE endpoints, a categories endpoint, and an add/edit form and delete confirmation in the dashboard.

## 2. Debugging integration issues
- **CORS error**: the browser blocked requests from the client (`localhost:5256`) to the API (`localhost:5000`). Copilot explained the error and suggested a CORS policy. I restricted it to the client origins listed in `appsettings.json` and to GET requests only, instead of allowing any origin.
- **404 Not Found**: the client called `/api/products` while the server exposed `/api/productlist`. Copilot helped me spot the mismatch, and I aligned both sides.
- **Unhandled failures**: if the server was down or slow, the page crashed. Copilot suggested try-catch blocks, so the page now shows clear messages for network errors, timeouts and invalid JSON, and the `HttpClient` has a 10-second timeout.
- **CORS preflight failure**: after adding PUT and DELETE, the browser blocked those requests because the policy only allowed GET. Copilot pointed out that non-GET requests with a JSON body trigger a preflight request, and I added the extra methods to the policy.
- **Stale data after edits**: the server cache kept returning the old product list after a product was changed. Copilot suggested invalidating the cache entry on every write, which fixed it.

## 3. Structuring JSON
Copilot proposed a standardized JSON structure with a nested `category` object (`id` and `name`) for each product. I defined matching `Product` and `Category` records on both the server and the client so System.Text.Json can deserialize the response automatically, and I made `Category` nullable on the client so missing data doesn't break the UI. For writes, the client sends a `ProductInput` object, and invalid data returns a standard ValidationProblem JSON response with an error for each field, which the dashboard shows to the user.

## 4. Optimizing performance
Copilot recommended several optimizations, which I implemented and tested:
- Server-side caching with `IMemoryCache` (5-minute expiration) so the product list isn't rebuilt on every request.
- Cache invalidation on POST, PUT and DELETE so users always see current data.
- Brotli/Gzip response compression to reduce payload size.
- Client-side caching in `ProductService` (1 minute) to avoid redundant API calls when navigating back to the page, plus a Refresh button that forces fresh data.
- A `CancellationTokenSource` that cancels a previous request when a new one starts, preventing duplicate or out-of-order responses.

## What I learned
Copilot sped up boilerplate and helped me diagnose errors quickly, especially the CORS and routing issues. However, I reviewed every suggestion before using it. For example, I tightened the CORS policy instead of accepting "allow any origin", and I tested each change with curl and the browser to confirm it worked. Copilot works best as an assistant, and the developer remains responsible for the final design and security decisions.
