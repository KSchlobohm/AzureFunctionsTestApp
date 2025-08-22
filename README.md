# MyFunctionApp (.NET 6, in-proc)

A minimal Azure Functions v4 sample targeting .NET 6 using the in-process worker model. It demonstrates dependency injection with a service (`IMyService`/`MyService`) consumed by an HTTP-triggered function.

## Prerequisites
- .NET 6 SDK
- Azure Functions Core Tools v4
- Azurite or Azure Storage emulator (for local `AzureWebJobsStorage`)

## Run locally
1. Restore packages:
   ```
   dotnet restore
   ```
2. Start the Functions host:
   ```
   func start
   ```
3. Call the endpoint:
   - Route parameter:
     ```
     GET http://localhost:7071/api/greet/Chris
     ```
   - Query string:
     ```
     GET http://localhost:7071/api/greet?name=Chris
     ```
   - Request body:
     ```
     POST http://localhost:7071/api/greet
     Content-Type: application/json

     { "name": "Charley Brown" }
     ```

Expected response:
```
Hello Charley Brown how are you today?
```

## Notes
- This project uses the in-proc model with `FunctionsStartup`, which was the common pattern for .NET 6 Azure Functions apps.
- DI is configured in `Startup.cs` via `builder.Services.AddSingleton<IMyService, MyService>()`.