# 配置接口网关路径匹配（MainController）

> 项目：`mc.openplatform.core`  
> 站点：`openapi10.mallcoo.cn` / `openapi10-t.mallcoo.cn`（`Mc.OpenPlatform.ClientApp.WebApi`）  
> 代码：`Mc.OpenPlatform.ClientApp.WebApi/Controllers/MainController.cs`  
> 创建时间：2026-09-17  
> 关联：接口配置状态见 [api-config-status.md](./api-config-status.md)

---

## 一、背景

MP 后台「接口配置」保存的对外地址，不会直接映射到某个业务 Controller，而是统一进入 **`/Main/...` 网关**。`MainController.PostCall1` 命中后，把当前路径交给 `Service_Open2` 的 `apiConfig/invoke`，再按 `ApiConfig.ApiUrl` 转发到真实内部接口。

请求要先被 ASP.NET Core **属性路由**收下。路由模板匹配失败时，Kestrel 直接返回 **HTTP 404、空 body**，不会进入 Action，也不会去查 `ApiConfig`。

对外访问形态：

```
https://openapi10-t.mallcoo.cn/Main/{ApiUrl}
```

`{ApiUrl}` 必须同时满足下文的段数与字符约束。接口配置里填的路径，和调用方实际访问的路径，都要按这套规则来。

---

## 二、路由模板

`PostCall1` 挂了 6 条模板，分成两类。属性路由里的 `[[` / `]]` 是对 `[` / `]` 的转义，实际正则见第三节。

### 2.1 单业务（version 在第 2 段）

| 模板 | Main 之后段数 |
|------|----------------|
| `Main/{biz1}/{version}/{act1}` | 3 |
| `Main/{biz1}/{version}/{act1}/{act2}` | 4 |
| `Main/{biz1}/{version}/{act1}/{act2}/{act3}` | 5 |

示例：`/Main/UserIdentity/V1/Records/Types/Byuser`

### 2.2 双业务（version 在第 3 段）

| 模板 | Main 之后段数 |
|------|----------------|
| `Main/{biz1}/{biz2}/{version}/{act1}` | 4 |
| `Main/{biz1}/{biz2}/{version}/{act1}/{act2}` | 5 |
| `Main/{biz1}/{biz2}/{version}/{act1}/{act2}/{act3}` | 6 |

示例：`/Main/User/Identity/V1/Records/Types/Byuser`

**硬限制：`version` 后面最多 3 段动作（`act1` / `act2` / `act3`）。没有第 4 段动作槽。**

---

## 三、段约束（regex）

| 槽位 | 正则 | 允许 | 不允许 |
|------|------|------|--------|
| `biz1`、`biz2` | `^[a-zA-Z]*$` | 纯字母，如 `UserIdentity`、`Coupon` | 数字、下划线、横杠：`User2`、`By_User`、`By-user` |
| `version` | `^[vV0-9]*$` | `V1`、`v2`、`V10` | `Version1`、`1.0`、`V1-beta` |
| `act1`、`act2`、`act3` | `^[a-zA-Z]*$` | 纯字母，如 `Records`、`Types`、`Byuser` | 同 biz：数字 / `_` / `-` |

大小写不敏感匹配字母；`V1` 与 `v1` 都能进 `version`。空段不合法。

---

## 四、匹配逻辑

按路径从左到右拆段（不含域名，含 `Main`）：

```
/Main/{seg1}/{seg2}/{seg3}/...
```

1. 第一段必须是 `Main`，否则走其它 Controller；没有对应 Action 时同样是 HTTP 404。
2. 数 `Main` 之后的段数 `N`：
   - `N < 3`：不够 `biz + version + act1`，404。
   - `N > 6`：超过最长模板，404。
   - `N = 3~5`：可尝试「单业务」或「双业务」（双业务至少 4 段）。
   - `N = 6`：**只能**走双业务模板，且第 3 段必须是 `version`。
3. 单业务绑定：`seg1=biz1`，`seg2=version`，其后为 `act1..act3`。此时 `seg2` 必须匹配 `^[vV0-9]*$`。
4. 双业务绑定：`seg1=biz1`，`seg2=biz2`，`seg3=version`，其后为 `act1..act3`。此时 `seg2` 必须是纯字母，`seg3` 必须是 version。
5. 任一槽位不满足正则 → 该模板失败。全部模板失败 → **HTTP 404、空 body、`Server: Kestrel`**。
6. 任一模板成功 → 进入 `PostCall1`，再走鉴权与 `apiConfig/invoke`。此后的失败是 JSON 业务码，HTTP 一般为 200。

`N = 6` 且第 2 段是 version（如 `V1`）时，双业务模板要求第 2 段为纯字母，第 2 段 `V1` 含数字，单业务模板又吃不下 6 段，因此 **必然 404**。这是「version 后动作超过 3 段」的典型形态。

---

## 五、命中后传给 invoke 的 Url

路由命中后：

```csharp
var url = HttpContext.Request.Path.Value;
// 仅当请求头 IsRedirect=1 时：去掉 "/main/" 再小写
result = await ApiConfigInvokeAsync(new { Url = url, Data, BasicInfo });
```

| 场景 | 传给 `apiConfig/invoke` 的 `Url` |
|------|----------------------------------|
| 调用方直接打 `/Main/...` | 原始 Path，一般仍带 `/Main/` 前缀 |
| 鉴权判定需重定向（头 `IsRedirect=1`） | Path 小写后去掉 `/main/` |

