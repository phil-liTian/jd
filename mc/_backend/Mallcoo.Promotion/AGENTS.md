# AGENTS.md - Mallcoo.Promotion Project

This document provides essential information for agentic coding agents working in this repository.

## Project Overview

**Type:** C# / .NET 6.0 Enterprise Application
**Domain:** Promotion/Activity Management System for Mallcoo (shopping mall platform)

**Tech Stack:**
- ASP.NET Core Web API / MVC
- MongoDB (primary database via `MallCoo.Framework.MongoDB`)
- Redis (caching via StackExchange.Redis)
- RabbitMQ (message queue via Raven.Message.RabbitMQ)
- Newtonsoft.Json for serialization
- Quartz for job scheduling
- Swagger/Swashbuckle for API documentation

## Source Directory (required)

This workspace also contains `Mallcoo.PromotionV1`. **Both projects use `source-net6` only.** The sibling `source` folder is legacy (non-net6) and must not be read, edited, built, or committed.

活动优惠 AI 文档入口：`D:\work\document\hui\AGENTS.md`（体例对齐 `document/park`）。

## 项目技能入口

当用户提出“更换新版菜单”“使用新版 pmsn 菜单”“升级后台菜单”，或要求同步新版菜单脚本与汉堡菜单样式时，读取并使用 [replace-new-menu](docs/replace-new-menu/SKILL.md)。该技能位于仓库 `docs` 目录，通过本入口发现；按技能统一迁移 `layout1.js` 与 `mphamberger.css`，并复用环境域名变量。

## 发布项目映射

| 发布项目 | csproj |
|---------|--------|
| hui.api.mp.mallcoo.cn | `source-net6/Mc.Promotion.MPAPI/Mc.Promotion.MPAPI.HostCore/Mc.Promotion.MPAPI.HostCore.csproj` |
| hui.service.mallcoo.cn | `source-net6/Mc.Promotion.Service.HostCore/Mc.Promotion.Service.HostCore.csproj` |
| hui.task | `source-net6/Mc.Promotion.Task/Mc.Promotion.TaskWorkerService/Mc.Promotion.TaskWorkerService.csproj` |
| hui.a.mp.mallcoo.cn | `source-net6/Mc.Promotion.MP/Mc.Promotion.MP.WebSite/Mc.Promotion.MP.WebSite.csproj` |

C 端站点在 `Mallcoo.PromotionV1`：`hui.m.mallcoo.cn` → `Mc.Mall.ClientApp.WebSite.csproj`；`hui.api.mallcoo.cn` → `Mc.Mall.ClientApp.API.HostCore.csproj`。

## Solutions

| Solution | Purpose |
|----------|---------|
| `source-net6/Mc.Promotion.Service.sln` | Main backend API service |
| `source-net6/Mc.Promotion.Task.sln` | Background task workers |
| `source-net6/Mc.Promotion.MP.sln` | Mini Program web frontend |
| `source-net6/Mc.Promotion.MPAPI.sln` | Mini Program API |

## Build Commands

```bash
# Build a solution
dotnet build source-net6/Mc.Promotion.Service.sln

# Build with configuration
dotnet build source-net6/Mc.Promotion.Service.sln -c Release

# Build specific project
dotnet build source-net6/Mc.Promotion.Service.HostCore/Mc.Promotion.Service.HostCore.csproj

# Publish for deployment
dotnet publish source-net6/Mc.Promotion.Service.HostCore/Mc.Promotion.Service.HostCore.csproj -c Release

# Run a service locally
dotnet run --project source-net6/Mc.Promotion.Service.HostCore/Mc.Promotion.Service.HostCore.csproj

# Run with environment
dotnet run --project source-net6/Mc.Promotion.Service.HostCore/Mc.Promotion.Service.HostCore.csproj --environment Development
```

## Test Commands

**Note:** This project currently has no automated test projects configured.

When adding tests in the future:
```bash
# Run all tests in a solution
dotnet test source-net6/Mc.Promotion.Service.sln

# Run specific test project
dotnet test path/to/TestProject.csproj

# Run single test (by name)
dotnet test --filter "FullyQualifiedName~MethodName"

# Run tests in specific class
dotnet test --filter "FullyQualifiedName~ClassName"
```

## Lint and Format Commands

```bash
# Format code (built-in .NET formatter)
dotnet format source-net6/Mc.Promotion.Service.sln

# Format with verification (CI mode)
dotnet format source-net6/Mc.Promotion.Service.sln --verify-no-changes

# Build with warnings as errors (strict mode)
dotnet build source-net6/Mc.Promotion.Service.sln -warnaserror
```

## Project Structure Pattern

```
Mc.Promotion.{Module}/
├── Mc.Promotion.{Module}.HostCore/      # API Host (controllers, startup)
├── Mc.Promotion.{Module}.Service/       # Business logic layer
├── Mc.Promotion.{Module}.Repository/    # Data access layer
├── Mc.Promotion.{Module}.ContractModel/ # DTOs, requests, responses
└── Mc.Promotion.{Module}.Entity/        # Domain entities
```

