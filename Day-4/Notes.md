# Dependency Injection (DI) in .NET and ASP.NET Core

Let's understand Dependency Injection (DI) from the basics, how the structure works, how ASP.NET Core manages dependencies, and how to implement it with a simple example.

The examples use modern ASP.NET Core (.NET 8/9/10/11 style).

## 1. What is Dependency Injection?

Dependency Injection is a design pattern where a class receives the objects it needs from outside instead of creating those objects itself.

Let's understand with a simple example.

Imagine you have an application with two classes:

- `OrderService` – processes customer orders.
- `EmailService` – sends email notifications.

### Without Dependency Injection

csharp

```csharp
public class EmailService
{
    public void SendEmail(string message)
    {
        Console.WriteLine($"Email sent: {message}");
    }
}

public class OrderService
{
    private readonly EmailService _emailService;

    public OrderService()
    {
        _emailService = new EmailService();
    }

    public void PlaceOrder()
    {
        Console.WriteLine("Order placed!");

        _emailService.SendEmail("Your order is confirmed.");
    }
}
```

Here is the problem:

csharp

```csharp
_emailService = new EmailService();
```

`OrderService` creates its own `EmailService`.

What happens if tomorrow you want to replace email notifications with SMS notifications?

You need to modify `OrderService`.

This creates tight coupling.

### With Dependency Injection

Instead of creating `EmailService` inside `OrderService`, we inject it through the constructor.

csharp

```csharp
public interface INotificationService
{
    void SendNotification(string message);
}
```

Email implementation:

csharp

```csharp
public class EmailService : INotificationService
{
    public void SendNotification(string message)
    {
        Console.WriteLine($"Email sent: {message}");
    }
}
```

Order service:

csharp

```csharp
public class OrderService
{
    private readonly INotificationService _notificationService;

    public OrderService(INotificationService notificationService)
    {
        _notificationService = notificationService;
    }

    public void PlaceOrder()
    {
        Console.WriteLine("Order placed!");

        _notificationService.SendNotification(
            "Your order is confirmed.");
    }
}
```

Notice this line:

csharp

```csharp
public OrderService(INotificationService notificationService)
```

We are not creating the dependency.

We are receiving it through the constructor.

This is called Constructor Injection.

## 2. How does the DI structure work in ASP.NET Core?

ASP.NET Core provides a built-in Dependency Injection container.

There are three important parts:

1. Service Registration

Program.cs

csharp

```csharp
builder.Services.AddScoped<
    INotificationService,
    EmailService>();
```

Tell .NET which implementation to use.

2. DI Container

IServiceCollection → IServiceProvider

Stores registrations and creates the required objects.

3. Dependency Injection

Constructor of OrderService

csharp

```csharp
public OrderService(
    INotificationService notificationService)
```

.NET automatically supplies EmailService.

4. Business Logic Executes

`OrderService.PlaceOrder()`

Let's understand each part.

### Part 1: Service Registration

In `Program.cs`:

csharp

```csharp
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<
    INotificationService,
    EmailService>();

builder.Services.AddScoped<OrderService>();

var app = builder.Build();

app.Run();
```

This statement:

csharp

```csharp
builder.Services.AddScoped<
    INotificationService,
    EmailService>();
```

means:

"When someone requests `INotificationService`, provide an instance of `EmailService`."

The `builder.Services` property is an `IServiceCollection`.

It stores all the service registrations.

### Part 2: Service Container

When this executes:

csharp

```csharp
var app = builder.Build();
```

ASP.NET Core builds the application and its service provider.

The service provider is responsible for resolving registered dependencies.

You generally don't need to create the container manually.

### Part 3: Dependency Resolution

Suppose ASP.NET Core needs an instance of `OrderService`.

It checks its constructor:

csharp

```csharp
public OrderService(
    INotificationService notificationService)
```

It looks for the registered implementation of `INotificationService`.

It finds:

csharp

```csharp
INotificationService → EmailService
```

It creates or retrieves `EmailService` according to its lifetime and passes it into `OrderService`.

This process is called Dependency Resolution.

## 3. Three types of Dependency Injection lifetimes

This is one of the most important concepts in .NET DI.

.NET provides three main service lifetimes:

- Transient
- Scoped
- Singleton

1. Transient

AddTransient

A new instance is created every time the service is requested.

csharp

