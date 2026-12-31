# AGENTS.md - Coding Agent Guidelines

## Project Overview

This is a .NET 6 C# promotion and activity management system for shopping malls (Mallcoo). The solution follows a layered architecture with separate projects for entities, repositories, services, and API/website layers.

**Main Solution:** `source-net6/Mc.MallPromotion.ClientApp.sln`

活动优惠相关代码只维护 **`source-net6`**。仓库内另有旧目录 `source`，不要读取、修改、编译或提交。

活动优惠 AI 文档入口：`D:\work\document\hui\AGENTS.md`。

## 发布项目映射

| 发布项目 | csproj |
|---------|--------|
| hui.m.mallcoo.cn | `source-net6/Mc.MallPromotion.ClientApp/Mc.Mall.ClientApp.WebSite/Mc.Mall.ClientApp.WebSite.csproj` |
| hui.api.mallcoo.cn | `source-net6/Mc.MallPromotion.ClientApp/Mc.Mall.ClientApp.API.HostCore/Mc.Mall.ClientApp.API.HostCore.csproj` |

## Build Commands

```bash
# Build entire solution
dotnet build Mc.MallPromotion.ClientApp.sln

# Build in Release mode
dotnet build Mc.MallPromotion.ClientApp.sln -c Release

# Build specific project
dotnet build Mc.MallPromotion.ClientApp/Mc.Mall.ClientApp.WebSite/Mc.Mall.ClientApp.WebSite.csproj

# Clean build artifacts
dotnet clean Mc.MallPromotion.ClientApp.sln

# Restore NuGet packages
dotnet restore Mc.MallPromotion.ClientApp.sln
```

## Test Commands

No test projects currently exist in this solution. If tests are added:

```bash
# Run all tests
dotnet test

# Run tests with verbose output
dotnet test --verbosity normal

# Run specific test class
dotnet test --filter "FullyQualifiedName~YourTestClass"

# Run specific test method
dotnet test --filter "FullyQualifiedName~YourTestClass.YourTestMethod"
```

## Run Commands

```bash
# Run WebSite project (main web application)
dotnet run --project Mc.MallPromotion.ClientApp/Mc.Mall.ClientApp.WebSite/Mc.Mall.ClientApp.WebSite.csproj

# Run API HostCore project
dotnet run --project Mc.MallPromotion.ClientApp/Mc.Mall.ClientApp.API.HostCore/Mc.Mall.ClientApp.API.HostCore.csproj
```

## Lint/Format Commands

```bash
# No explicit lint tooling detected. Use Visual Studio or Rider for code analysis.
# Alternatively, use dotnet format if added:
dotnet format Mc.MallPromotion.ClientApp.sln
```

## Project Structure

```
source-net6/
├── Mc.MallPromotion.ClientApp.sln          # Main solution file
├── Mc.MallPromotion.ClientApp/
│   ├── Mc.Mall.ClientApp.ActivityEntity/   # Domain entities (MongoDB)
│   ├── Mc.Mall.ClientApp.Repository/       # Data access layer
│   ├── Mc.Mall.ClientApp.Business/         # Business logic layer
│   ├── Mc.Mall.ClientApp.Service/          # Service layer
│   ├── Mc.Mall.ClientApp.Service.ContractModel/  # DTOs/contracts (netstandard2.1)
│   ├── Mc.Mall.ClientApp.API.HostCore/     # REST API controllers
│   └── Mc.Mall.ClientApp.WebSite/          # MVC web application
└── Mc.MallPromotion.ClientApp.Shared/
    └── Mc.Mall.ClientApp.BaseRepository/   # Shared repository base classes
```

## Code Style Guidelines

### Imports and Usings

- Use `ImplicitUsings` enabled (NET6 implicit usings)
- Group imports logically:
  1. System namespaces
  2. Third-party libraries
  3. Company/application namespaces
- Use aliased imports for disambiguation:
  ```csharp
  using Promotion = Mc.Mall.ClientApp.ActivityEntity.Promotion;
  using PromotionOrder = Mc.Mall.ClientApp.ActivityEntity.PromotionOrder;
  ```

### Naming Conventions

- **Classes/Interfaces:** PascalCase (e.g., `ActivityService`, `IPromotionService`)
- **Methods:** PascalCase (e.g., `GetActivityDetail`, `GetSignList`)
- **Properties:** PascalCase (e.g., `MallID`, `PromotionID`)
- **Private fields:** camelCase with underscore prefix preferred (e.g., `_activityService`)
- **Local variables:** camelCase (e.g., `result`, `signCount`)
- **Parameters:** camelCase (e.g., `request`, `mallID`)
- **Constants:** PascalCase or UPPER_CASE (e.g., `tryCount` for instance fields)

### Type Guidelines

- Use `long` for IDs (e.g., `long mallID`, `long promotionID`)
- Use `DateTime` for timestamps
- Use nullable types explicitly: `long?`, `DateTime?`, `bool?`
- Enable `<Nullable>enable</Nullable>` in new projects
- Use `var` when type is obvious from right-hand side
- Prefer `List<T>` over `IEnumerable<T>` for materialized collections