`OpenAuthCheck` 对「非 `/Main` 路径但需要走配置接口」会内部再 POST 到 `Main{原Path}`，并带上 `IsRedirect=1`。直接访问 `/Main/...` 时不会做这一步剥离。

因此：**接口配置里的 `ApiUrl` 必须与 invoke 实际拿到的 Path 一致**（是否含 `/Main`、是否小写，以运行时为准）。路径先过不了路由，则根本不会去比对 `ApiUrl`。

---

## 六、合法 / 非法示例

以业务 `UserIdentity`、版本 `V1`、动作 `Records/Types/Byuser` 为例。

| 路径 | 结果 | 原因 |
|------|------|------|
| `/Main/UserIdentity/V1/Records/Types/Byuser` | 可命中 | 单业务，version 后 3 段 |
| `/Main/UserIdentity/V1/Identity/Records/Types` | 可命中 | 单业务，version 后 3 段 |
| `/Main/User/Identity/V1/Records/Types/Byuser` | 可命中 | 双业务，version 后 3 段 |
| `/Main/UserIdentity/V1/Identity/Records/Types/Byuser` | **404** | version 后 4 段，无模板 |
| `/Main/UserIdentity/V1/Records/Types/Byuser/Extra` | **404** | 同上，动作第 4 段 |
| `/UserIdentity/V1/Records/Types/Byuser` | **404** | 缺少 `/Main` 前缀（除非另有同名 Controller） |
| `/Main/Main/UserIdentity/V1/Records` | 视段约束而定，易 404 | ApiUrl 里又写了一层 `Main` |
| `/Main/UserIdentity/V1/By_User` | **404** | `act` 含下划线 |
| `/Main/UserIdentity/Version1/Records` | **404** | version 不是 `v/V+数字` |

---

## 七、404 与业务错误如何区分

| 现象 | 含义 |
|------|------|
| HTTP **404**，`Content-Length: 0`，`Server: Kestrel` | **路由未命中**。先改路径段数/字符，不要查发布状态。 |
| HTTP 200，`{"Code":2,"Message":"参数异常"}` | 路由已命中，缺 AppID / Sign / PublicKey 等鉴权头。 |
| HTTP 200，`SERVICE_STATUS_NOT_PUBLISH` | 已进 invoke，`ApiConfig.Status = 0` 待发布。 |
| HTTP 200，`SERVICE_STATUS_IS_DOWN` | 已进 invoke，Status = 2 已下架。 |
| HTTP 200，`SERVICE_DUPLICATE` | 同一 ApiUrl 存在多条 Status 为 1 或 3 的记录。 |

测试环境预发布（Status=1）与生产已上线（Status=3）都可以被 invoke；这些状态问题**不会**变成 Kestrel 空 404。

---

## 八、配置 ApiUrl 时怎么写

1. 对外完整地址 = `https://openapi{env}.mallcoo.cn/Main/` + `ApiUrl`。
2. `ApiUrl` **不要**再写一遍 `Main`。
3. 结构只能是下面之一：
   - `{Biz}/{Version}/{Act1}`
   - `{Biz}/{Version}/{Act1}/{Act2}`
   - `{Biz}/{Version}/{Act1}/{Act2}/{Act3}`
   - `{Biz1}/{Biz2}/{Version}/{Act1}` … 最多再加 `Act2`、`Act3`
4. 需要 `Identity/Records/Types/Byuser` 这种 4 段动作时，必须把其中一段并进 biz，或删掉一段，例如：
   - `UserIdentity/V1/Records/Types/Byuser`
   - `User/Identity/V1/Records/Types/Byuser`
5. 各段只使用字母；版本只用 `V`/`v` + 数字。

---

## 九、排查顺序

1. 看响应是不是 **Kestrel 空 404**。是 → 只查本节路由，不查 Mongo `ApiConfig`。
2. 数 `/Main/` 后面有几段，version 后面有几段动作（必须 ≤ 3）。
3. 逐段核对正则（字母 vs `V+数字`）。
4. 确认调用 URL 带 `/Main`，且与配置的 `ApiUrl` 一致。
5. 路由已变成 HTTP 200 的 JSON 后，再查鉴权头和 [ApiConfig Status](./api-config-status.md)。

---

## 十、实测记录（2026-09-17，openapi10-t）

| 请求 | HTTP | Body |
|------|------|------|
| `GET/POST /Main/UserIdentity/V1/Identity/Records/Types/Byuser` | 404 | 空 |
| `GET /Main/UserIdentity/V1/Records/Types/Byuser` | 200 | `{"Code":2,"Message":"参数异常"}` |
| `GET /Main/UserIdentity/V1/Identity/Records/Types` | 200 | `{"Code":2,"Message":"参数异常"}` |

第一条 version 后 4 段，确认是路由段数超限，不是接口未配置。

---

## 十一、相关代码

| 模块 | 路径 | 职责 |
|------|------|------|
| 网关路由 | `Mc.OpenPlatform.ClientApp.WebApi/Controllers/MainController.cs` | `/Main/...` 模板匹配，调用 invoke |
| 鉴权 / 内部重定向 | `Mc.OpenPlatform.Client.Auth/Filters/OpenAuthCheck.cs` | 非 Main 路径可改写为 `Main{Path}` |
| invoke 入参 | `Mc.OpenPlatform.Service2.Client/ContractModel/.../ApiConfigInvokeParam.cs` | `url` / `data` / `basicInfo` |
| invoke 客户端 | `Mc.OpenPlatform.Service2.Client/APIClient.cs` | `apiConfig/invoke` |
| 配置状态 | [api-config-status.md](./api-config-status.md) | 发布 / 预发布 / 下架 |
