# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Repository layout

This is the **mallcoo 团购 (group-buy) system** — a .NET 6 microservices monorepo. All source lives under `source/`; authoritative per-project spec docs live in `rules/` (Chinese) with `rules/rules-main.md` as the navigation index. Read the matching `rules/Mc.Tuan.*.rules` file before non-trivial work in a project.

There is **no single root solution**. Four independent `.sln` files in `source/` each scope one deployable area — open the one matching the work:

| Solution | Host project(s) | Purpose |
|---|---|---|
| `Mc.Tuan.API.sln` | `Mc.Tuan.API.HostWeb` (REST, port 9013), `Mc.Tuan.Service.HostWeb` (RPC) | Core API + RPC service. The "master" sln — also contains all shared libs. |
| `Mc.Tuan.MP.sln` | `Mc.Tuan.MP.WebSite` | WeChat mini-program backend (C-side) |
| `Mc.Tuan.Job.sln` | `Mc.Tuan.Job.Host` | Quartz + RabbitMQ background worker |
| `Mc.Tuan.ClientApp.sln` | `Mc.Tuan.ClientApp.WebSite` | B-side MVC web (Razor) |

Build/restore a single solution, not the whole tree: `dotnet build source/Mc.Tuan.API.sln`. The SDK installed is .NET 10; all projects target `net6.0`, so use `dotnet build` directly (no global.json). There are **no test projects** — verification is manual via the developer endpoints each host exposes.

## Architecture

### Host startup pattern
Every host uses minimal-hosting `Program.cs` and follows the same sequence (see `source/Mc.Tuan.API.HostWeb/Program.cs` as the canonical example):
1. `builder.ConfigureMallcooMvc*Hosting(...)` — Mallcoo framework bootstrap (enables min threads, heartbeat logging, body/form model binding). `EnableExceptionFilter = false` because custom filters handle errors.
2. `AddControllers` with `McErrorFilterAttribute` + `GlobalExceptionFilter`; `SuppressModelStateInvalidFilter = true` (legacy compat — invalid enum values must NOT auto-400).
3. `IOCRegister.InitIOCRegister(services, configuration)` — scans assemblies named in `appsettings.json` `"Dependency"` array for `[DependencyIoc]`-attributed classes.
4. Register singletons: `TaskBoot`, `TaskCenter`, `TaskRepository`, `MQTaskStorage`, and the external-service clients in `Mc.Tuan.AllClientService`.
5. `GlobalAppContext.ServiceProvider = services.BuildServiceProvider()` — static service locator used throughout (legacy).
6. `GlobalConfigContainerUtil.Init(configContainer)` — binds `appsettings.json` to `GlobalConfigContainer`.
7. External RPC clients (`Mc.ClientUser`, `Mc.PayCenter`, `Mc.Common`, `Mc.MessageCenter`, `Mc.Coupon` v2, `Mc.MemberPro`, `Mc.Market`) initialized as statics via `RpcHttpClient` + `RegistTracing`.

### Dependency injection convention (important)
This is NOT standard `services.AddScoped<IFoo, Foo>()`. Implementations are decorated with `[DependencyIoc(typeof(IXxxRepository))]` (`source/Mc.Tuan.Shared/Mc.Tuan.Util/IOC/DependencyIocAttribute.cs`). `IOCRegister` reflects over assemblies listed in the `"Dependency"` config array and registers them as **singletons**.

When adding a new Service or Repository you must: (a) add the `[DependencyIoc(typeof(IXxx))]` attribute on the impl class, and (b) ensure the impl's assembly is listed in the host's `appsettings.json` `"Dependency"` array (e.g. `Mc.Tuan.Repository`, `Mc.Tuan.Service`). Otherwise it won't resolve.

