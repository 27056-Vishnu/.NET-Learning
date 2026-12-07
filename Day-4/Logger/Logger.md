# ASP.NET Core Logging – Summary with Sample Implementation

The transcript explains how to implement logging in ASP.NET Core Web API using the built-in logging infrastructure, inject `ILogger<T>` into controllers, configure logging levels, and manage logging providers.

The key idea is that ASP.NET Core provides a built-in logging framework, so you don't need to register `ILogger` manually in the dependency injection container.

## 1. What is logging in ASP.NET Core?

Logging is the process of recording application events, errors, warnings, and diagnostic information.

For example:

- Information: A city was successfully retrieved.
- Warning: A requested city does not exist.
- Error: An unexpected exception occurred.
- Critical: A serious application failure occurred.

ASP.NET Core uses two important concepts:

ILogger

The interface used by application code to write log messages.

Logging Provider

A service responsible for storing or displaying log messages.

Examples:

| Logging provider | Purpose |
| --- | --- |
| Console | Displays logs in the console |
| Debug | Displays logs in the IDE debug output |
| EventSource | Provides diagnostic event tracing |
| Azure logging | Sends logs to Azure monitoring infrastructure |
| File logging | Stores logs in files using an appropriate third-party provider |

## 2. Default logging configuration

When an ASP.NET Core application starts, the `CreateBuilder` method automatically configures several logging providers.

In `Program.cs`:

csharp

```csharp
var builder = WebApplication.CreateBuilder(args);
```

This automatically configures default logging providers, including:

- Console
- Debug
- EventSource

It also loads logging configuration from the application's configuration files.

For example:

- `appsettings.json`
- `appsettings.Development.json`
- `appsettings.Production.json`

The environment-specific configuration can override the default configuration.

## 3. Configure logging levels

Logging levels determine which messages should be recorded.

ASP.NET Core provides six standard logging levels.

| Level | Method | Description |
| --- | --- | --- |
| Trace | `LogTrace()` | Very detailed diagnostic information |
| Debug | `LogDebug()` | Debugging information |
| Information | `LogInformation()` | General application events |
| Warning | `LogWarning()` | Unexpected situations |
| Error | `LogError()` | Errors and failures |
| Critical | `LogCritical()` | Serious application failures |

The severity increases from Trace to Critical.

For example, if the minimum logging level is `Warning`, only Warning, Error, and Critical messages are logged.

### Example: appsettings.Development.json

json

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  }
}
```

Explanation:

- `Default: Information` means Information and higher severity messages are logged.
- `Microsoft.AspNetCore: Warning` means framework messages are logged only when they are Warning or higher.

This allows you to control application logs and framework logs separately.

## 4. Inject ILogger into a controller

The recommended approach is constructor dependency injection.

Suppose we have a `PointsOfInterestController`.

### Implementation

csharp

```csharp
using Microsoft.AspNetCore.Mvc;

namespace CityInfo.API.Controllers
{
    [ApiController]
    [Route("api/cities/{cityId}/pointsofinterest")]
    public class PointsOfInterestController : ControllerBase
    {
        private readonly ILogger<PointsOfInterestController> _logger;

        public PointsOfInterestController(
            ILogger<PointsOfInterestController> logger)
        {
            _logger = logger;
        }

        [HttpGet]
        public IActionResult GetPointsOfInterest(int cityId)
        {
            // Simulating a city lookup
            bool cityExists = false;

            if (!cityExists)
            {
                _logger.LogInformation(
                    "City with id {CityId} wasn't found when accessing points of interest.",
                    cityId);

                return NotFound();
            }

            return Ok();
        }
    }
}
```