```csharp
builder.Services.AddTransient<EmailService>();
```

Example:

- Request 1 → Instance A
- Request 2 → Instance B
- Request 3 → Instance C

Useful for lightweight, stateless services.

2. Scoped

AddScoped

One instance is created per scope. In a typical ASP.NET Core HTTP application, one scope corresponds to one HTTP request.

csharp

```csharp
builder.Services.AddScoped<EmailService>();
```

Example:

- Request 1 → Instance A
- Request 1 (another service) → Instance A
- Request 2 → Instance B

Useful for Entity Framework Core DbContext and request-specific services.

3. Singleton

AddSingleton

Only one instance is created and shared by the application for the lifetime of its service provider.

csharp

```csharp
builder.Services.AddSingleton<EmailService>();
```

Example:

- Request 1 → Instance A
- Request 2 → Instance A
- Request 3 → Instance A

Useful for shared, thread-safe services and application-wide caches.

### Lifetime comparison

| Feature | Transient | Scoped | Singleton |
| --- | --- | --- | --- |
| New instance | Every resolution | Per scope | Once |
| HTTP requests | New each time | One per request | Shared |
| Memory usage | Depends on usage | Moderate | Shared |
| Thread safety | Depends on usage | Usually request-confined | Must be thread-safe |

Important: Never directly inject a Scoped service into a Singleton service. This can cause the scoped service to behave like a singleton and create lifetime-related bugs.

For example, `DbContext` is normally Scoped. Avoid injecting it directly into a Singleton service.

## 4. Complete simple ASP.NET Core example

Let's put everything together.

### Project structure

text

```text
MyDIApplication/
│
├── Controllers/
│   └── OrdersController.cs
│
├── Interfaces/
│   └── INotificationService.cs
│
├── Services/
│   ├── EmailService.cs
│   └── OrderService.cs
│
└── Program.cs
```

### Step 1: Create an interface

`Interfaces/INotificationService.cs`

csharp

```csharp
public interface INotificationService
{
    string SendNotification(string message);
}
```

### Step 2: Implement the interface

`Services/EmailService.cs`

csharp

```csharp
public class EmailService : INotificationService
{
    public string SendNotification(string message)
    {
        return $"Email sent successfully: {message}";
    }
}
```

### Step 3: Create the business service

`Services/OrderService.cs`

csharp

```csharp
public class OrderService
{
    private readonly INotificationService _notificationService;

    public OrderService(
        INotificationService notificationService)
    {
        _notificationService = notificationService;
    }

    public string PlaceOrder()
    {
        var message = "Your order has been placed.";

        return _notificationService.SendNotification(message);
    }
}
```

Notice that `OrderService` doesn't know anything about `EmailService`.

It only knows about `INotificationService`.

### Step 4: Register services

`Program.cs`

csharp

```csharp
var builder = WebApplication.CreateBuilder(args);

// Register dependencies
builder.Services.AddScoped<
    INotificationService,
    EmailService>();

builder.Services.AddScoped<OrderService>();

builder.Services.AddControllers();

var app = builder.Build();

app.MapControllers();

app.Run();
```

### Step 5: Inject into the controller

`Controllers/OrdersController.cs`

csharp

```csharp
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly OrderService _orderService;

    public OrdersController(OrderService orderService)
    {
        _orderService = orderService;
    }

    [HttpGet]
    public IActionResult PlaceOrder()
    {
        var result = _orderService.PlaceOrder();

        return Ok(result);
    }
}
```

### Step 6: Run the application

Call this API:

http

```http
GET /api/orders
```

Expected response:

json

```json
{
  "Email sent successfully: Your order has been placed."
}
```

### What happens internally?

1. Client calls API
   `GET /api/orders`
2. OrdersController is created
   ASP.NET Core sees the `OrderService` constructor parameter.
3. OrderService is created
   DI sees `INotificationService` in its constructor.
4. EmailService is created
   DI finds the registration `INotificationService → EmailService`.
5. OrderService executes
   Calls `_notificationService.SendNotification()`.
6. API returns response
   The notification message is returned to the client.

This entire dependency creation process is handled by ASP.NET Core.

## 5. What if we want to change EmailService to SMSService?

This is where DI becomes very powerful.

Create another implementation:

csharp

```csharp
public class SmsService : INotificationService
{
    public string SendNotification(string message)
    {
        return $"SMS sent successfully: {message}";
    }
}
```

