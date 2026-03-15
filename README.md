# Silly API

Small ASP.NET Core Web API project with a custom HTTP verb (`FUCK`) and Swagger UI customization. I did it only for fun.

## What is included

- Custom HTTP method attribute for controller actions.
- Swagger/OpenAPI workaround for non-standard verbs.
- Swagger UI script that sends the real custom verb from the web UI.
- Custom styles for operations that use non-standard verbs.

## How it works

- OpenAPI documents custom verbs as `POST` because non-standard HTTP methods are not part of the spec.
- Metadata keeps the original runtime verb and path.
- Swagger UI request interceptor replaces documented `POST` with the real custom verb before sending the request.
- UI styles mark those operations with a custom color/theme.

## Requirements

- .NET SDK 10.0+

## Common Commands

### Restore packages

```bash
dotnet restore .\SillyApi\SillyApi\SillyApi.csproj
```

### Build

```bash
dotnet build .\SillyApi\SillyApi\SillyApi.csproj
```

### Run

```bash
dotnet run --project .\SillyApi\SillyApi\SillyApi.csproj
```

After startup, Swagger UI is usually available at:

- http://localhost:5119/swagger

### Get OpenAPI spec

```bash
curl.exe http://localhost:5119/swagger/v1/swagger.json
```

### Test custom verb

```bash
curl.exe -X FUCK http://localhost:5119/api/Chaos/life
```

### Test regular POST

```bash
curl.exe -X POST http://localhost:5119/api/Chaos/lifer
```
