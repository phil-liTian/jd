# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

This is **Mc.Mall.MP** — a Mallcoo shopping mall management platform backend (MP = Management Platform). It is an ASP.NET MVC 5 application targeting .NET Framework, built as a traditional server-rendered + Web API hybrid.

## Solution Structure

```
Mc.Mall.MP/
├── Mc.Mall.MP.WebSite/      # Main MVC web application (entry point)
├── Mc.Mall.MP.Business/     # Business logic layer
├── Mc.Mall.MP.Repository/   # Data access layer (MongoDB)
Mc.Mall.Shared/
├── Mc.Mall.ViewModel/       # Shared DTOs and view models
```

## Build & Run

This is a Visual Studio solution. Open `Mc.Mall.MP.WebSite\Mc.Mall.MP.WebSite.sln` in Visual Studio and run via IIS Express or local IIS. There is no CLI build script.

Environment is controlled by `Web.config` variants:
- `Web.Debug.config` — local/test
- `Web.pre.config` / `Web.preprd.config` — pre-production
- `Web.prd.config` — production

The `EnvironmentType` appSetting governs runtime behavior: `0` = local/test, `1` = pre-prod, `2` = prod.

## Architecture

### Layered pattern
- **Controller** → **Business** → **Repository** — strict top-down dependency; controllers never call repos directly.
- All controllers inherit `BaseController`, which applies `[CheckLogin]`, `[Basic]`, and `[TracingLog]` filters globally.
- `BaseController` provides `JsonSuccess`/`JsonError` helpers and an `Identity` property (current user context via `MPUserIdentity`).

### Data stores
- **MongoDB** — primary persistence, accessed through `Mc.Mall.MP.Repository` classes (e.g. `ShopRepo`, `MallRepo`).
- **Redis** — caching (StackExchange.Redis), configured via `Cache_Home`, `Cache_Mall`, `Cache_Theme`, `Promotion_Host` keys in `Web.config`.

### External service clients (RPC)
All initialized in `App_Start/ServiceConfig.cs` using `Raven.Rpc.HttpProtocol.RpcHttpClient`:
- `OPServiceClient` — WeChat/OP operations
- `Mc.ClientUser.Service.Client.APIClient` — user center
- `Mc.CardVoucher.Service.Client.APIClient` / `Mc.Coupon.API.Client` — coupons/vouchers
- `Mc.Mall.Client.APIClient` — mall service
- `Mc.MessageCenter.Client` / `Mc.MessageCenter2.Client` — message center
- `Mc.AppStore.Client.APIClient` — service marketplace
- Various others: Lottery, Fun (新版抽奖), Tuan, VIP, etc.

### Areas
- `Areas/API/` — Web API controllers for external/mobile clients
- `Areas/PQR/` — PQR (scan code) functionality

### Configuration
`WebConfig.cs` is the single static class that reads all `appSettings` and `connectionStrings`. Add new config keys there, not inline in code.

### Filters (`Filter/`)
- `CheckLoginAttribute` — enforces authentication
- `BasicAttribute` — populates `Identity` with mall context
- `CheckPermissionAttribute` — role/permission gate
- `TracingLogAttribute` — distributed tracing via Kafka

### XSS protection
`BaseController.OnActionExecuting` runs `HtmlSanitizer` (Ganss.XSS) on all form inputs. Fields that intentionally contain HTML (e.g. `pageData`, `remark`) are listed in `pageIgnoreKeys` — add new ones there if needed.

### Views
- `Views/` — Razor `.cshtml` per controller
- `html/` / `htmlV2/` — static/template HTML files
- `Json/` / `JsonV2/` — JSON config/template files used by page-build features

### Business module layout
Business and Repository layers are organized by domain: `Shop/`, `Mall/`, `Activity/`, `Coupon/`, `Operation/`, `PageBuild/`, `PageBuildV2/`, etc. Each domain typically has one `*Business.cs` and one `*Repo.cs`.

## Key Conventions

- JSON responses use `{ Code: 200/400, data: ..., msg: ... }` — always go through `JsonSuccess`/`JsonError`.
- Distributed tracing context is propagated automatically via `Raven.Rpc.Tracing`; don't bypass it.
- Business logs go via `Mallcoo.BzLog.RMQ.RabbitMQClient` (initialized in `Global.asax.cs`).
- Image URLs are constructed from `DynamicImagePath` + `DynamicImgFolder` config keys.