Now change only the registration in `Program.cs`:

csharp

```csharp
builder.Services.AddScoped<
    INotificationService,
    SmsService>();
```

That's it\!

You don't need to modify:

- `OrderService`
- `OrdersController`
- The interface

Loose coupling achievedThis is one of the biggest benefits of Dependency Injection.

## 6. What is the difference between IoC and DI?

These two terms are closely related.

| IoC | DI |
| --- | --- |
| Inversion of Control | Dependency Injection |
| A broader design principle | A technique to implement IoC |
| Control is transferred to an external component | Dependencies are supplied from outside |
| Framework controls object creation | DI container resolves dependencies |

For example:

Without DI:

csharp

```csharp
var service = new EmailService();
```

Your class controls object creation.

With DI:

csharp

```csharp
public OrderService(INotificationService service)
{
    _service = service;
}
```

The framework/container controls dependency creation and supplies the object.

This is an example of Inversion of Control.

## 7. Important DI best practices

Based on Microsoft's guidelines, remember these points:

1. Prefer constructor injection for required dependencies.
2. Depend on interfaces rather than concrete implementations where abstraction is useful.
3. Avoid creating dependent services using `new` inside business services.
4. Keep services small and focused on one responsibility.
5. Avoid injecting Scoped services directly into Singleton services.
6. Singleton services should be thread-safe.
7. Let the DI container dispose of services that it creates. Don't manually dispose injected dependencies.
8. Don't register everything as Singleton just to reduce object creation.

One more useful point: If a class has too many injected dependencies, it may be doing too many jobs. Consider splitting its responsibilities.

References:

Microsoft Learn

+2

## 8. Quick knowledge check

Try these three questions to check your understanding.

Test your understanding

0/3 answered

1. Which lifetime creates a new instance every time a service is resolved?

Singleton

Scoped

Transient

2. Which lifetime is commonly used for Entity Framework Core DbContext?

Singleton

Scoped

Transient

3. What happens when you register INotificationService → EmailService?

Every class must create EmailService manually

DI provides EmailService whenever INotificationService is requested

EmailService becomes a Singleton automatically

 Check answers

## Final takeaway

Remember this simple flow:

Interface → Implementation → Registration → Constructor Injection → Execution

- Interface defines what the service does.
- Implementation defines how the service works.
- Registration tells .NET which implementation to use.
- Constructor injection supplies the dependency.
- DI container manages object creation and lifetime.

Once you understand these five steps, you can understand DI in ASP.NET Core, Web APIs, MVC, Razor Pages, and .NET Worker Services.



# Configuration files and Environment variables

# ASP.NET Core Configuration, Environments and Secret Management – Complete Explanation

The three Microsoft documentation pages cover three closely related concepts in ASP.NET Core:

1. Configuration – How an application stores and reads settings such as database connections, API URLs, logging levels and feature settings.
2. Environments – How an application behaves differently in Development, Staging and Production.
3. Secret Management – How to store sensitive information such as passwords, API keys and database credentials without exposing them in your source code.

I'll explain them together using one simple ASP.NET Core Web API project, including:

- Folder structure.
- Configuration files.
- `Program.cs` implementation.
- Reading configuration using `IConfiguration`.
- Strongly typed configuration using `IOptions`.
- Environment-specific settings.
- Environment variables.
- User Secrets.
- Database connection strings.
- Practical commands and examples.
- Important security considerations.

The examples use the modern ASP.NET Core minimal hosting model (`Program.cs` and `WebApplication.CreateBuilder`), suitable for .NET 8 and later.

# 1\. Understanding the relationship between the three concepts

Imagine you are developing an application called `MyStoreApi`.

Your application needs:

- Application name.
- Database connection string.
- Payment gateway API URL.
- Payment gateway API key.
- Logging configuration.
- Different error handling for development and production.

Where should you store these values?

| Requirement | Where it belongs |
| --- | --- |
| General application settings | `appsettings.json` |
| Development-specific settings | `appsettings.Development.json` |
| Staging-specific settings | `appsettings.Staging.json` |
| Production-specific settings | `appsettings.Production.json` |
| Local developer passwords/API keys | User Secrets |
| Deployed application credentials | Secure deployment configuration or a secret store |
| Environment selection | Environment variables or launch settings |

The relationship is:

ASP.NET Core Application

