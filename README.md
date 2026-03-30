# B3 Ticker Alerter

A professional-grade, asynchronous portfolio monitoring system for the Brazilian Stock Exchange (B3). This service provides real-time tracking and automated threshold alerts using a robust, extensible architecture built on .NET.

---

## Architecture and Design Patterns

This project was built with long-term maintainability and system reliability in mind, utilizing several industry-standard design patterns:

| Pattern | Implementation | Purpose |
| :--- | :--- | :--- |
| **Hosted Service** | BackgroundService | Enables non-blocking, long-running background execution for continuous monitoring. |
| **Builder Pattern** | EmailBuilder | Simplifies the creation of complex SMTP configurations and dynamic HTML templates. |

---

## Technical Deep Dive

### 1. Multi-Triplet Input Logic
The ArgumentParser acts as a specialized validation layer that secures the application entry point.
* **Scalable Monitoring**: The system is designed to handle an arbitrary number of stocks (n triplets) in a single execution.
* **Integrity Checks**: The parser ensures that ticker symbols are not empty and that each stock has a complete set of targets (Ticker, Sell, Buy).
* **Business Rules**: The system enforces that all price targets must be greater than zero and that the Sell Price is strictly higher than the Buy Price.

### 2. High-Fidelity HTML Alerts
The system moves beyond plain text notifications by implementing a professional HTML email template.
* **Clear Hierarchy**: Uses bold headings and colored status indicators for instant readability on mobile and desktop.
* **Contextual Data**: Every alert includes the specific ticker, the trigger price, and the alert type (BUY/SELL).

> **Visual Preview:**
> ![Email Alert Screenshot](assets/email-screenshot.png)

### 3. Observable Logging
The system uses a text-labeled logging strategy designed for high observability. By avoiding icons and using standard prefixes ([INFO], [TRIGGER], [STATUS], [ERROR]), the logs are professional, easy to read in any terminal, and fully compatible with standard Unix utilities like grep.

### 4. Graceful Shutdown
The worker utilizes a CancellationToken throughout the execution loop. If a shutdown signal is received (Ctrl+C), the app exits immediately and performs a clean teardown, logging a final confirmation.

---

## Installation and Setup

### Prerequisites
* .NET 8.0 SDK or later

### Required Packages
Ensure the following dependencies are installed to support the Host and HTTP services:

```bash
dotnet add package Microsoft.Extensions.Hosting
dotnet add package Microsoft.Extensions.Http
dotnet add package Microsoft.Extensions.Configuration.Json
dotnet add package Microsoft.Extensions.Logging.Console
```

---

## Configuration

The application requires an appsettings.json file in the root directory.

> **Security Note:** Never commit your actual appsettings.json to version control. Use the structure below as a template for your local configuration.

```json
{
  "EmailSettings": {
    "SmtpServer": "smtp.gmail.com",
    "Port": "587",
    "Username": "your-email@gmail.com",
    "Password": "your-app-password",
    "RecipientEmail": "recipient@gmail.com"
  },
  "StockSettings": {
    "IntervalInMinutes": 1
  }
}
```

> **Password Note:** The password is the **App Password**. Check the following tutorial to get one of those

### Hot to generate a Google APP Password 

To send emails via Gmail's SMTP server, you must use an **App Password** rather than your primary Google password.
These are the required steps to do this:

1. Go to your [Google Account Settings](https://myaccount.google.com/).
2. Navigate to **Security**.
3. Ensure **2-Step Verification** is enabled (this is required to use App Passwords).
4. Search for "App Passwords" in the top search bar.
5. Enter a name for the app (e.g., "B3 Ticker Alerter").
6. Copy the generated **16-character code** and paste it into the `Password` field in your `appsettings.json`.

---

## Usage

The CLI accepts any number of "triplets" as arguments. Each stock must consist of a Ticker, a Sell Target, and a Buy Target.

```bash
# Example: Monitoring three different stocks simultaneously
dotnet run PETR4 45.00 40.00 VALE3 95.00 90.00 ITUB4 30.00 25.00
```

### Argument Schema
| Position | Argument | Description |
| :--- | :--- | :--- |
| 1 + 3n | Ticker | The B3 symbol (e.g., PETR4). |
| 2 + 3n | SellPrice | The price threshold that triggers a "High Price" alert. |
| 3 + 3n | BuyPrice | The price threshold that triggers a "Low Price" alert. |

---

## Planned Improvements

* **Input Hardening**: Implement Regex-based sanitization for tickers and Culture Invariant parsing for global decimal support.
* **Alert Batching**: Implement a "Digest" mode to consolidate multiple stock triggers into a single email, reducing alert fatigue for large portfolios.
* **Advanced Logging**: Integrate Serilog for structured logging to file 
