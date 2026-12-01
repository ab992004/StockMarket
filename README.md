# Stock Trading Platform

A stock trading web application built on Clean Architecture with ASP.NET Core MVC, featuring live stock prices relayed through a server-side SignalR hub rather than exposing third-party API credentials to the browser.

## Features

- Browse live stock data (quotes, company profiles, search) via the Finnhub API
- Real-time price updates pushed to the browser as trades happen — no polling
- Buy and sell order placement (simulated; sell orders are not forwarded to Finnhub)
- Server-side validation on order submission via a custom Action Filter

## Architecture

The solution follows Clean Architecture, split into three projects:

- **StockMarket.Core** — entities, service interfaces, and DTOs. No implementation details.
- **StockMarket.Infrastructure** — concrete implementations: the Finnhub API client, EF Core repositories, and the real-time streaming layer.
- **StockMarket.UI** — the ASP.NET Core MVC app: controllers, views, middleware, and the SignalR hub.

## Real-Time Price Updates

Rather than connecting the browser directly to Finnhub's WebSocket (which would expose the API token client-side), this app relays updates through its own backend:

- **`FinnhubStreamService`** — a background service holding the one persistent WebSocket connection to Finnhub. It tracks active subscriptions in a `ConcurrentDictionary`, and reconnects automatically on failure using **exponential backoff** (starting at 1 second, doubling up to a 60-second cap) so it recovers quickly from brief outages without hammering Finnhub during longer ones. On reconnect, it automatically re-subscribes to every symbol that was being watched.
- **`StockHub`** (SignalR) — the only thing the browser talks to. Clients subscribe to a stock symbol (validated against a strict pattern before being accepted) and are added to a SignalR group for that symbol, so each browser only receives updates for the stocks it's actually watching. Subscriptions are cleaned up automatically if a client disconnects.

## Error Handling

A custom `ExceptionHandlingMiddleware` wraps the request pipeline to log unhandled exceptions consistently and return a clean error response, instead of leaking stack traces.

## Tech Stack

- ASP.NET Core MVC, SignalR
- Entity Framework Core, SQL Server
- Finnhub REST API + WebSocket API
- xUnit, Moq (unit & integration testing)

## Getting Started

1. Clone the repository
2. Add your Finnhub API token to `appsettings.json` (or user secrets):
   ```json
   "FinnhubToken": "your-token-here"
   ```
3. Update the SQL Server connection string in `appsettings.json`
4. Apply EF Core migrations, then run the `StockMarket.UI` project

## Notes

Built as a personal project to apply Clean Architecture, SOLID principles, and real-time communication patterns in a practical ASP.NET Core application, following an advanced ASP.NET Core specialization course.