MyStoreApi

Configuration

Where settings come from

Environments

Which settings apply

User Secrets

How local secrets are stored

Application receives the final configuration values

For example:

- Development uses a local database.
- Staging uses a testing database.
- Production uses a production database.
- Each environment can have different API URLs.
- API keys are kept outside the source code.

# 2\. Create the ASP.NET Core Web API project

First, create a Web API project.

bash

```bash
dotnet new webapi -n MyStoreApi
cd MyStoreApi
```

The following is the folder structure we'll use:

text

```text
MyStoreApi/
│
├── Controllers/
│   └── StoreController.cs
│
├── Models/
│   └── StoreSettings.cs
│
├── Properties/
│   └── launchSettings.json
│
├── appsettings.json
├── appsettings.Development.json
├── appsettings.Staging.json
├── appsettings.Production.json
│
├── Program.cs
│
└── MyStoreApi.csproj
```

We'll create each file and understand its purpose.

# 3\. Configuration in ASP.NET Core

## 3.1 What is configuration?

Configuration means providing values to your application without hardcoding those values in C# code.

For example, imagine writing:

csharp

```csharp
public class StoreService
{
    public string GetStoreName()
    {
        return "MyStore";
    }
}
```

Here, `MyStore` is hardcoded.

If the store name changes, you must modify your code and rebuild the application.

Instead, store it in `appsettings.json`:

json

```json
{
  "StoreSettings": {
    "StoreName": "MyStore",
    "Currency": "INR",
    "SupportEmail": "support@mystore.com"
  }
}
```

Now your application can read these values dynamically through its configuration system.

Main advantage: You can change application settings without changing your C# source code.

## 3.2 What is IConfiguration?

`IConfiguration` is the main interface used to read configuration values in ASP.NET Core.

It provides access to configuration data regardless of where the data comes from.

For example, the value might come from:

- JSON files.
- Environment variables.
- User Secrets.
- Command-line arguments.
- Azure Key Vault.
- Other custom configuration sources.

Example:

csharp

```csharp
var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

var storeName =
    app.Configuration["StoreSettings:StoreName"];

app.MapGet("/", () => storeName);

app.Run();
```

Output:

text

```text
MyStore
```

Notice this:

csharp

```csharp
app.Configuration["StoreSettings:StoreName"]
```

Why use a colon?

Because the JSON contains nested objects:

json

```json
{
  "StoreSettings": {
    "StoreName": "MyStore"
  }
}
```

The colon represents the hierarchy.

The equivalent configuration key is:

text

```text
StoreSettings:StoreName
```

You can also inject `IConfiguration` into a controller or service.

Example:

csharp

```csharp
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class StoreController : ControllerBase
{
    private readonly IConfiguration _configuration;

    public StoreController(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    [HttpGet]
    public IActionResult Get()
    {
        var name =
            _configuration["StoreSettings:StoreName"];

        return Ok(name);
    }
}
```

The framework automatically injects `IConfiguration` through dependency injection.

## 3.3 What are Configuration Providers?

This is one of the most important concepts in the configuration documentation.

A configuration provider is responsible for reading configuration values from a particular source.

For example:

| Configuration provider | Reads values from |
| --- | --- |
| JSON Configuration Provider | JSON files |
| Environment Variables Provider | Operating system environment variables |
| Command-line Provider | Command-line arguments |
| User Secrets Provider | Local developer secrets |
| Azure Key Vault Provider | Azure Key Vault |
| Azure App Configuration Provider | Azure App Configuration |
| INI/XML File Provider | INI and XML files |
| Key-per-file Provider | Individual files in a directory |
| Memory Configuration Provider | In-memory collections |
| Custom Provider | Your own configuration source |

Think of providers as different ways of supplying data to the same application.

For example:

Configuration sources

appsettings.json

Environment JSON

User Secrets

Environment Variables

Azure Key Vault

Database / Custom

IConfiguration

Unified configuration access

You don't need to manually read every source. `WebApplication.CreateBuilder(args)` configures the standard providers automatically.

## 3.4 Configuration priority – Very important

Suppose the same key is available in multiple places.

For example:

`appsettings.json`:

json

```json
{
  "StoreSettings": {
    "StoreName": "Default Store"
  }
}
```

`appsettings.Development.json`:

json

```json
{
  "StoreSettings": {
    "StoreName": "Development Store"
  }
}
```