### Layering (within `Mc.Tuan.API.sln`)
`Controllers` (Mc.Tuan.API) → `Service` (Mc.Tuan.Service, interfaces under `Abstract/`) → `Repository` (Mc.Tuan.Repository, interfaces under `Abstract/`) → DB. DTOs in `Mc.Tuan.API.ContractModel`; entities/enums/config in `Mc.Tuan.Shared/*`. MP mirrors this with `Business` instead of `Service`.

### Data storage — dual database (important)
Most collections are in **MongoDB** (db name `Tuan`, conn `MongoDB_Tuan`), via `BaseRepository_Mongo<TEntity,TKey>` / `BaseSyncRepository` in `Mc.Tuan.BaseRepository/Mongo/`. But **orders and refunds live in MySQL** (conn `TuanMySqlDB`), accessed with Dapper via `AdoTypeHelper` — see `OrderRepository.cs`, `RefundOrderRepository.cs`, `CommonRepository.cs`. Each repository picks its base accordingly; don't assume one DB. `OrderRepository` even has an `EFRepositoryBase` base commented out — Dapper/Ado is the active path.

### Configuration & environments
- `GlobalConfigContainer` is the bound config root; access via `GlobalConfigContainerUtil.Instance()` or the static façade `ConfigContainer` (`source/Mc.Tuan.Shared/Mc.Tuan.Config/ConfigContainer.cs`).
- Multi-env files per host: `appsettings.json`, `appsettings.Development.json`, `appsettings.test.json`, `appsettings.product.json`.
- **Env gotcha**: `UserTokenCache.Database` is `0` in test and `6` in production — the appsettings comment flags this as a pre-deploy checklist item.

### JSON serialization conventions
Newtonsoft.Json, configured the same in every host:
- `DateFormatString = "yyyy-MM-dd HH:mm:ss"`
- `NullValueHandling = Ignore`
- `DefaultContractResolver` — **preserves C# property casing** (NOT camelCase). Contract DTOs must use the exact casing clients expect.

### Background tasks
`Mc.Tuan.TaskLib` (`TaskBoot` / `TaskCenter` / `TaskRepository` / `MQTaskStorage`) is a Mongo-backed task abstraction used by both API and Job hosts. `Mc.Tuan.Job.Host` additionally runs Quartz (jobs declared in `quartz_jobs.xml`) and RabbitMQ subscribers (`MqJobService/`: `MQTuanCouponRuleJob`, `MqUseCouponSubJob`, `MqOrderShareProfitResultSubJob`, `MqFundUnFreezeResultSubJob`). Key queues: `TuanCouponRule`, `OrderShareProfit`, `FundUnFreeze`, `UseCoupon`.

### External service dependencies
Pay center, coupon center (v2), marketing center, mall service, user/member center, message center, PMS — all called as RPC clients over `Raven.Rpc.HttpProtocol`. Tracing flows to Kafka (`kafka_tracelog`).

## Conventions for changes

- **Naming**: `XxxController` / `XxxService` / `XxxRepository`; DTOs in `ContractModel` with `Request`/`Response` suffix; interfaces in `*/Abstract/I*.cs`.
- **Error handling**: throw within Service/Repository; `McErrorFilterAttribute` + `GlobalExceptionFilter` produce the unified response. Don't re-add framework exception filters.
- **Async**: repository/service methods are `Task`-returning; there's a `BaseSyncRepository` for the rare sync Mongo path.
- **Logging**: NLog (`NLog.config` per host); use `new Log(nameof(X))`.
- **Comments**: source comments are mixed Chinese/English; match the surrounding file.
- **Commit messages** (from `git log`): short Chinese imperative phrases, e.g. `增加返回小图`, `实体类处理`. Follow that style.

## Working with this repo

- The active branch is `dev_xyc_AI`; integration flows through `develop_batch` → `master`.
- `rules/rules-main.md` and the per-project `.rules` files are the authoritative architecture reference — consult them for module-level detail not repeated here.
- `.joycode/` and `exclude/` are tooling artifacts, not source.