## Code Style Guidelines

### Naming Conventions

| Element | Convention | Example |
|---------|------------|---------|
| Namespaces | PascalCase with `Mc.Promotion.` prefix | `Mc.Promotion.Service` |
| Classes | PascalCase | `ActivityService` |
| Methods | PascalCase | `GetActivityListByIDList` |
| Private fields | camelCase with `this.` prefix | `this.activityRepo` |
| Constants | PascalCase | `MaxRetryCount` |
| Interfaces | PascalCase with `I` prefix | `IActivityService` |

### Layer Suffixes

- **Repositories:** `Repo` suffix (e.g., `ActivityRepo`, `MallRepo`)
- **Services:** `Service` suffix (e.g., `ActivityService`)
- **Controllers:** `Controller` suffix (e.g., `ActivityController`)
- **Request Models:** `Request` suffix (e.g., `GetOrderDetailRequest`)
- **Response Models:** `Response` suffix (e.g., `GetOrderDetailResponse`)
- **Entities:** No suffix, use domain name (e.g., `ActivityEntity` if needed for clarity)

### Imports

- Place using statements at top of file (traditional C# style)
- Order: System namespaces first, then third-party, then project namespaces
- ImplicitUsings is enabled in .NET 6 projects

```csharp
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using Mc.Promotion.Repository;
using Mc.Promotion.ContractModel;
```

### Dependency Injection

Use constructor injection with private readonly fields:

```csharp
public class ActivityService
{
    private readonly ActivityRepo activityRepo;
    private readonly MallRepo mallRepo;
    
    public ActivityService(ActivityRepo activityRepo, MallRepo mallRepo)
    {
        this.activityRepo = activityRepo;
        this.mallRepo = mallRepo;
    }
}
```

### Error Handling

Use `CodeEnum` for error codes with extension methods:

```csharp
if (request == null)
{
    return new GetOrderDetailResponse
    {
        Code = CodeEnum.ParamsError.GetValue(),
        Message = CodeEnum.ParamsError.GetDesc()
    };
}
```

Response models inherit from `Raven.Rpc.IContractModel.ResponseModel<TData, int>`.
Default success code is `1`.

### Async/Await

- All database operations should be async
- Async methods return `Task<T>`
- Use `async`/`await` consistently

```csharp
public async Task<GetActivityResponse> GetActivity(string activityId)
{
    var activity = await activityRepo.GetByIdAsync(activityId);
    return new GetActivityResponse { Data = activity };
}
```

### Controller Pattern

```csharp
[ApiController]
public class BaseController : ControllerBase
{
}

public class ActivityController : BaseController
{
    [HttpPost]
    [Route("[controller]/[action]")]
    public async Task<GetActivityResponse> GetActivity(GetActivityRequest request)
    {
        // ...
    }
}
```

### Code Organization

- Use `#region`/`#endregion` to organize large classes
- Common regions: `初始化` (Initialization), `service`, `repository`

### Comments

- Use XML documentation comments in Chinese for public APIs
- Chinese comments are acceptable throughout the codebase

```csharp
/// <summary>
/// 获取活动详情
/// </summary>
/// <param name="request">请求参数</param>
/// <returns>活动详情响应</returns>
public async Task<GetActivityResponse> GetActivity(GetActivityRequest request)
```

### JSON Serialization

Project uses Newtonsoft.Json (not System.Text.Json):
- DateFormatString: `"yyyy/MM/dd HH:mm:ss"`
- DefaultContractResolver (preserves property casing)

## Common Tasks

### Adding a New Service

1. Create service class in `{Module}.Service` project
2. Use constructor injection for dependencies
3. Register as Singleton (auto-registration via reflection)

### Adding a New Repository

1. Create repository class in `{Module}.Repository` project
2. Inherit from appropriate base class if available
3. Use `IMongoDatabase` for MongoDB access
4. Use `StackExchange.Redis` for Redis operations

### Adding a New API Endpoint

1. Create request/response models in `{Module}.ContractModel`
2. Add method to service layer
3. Add controller action in `{Module}.HostCore`

## Configuration

- App settings in `appsettings.json` and `appsettings.{Environment}.json`
- Environment variable: `ASPNETCORE_ENVIRONMENT`
- MongoDB connection string in configuration

## Important Notes

- Always work in `source-net6`; ignore the legacy `source` directory (same for `Mallcoo.PromotionV1` in this workspace)
- This is a Chinese-language codebase - comments and messages are primarily in Chinese
- No automated tests exist - be careful when refactoring
- Services are registered as Singleton by default - be mindful of thread safety
- Use existing framework classes from `MallCoo.Framework.*` for cross-cutting concerns