User Secrets:

text

```text
StoreSettings:StoreName = Secret Store
```

Environment variable:

text

```text
StoreSettings__StoreName = Environment Store
```

Command-line argument:

bash

```bash
dotnet run --StoreSettings:StoreName="Command Store"
```

Which value does ASP.NET Core use?

For the standard `WebApplication.CreateBuilder(args)` configuration, the application configuration providers have this priority, from highest to lowest:

| Priority | Configuration source |
| --- | --- |
| 1 | Command-line arguments |
| 2 | Environment variables (excluding `ASPNETCORE_` and `DOTNET_` host-prefixed variables) |
| 3 | User Secrets (Development only) |
| 4 | `appsettings.{ENVIRONMENT}.json` |
| 5 | `appsettings.json` |
| 6 | Host configuration fallback |

Final resulttext

```text
StoreSettings:StoreName = Command Store
```

Why?

Because the last provider that supplies a matching key wins.

This is called configuration precedence or configuration overriding.

Remember:

- A higher-priority source overrides a lower-priority source.
- If a key doesn't exist in a higher-priority source, the lower-priority value remains available.
- Configuration keys are case-insensitive.
- Application configuration takes precedence over host configuration for matching keys.

There is a separate host configuration ordering:

For `WebApplicationBuilder`, host configuration is initially supplied by:

1. Command-line arguments.
2. `DOTNET_`-prefixed environment variables.
3. `ASPNETCORE_`-prefixed environment variables.

Older Generic Host and Web Host configurations have different host-provider ordering. The application configuration is then added to the overall configuration.

The command-line provider is used during startup and again at the end so command-line arguments can also determine settings such as the environment.

Important distinction: Host configuration controls startup-level details. Application configuration controls the settings consumed by your application.

Some host values are read early and cannot be changed by subsequently loading application configuration, including:

- Application name.
- Environment name.
- Content root.
- Web root.
- Hosting startup assembly scanning settings.

## 3.5 How hierarchical configuration works

Consider:

json

```json
{
  "Database": {
    "Server": "localhost",
    "Port": 1433,
    "Settings": {
      "Timeout": 30
    }
  }
}
```

You can access these values using:

csharp

```csharp
var server =
    builder.Configuration["Database:Server"];

var port =
    builder.Configuration["Database:Port"];

var timeout =
    builder.Configuration["Database:Settings:Timeout"];
```

The colon (`:`) separates hierarchical configuration keys.

Configuration values are represented as strings when read through the basic configuration API, although binding APIs can convert them to appropriate .NET types.

You can also access sections:

csharp

```csharp
var databaseSection =
    builder.Configuration.GetSection("Database");
```

Other useful methods include:

csharp

```csharp
GetSection()
GetChildren()
Exists()
```

These help you navigate nested configuration structures.

### What about arrays?

JSON:

json

```json
{
  "AllowedCurrencies": [
    "INR",
    "USD",
    "EUR"
  ]
}
```

Configuration keys:

text

```text
AllowedCurrencies:0 = INR
AllowedCurrencies:1 = USD
AllowedCurrencies:2 = EUR
```

Array indexes become part of the configuration key.

One important detail: when different providers override array entries, they merge by index rather than necessarily replacing the entire array. This can produce unexpected combinations. Keep indexes consistent across configuration sources, or use a single delimited value with your own parsing logic when appropriate.

## 3.6 Reading values using different methods

Method 1: Direct key access

csharp

```csharp
var storeName =
    builder.Configuration["StoreSettings:StoreName"];
```

Method 2: GetSection

csharp

```csharp
var section =
    builder.Configuration.GetSection("StoreSettings");

var storeName = section["StoreName"];
```

Method 3: GetValue

Useful when you need type conversion.

csharp

```csharp
var port =
    builder.Configuration.GetValue<int>(
        "Database:Port", 1433);
```

If the key isn't available, `1433` is used as the default.

You can read other types too:

csharp

```csharp
var enabled =
    builder.Configuration.GetValue<bool>(
        "Features:EnablePayment", false);
```

## 3.7 Strongly typed configuration – Options Pattern

In real applications, reading many configuration values individually becomes difficult.

For example:

csharp

```csharp
var storeName =
    configuration["StoreSettings:StoreName"];

var currency =
    configuration["StoreSettings:Currency"];

var supportEmail =
    configuration["StoreSettings:SupportEmail"];
```