### Formatting

- Use 4-space indentation (standard C#)
- Place opening braces on same line (K&R style for C#)
- Use regions to organize large classes:
  ```csharp
  #region Repository Dependencies
  private readonly PromotionRepo promotionRepo;
  #endregion
  
  #region Public Methods
  public async Task<ActivityResponse> GetActivityDetail(...) { }
  #endregion
  ```
- Keep one class per file
- Use XML documentation comments for public methods:
  ```csharp
  /// <summary>
  /// 活动详细信息
  /// </summary>
  /// <param name="request">入参</param>
  /// <param name="uid">用户ID</param>
  /// <returns></returns>
  ```

### Error Handling

- Return `ResponseModel<T>` with appropriate error codes:
  ```csharp
  result.Code = CodeEnum.ParamsError.GetValue();
  result.Message = CodeEnum.ParamsError.GetDesc();
  return result;
  ```
- Use `CodeEnum` from `Mc.Mall.Code` for error codes
- Check for null parameters at method entry:
  ```csharp
  if (request == null)
  {
      result.Code = CodeEnum.ParamsError.GetValue();
      result.Message = CodeEnum.ParamsError.GetDesc();
      return result;
  }
  ```
- Use try-catch sparingly; let exceptions bubble up to middleware
- Log errors appropriately before returning error responses

### Async/Await Patterns

- Use `async`/`await` for all I/O operations
- Return `Task<T>` for async methods
- Use `CancellationToken` when available
- Avoid `.Result` or `.Wait()` - use `await` instead
- Use `await` when calling async methods, even if no result needed

### Dependency Injection

- Use constructor injection
- Group dependencies at top of class with comments:
  ```csharp
  private readonly PromotionRepo promotionRepo;
  private readonly ActivityService activityService;
  
  public ActivityController(PromotionRepo promotionRepo, ActivityService activityService)
  {
      this.promotionRepo = promotionRepo;
      this.activityService = activityService;
  }
  ```
- Register services using extension methods:
  ```csharp
  services.InitClient();
  services.AddBusinessServices(configuration);
  ```

### Controllers

- Inherit from `BaseApiController` (API) or `BaseController` (MVC)
- Use `[HttpPost]` or `[HttpGet]` attributes
- Use `[CheckUserToken]` for authenticated endpoints
- Validate parameters at method start:
  ```csharp
  if (request == null || request.MallID < 1)
  {
      result.Code = CodeEnum.ParamsError.GetValue();
      result.Message = CodeEnum.ParamsError.GetDesc();
      return result;
  }
  ```

### Repository Pattern

- Inherit from `MallSPBaseRepository_Mongo<TEntity, long>` or `MallBaseRepository_Mongo<TEntity, TKey>`
- Use MongoDB Filter builders:
  ```csharp
  var filter = Filter.Eq(nameof(Promotion.MallID), mallID);
  ```
- Use async methods: `GetAsync`, `GetListAsync`, `AddAsync`, `UpdateAsync`

### Caching

- Use `HuiLocalCache<T>` for local caching:
  ```csharp
  var data = await HuiLocalCache<Promotion>.Instance().GetCache(
      $"{mallID}_{promotionID}_cacheKey", 
      async () => await promotionRepo.GetAsync(...),
      seconds: 60
  );
  ```

### Response Models

- Inherit from `ResponseModel<T>` for typed responses
- Set `Code = 1` for success (default in constructor)
- Use `Code = 0` or error enum values for failures
- Always set `Message` for error responses

## Database Notes

- MongoDB for primary data storage
- Redis for caching and session management
- Connection strings configured in `appsettings.json`

## Configuration

- Environment-specific config files: `appsettings.test.json`, `appsettings.product.json`
- Use `WebConfig` static class for configuration access
- Use `IOptions<T>` pattern for strongly-typed options

## Security

- Use `XSSHelper.XSSFilter()` for user input sanitization
- Use `[CheckUserToken]` attribute for authentication
- Validate user tokens via `UserAuthClient.GetUIDByTokenAsync()`
- Never log or expose sensitive data (tokens, passwords, keys)

## Key Dependencies

- `Mallcoo.AspNetCore.Mobile.Web` - Core web framework
- `Mc.Mall.Entity` / `Mc.Mall.Enum` - Domain models and enums
- `Raven.Rpc.HttpProtocol` - RPC client for service communication
- `StackExchange.Redis` - Redis client
- `MongoDB.Driver` - MongoDB driver

## Important Notes

- Always work in `source-net6`; ignore the legacy `source` directory
- Chinese comments are used extensively - maintain consistency
- The solution uses a microservices architecture with multiple service clients
- All entities inherit from base entities in `Mc.Mall.Entity`
- Use `Mc.Util.ModelConverter.ConvertObject` for object mapping