A better approach is to create a C# class that represents the configuration section.

Create:

`Models/StoreSettings.cs`

csharp

```csharp
namespace MyStoreApi.Models;

public class StoreSettings
{
    public string StoreName { get; set; } = "";

    public string Currency { get; set; } = "";

    public string SupportEmail { get; set; } = "";
}
```

Configuration:

`appsettings.json`

json

```json
{
  "StoreSettings": {
    "StoreName": "MyStore",
    "Currency": "INR",
    "SupportEmail": "support@mystore.com"
  }
}
```

Register it in `Program.cs`:

csharp

```csharp
builder.Services.Configure<StoreSettings>(
    builder.Configuration.GetSection("StoreSettings"));
```

Now inject `IOptions<StoreSettings>` into a service or controller.

csharp

```csharp
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using MyStoreApi.Models;

[ApiController]
[Route("api/[controller]")]
public class StoreController : ControllerBase
{
    private readonly StoreSettings _settings;

    public StoreController(
        IOptions<StoreSettings> options)
    {
        _settings = options.Value;
    }

    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new
        {
            _settings.StoreName,
            _settings.Currency,
            _settings.SupportEmail
        });
    }
}
```

The response:

json

```json
{
  "storeName": "MyStore",
  "currency": "INR",
  "supportEmail": "support@mystore.com"
}
```

### Difference between IConfiguration and IOptions

| IConfiguration | IOptions |
| --- | --- |
| Reads individual values | Provides a strongly typed object |
| Uses string keys | Uses C# properties |
| Useful for simple settings | Useful for grouped settings |
| Access through indexer or methods | Access through `.Value` |

There are also two related options interfaces:

- `IOptionsSnapshot<T>`: Provides a scoped snapshot of configuration, commonly used in web requests. It can pick up updated configuration in subsequent scopes.
- `IOptionsMonitor<T>`: Supports monitoring configuration changes and provides current values and change notifications.

`IOptions<T>` is suitable for configuration that is effectively fixed for the application's lifetime.

## 3.8 Reading configuration using dependency injection

You can inject configuration into:

- Controllers.
- Services.
- Repositories.
- Background services.
- Other classes registered with dependency injection.

Example service:

csharp

```csharp
public class StoreService
{
    private readonly IConfiguration _configuration;

    public StoreService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public string GetStoreName()
    {
        return _configuration[
            "StoreSettings:StoreName"] ?? "Unknown";
    }
}
```

Register it:

csharp

```csharp
builder.Services.AddScoped<StoreService>();
```

Use it in a controller through constructor injection.

This is the standard dependency injection approach.

## 3.9 Appsettings JSON configuration

The standard ASP.NET Core project uses two main JSON configuration files:

- `appsettings.json`
- `appsettings.{ENVIRONMENT}.json`

For example:

text

```text
appsettings.json
appsettings.Development.json
appsettings.Production.json
```

You can configure:

- Database connection strings.
- Logging levels.
- Allowed hosts.
- Application settings.
- Feature flags.
- External service URLs.

Example:

json

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=MyStoreDb;Trusted_Connection=True;TrustServerCertificate=True"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft": "Warning",
      "Microsoft.Hosting.Lifetime": "Information"
    }
  },
  "AllowedHosts": "*"
}
```

Read the connection string:

csharp

```csharp
var connectionString =
    builder.Configuration.GetConnectionString(
        "DefaultConnection");
```

This is equivalent to:

csharp

```csharp
var connectionString =
    builder.Configuration[
        "ConnectionStrings:DefaultConnection"];
```

### Logging configuration

The `Logging` section controls the minimum level of messages that logging providers should process.

Common logging levels, from least to most severe, are:

1. Trace
2. Debug
3. Information
4. Warning
5. Error
6. Critical
7. None

For example:

json

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft": "Warning"
    }
  }
}
```

This sets the general logging level to Information and Microsoft framework logging to Warning.

### AllowedHosts

json

```json
{
  "AllowedHosts": "*"
}
```

This setting controls which host names are accepted by the Host Filtering Middleware when configured.

`*` means all host names are allowed by that filter.

In production, configure the intended host names rather than automatically allowing every host.

## 3.10 Environment-specific JSON configuration

Suppose your application has three environments:

- Development.
- Staging.
- Production.

You can create three different JSON files.

`appsettings.json`

json

```json
{
  "StoreSettings": {
    "StoreName": "MyStore",
    "Currency": "INR"
  }
}
```

`appsettings.Development.json`

json

```json
{
  "StoreSettings": {
    "StoreName": "MyStore Development"
  }
}
```

`appsettings.Staging.json`

json

```json
{
  "StoreSettings": {
    "StoreName": "MyStore Staging"
  }
}
```

`appsettings.Production.json`

json

```json
{
  "StoreSettings": {
    "StoreName": "MyStore Production"
  }
}
```

When running in Development:

text

```text
StoreName = MyStore Development
Currency = INR
```

When running in Production:

text

```text
StoreName = MyStore Production
Currency = INR
```

Notice that `Currency` remains INR because it isn't overridden by the environment-specific file.

You don't need to manually load these standard files. `WebApplication.CreateBuilder(args)` does it for you.

## 3.11 Other configuration file providers

JSON isn't the only supported file format.

ASP.NET Core configuration also supports:

INI files

Example:

ini

```ini
[StoreSettings]
StoreName=MyStore
Currency=INR
```

Register:

csharp

```csharp
builder.Configuration.AddIniFile(
    "appsettings.ini",
    optional: false,
    reloadOnChange: true);
```

XML files

Example:

xml

```xml
<configuration>
  <StoreSettings>
    <StoreName>MyStore</StoreName>
    <Currency>INR</Currency>
  </StoreSettings>
</configuration>
```

Register:

csharp

```csharp
builder.Configuration.AddXmlFile(
    "appsettings.xml",
    optional: false,
    reloadOnChange: true);
```

Additional JSON files

csharp

```csharp
builder.Configuration.AddJsonFile(
    "customsettings.json",
    optional: true,
    reloadOnChange: true);
```

Here:

- `optional: true` means the file doesn't have to exist.
- `reloadOnChange: true` means the provider can reload configuration when the file changes.

The file-provider methods have overloads for optional files and reload behavior. For INI/XML/JSON providers, the documented default values and overloads differ; specify both arguments when you need predictable behavior.

## 3.12 Environment Variables Configuration Provider

Environment variables allow you to override settings without editing application files.

Suppose you have:

json

```json
{
  "StoreSettings": {
    "StoreName": "MyStore"
  }
}
```

You can override it using:

text

```text
StoreSettings__StoreName=ProductionStore
```

Why use double underscores?

Because the colon separator isn't supported consistently in environment variable names across operating systems.

ASP.NET Core automatically converts:

text

```text
StoreSettings__StoreName
```

into:

text

```text
StoreSettings:StoreName
```

This works on Windows, Linux and macOS.

Example in PowerShell:

powershell

```powershell
$env:StoreSettings__StoreName = "ProductionStore"

dotnet run --no-launch-profile
```

Example in Linux/macOS:

bash

```bash
export StoreSettings__StoreName=ProductionStore

dotnet run --no-launch-profile
```

The environment variable provider loads ordinary application environment variables after JSON files and Development User Secrets, so it overrides them.

### Custom environment variable prefix

You can also create a custom-prefixed provider:

csharp

```csharp
builder.Configuration.AddEnvironmentVariables(
    prefix: "CustomPrefix_");
```

For example:

text

```text
CustomPrefix_StoreSettings__StoreName=MyStore
```

The prefix is removed when the value is loaded, so the application reads it as:

text

```text
StoreSettings:StoreName
```

This provider is added after the standard providers, giving it higher priority.

### Special connection string environment variable prefixes

ASP.NET Core also recognizes special connection string prefixes, including:

- `SQLCONNSTR_`
- `SQLAZURECONNSTR_`
- `MYSQLCONNSTR_`
- `POSTGRESQLCONNSTR_`
- `CUSTOMCONNSTR_`
- `DOCDBCONNSTR_`
- `REDISCACHECONNSTR_`
- `SERVICEBUSCONNSTR_`
- `EVENTHUBCONNSTR_`
- `NOTIFICATIONHUBCONNSTR_`
- `APIHUBCONNSTR_`

These are converted into entries under

# How .NET know's which environment

You can store API keys inside the `environmentVariables` section of `launchSettings.json` and access them through `IConfiguration` or `Environment.GetEnvironmentVariable()`.

## 1. Configure API keys in launchSettings.json

Location: `Properties/launchSettings.json`

json

```json
{
  "profiles": {
    "MyApplication": {
      "commandName": "Project",
      "dotnetRunMessages": true,
      "launchBrowser": true,
      "applicationUrl": "https://localhost:7001;http://localhost:5001",
      "environmentVariables": {
        "ASPNETCORE_ENVIRONMENT": "Development",
        "ApiSettings__ApiKey": "your-api-key-here",
        "ApiSettings__BaseUrl": "https://api.example.com"
      }
    }
  }
}
```

Important: Use double underscores (`__`) to represent nested configuration sections.

For example:

text

```text
ApiSettings__ApiKey
```

Maps to:

json

```json
{
  "ApiSettings": {
    "ApiKey": "your-api-key-here"
  }
}
```

## 2. Access the API key using IConfiguration

In your `appsettings.json`, you can define:

json

```json
{
  "ApiSettings": {
    "BaseUrl": "https://api.example.com"
  }
}
```

You don't need to store the API key in this JSON file.

Now access it in C#:

csharp

```csharp
public class MyService
{
    private readonly IConfiguration _configuration;

    public MyService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public void GetApiKey()
    {
        string? apiKey = _configuration["ApiSettings:ApiKey"];

        string? baseUrl = _configuration["ApiSettings:BaseUrl"];
    }
}
```

ASP.NET Core automatically maps:

text

```text
ApiSettings__ApiKey
```

to:

csharp

```csharp
_configuration["ApiSettings:ApiKey"]
```

## 3. Alternative: Access directly using Environment

You can also access it without `IConfiguration`:

csharp

```csharp
string? apiKey =
    Environment.GetEnvironmentVariable("ApiSettings__ApiKey");
```

## 4. How does it work across environments?

| Environment | API key source |
| --- | --- |
| Development | launchSettings.json |
| Staging | Server environment variables |
| Production | Server environment variables / Azure Key Vault |

For example, in Production, configure:

text

```text
ASPNETCORE_ENVIRONMENT=Production
ApiSettings__ApiKey=production-api-key
```

You don't need `launchSettings.json` in Production. It is intended for local development and isn't normally published with your application.

## 5. Recommended approach

Recommended- Development: Store secrets using .NET User Secrets rather than committing API keys in `launchSettings.json`.
- Staging: Use deployment environment variables or a secret manager.
- Production: Use Azure Key Vault or another secure secrets manager.

Remember: `launchSettings.json` is generally committed to source control, so never put actual sensitive API keys there if the file is shared with your team.

You can use the same `IConfiguration` access code in Development, Staging, and Production. Only the source of the API key changes.

## Approach 3 : Option pattern

issues without Option pattern
```
{
  "EmailSettings": {
    "SmtpServer": "smtp.gmail.com",
    "Port": 587,
    "SenderEmail": "admin@test.com"
  }
}
```

String keys everywhere,
Typos cause runtime bugs, ❌ Hard to maintain,

❌ Not strongly typed

```
public class EmailService
{
    private readonly IConfiguration _configuration;

    public EmailService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public void Send()
    {
        string server =
            _configuration["EmailSettings:SmtpServer"];

        string port =
            _configuration["EmailSettings:Port"];
    }
}
```


### How to implement it.

```
// New Class that have prop matchs to the appsettings key parametrs
public class EmailSettings
{
    public string SmtpServer { get; set; }

    public int Port { get; set; }

    public string SenderEmail { get; set; }
}
```

```
// appsettings.json
public class EmailSettings
{
    public string SmtpServer { get; set; }

    public int Port { get; set; }

    public string SenderEmail { get; set; }
}
```
// Configuration in program.cs
```
builder.Services.Configure<EmailSettings>(
    builder.Configuration.GetSection("EmailSettings")
);
```
<img width="717" height="781" alt="image" src="https://github.com/user-attachments/assets/555a0337-a608-4724-97ca-0b01ec62389d" />

Why it IOption should be used , because the Configure<DatavaseSettings>() will store in IOption<> formate in the container
<img width="729" height="399" alt="image" src="https://github.com/user-attachments/assets/2e621dd6-a77a-4df3-b3cf-222218072858" />

### Other types Interface

<img width="1018" height="296" alt="image" src="https://github.com/user-attachments/assets/97987dfd-f217-4e60-b9df-96064ecf7fb5" />


