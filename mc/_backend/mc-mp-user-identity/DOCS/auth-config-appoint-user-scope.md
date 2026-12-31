# 登录设置：指定用户生效范围说明

> 配置页面：[登录设置编辑](https://mp.mallcoo.cn/a/pmsn/authconfig/edit)（PmsnManager `/a/pmsn/authconfig/edit`）  
> 排查分支：`master_joycity`  
> 记录日期：2026-07-22

## 1. 登录设置包含的功能

| 配置项 | 主要字段 | 作用 |
|--------|----------|------|
| 登录二次验证 | `IsAuth`、`AuthType` | 登录时启用手机验证码或 Google 动态口令 |
| 闲置自动退出 | `IsAutoLogOut`、`AutoLogOutMinute` | 无操作超过设定分钟数后自动登出 |
| 定期强制修改密码 | `IsForceModifyPassword`、`ModifyValidDays` | 密码超过周期后强制改密 |
| 生效账号范围 | `HasAppointUser`、`AppointUserName` | `0` = 全部用户；`1` = 仅名单内用户（`;` 分隔） |

数据存储：`AuthConfig` 集合（MongoDB），实体见 `mc-mpuser-model/.../mall/pojo/AuthConfig.java`。

---

## 2. 「指定用户生效」的产品含义

选择 **指定用户生效**（`HasAppointUser = 1`）时，上述三类安全策略（二次验证、闲置退出、强制改密）**理论上应仅对** `AppointUserName` 中列出的账号生效；名单外用户等同于**未配置**该登录策略。

配置 UI 见 .NET PmsnManager：`Mallcoo.MPUserIdentity/.../Views/AuthConfig/Edit.cshtml`（生效账号范围单选 + 用户名文本框）。

---

## 3. 两套登录与鉴权链路

MP 后台存在 **Java** 与 **.NET** 两套实现，行为不一致：

```
用户浏览器
    │
    ├─► .NET Portal（Mallcoo.MPUserIdentity）
    │       Mc.MPUserIdentity.Portal.HostWeb
    │       HomeController.PostLogin、login.js
    │       典型入口：passport 登录页 → 跳转 mp.mallcoo.cn
    │
    └─► Java passport（本仓库 mc-mp-user-identity）
            mc-mpuser-passport-host
            HomeController / AuthController
            getUserAuthConfig() 含指定用户过滤

进入 MP 后台页面后
    │
    └─► .NET Authorizer（Mallcoo.MPUserIdentity）
            调用 Java auth-host：POST /authConfig/isPasswordEffect
            校验密码是否在有效期内（强制改密）
```

| 组件 | 技术栈 | 所在仓库 |
|------|--------|----------|
| .NET Portal | C# / ASP.NET MVC | `Mallcoo.MPUserIdentity` |
| Java passport | Java / Spring Boot | `mc-mp-user-identity`（`mc-mpuser-passport-host`） |
| 页面访问改密校验 | .NET Authorizer → Java API | `Mallcoo.MPUserIdentity` + `mc-mpuser-auth-host` |
| 登录配置管理页 | .NET PmsnManager | `Mallcoo.MPUserIdentity` |
| 闲置退出（前端） | settimeFF.js → GetUserAuthConfig | `Mallcoo.MPUserIdentity` PmsnManager |

---

## 4. 指定用户过滤：各功能实际生效情况

### 4.1 会尊重「指定用户」（仅 Java 部分链路）

以下路径通过 `getUserAuthConfig()`：若 `HasAppointUser = 1` 且当前用户名不在 `AppointUserName` 中，则返回 `null`，配置对该用户不生效。

| 功能 | 代码位置 | 说明 |
|------|----------|------|
| 登录二次验证 | `mc-mpuser-passport-host/.../HomeController.java` → `buildUserCheck()` | 仅 Java 登录 |
| 登录时强制改密 | 同上 → `postLogin()` 内 `getUserAuthConfig()` | 仅 Java 登录 |
| 登录二次验证 / 强制改密 | `mc-mpuser-passport-host/.../AuthController.java` → `getUserAuthConfig()` | 与 HomeController 逻辑一致 |
| 查询当前用户登录配置 | `mc-mpuser-pmsn-host/.../FrameController.java` → `GET /authConfig/current` | 非指定用户返回 `null` |

指定用户判断逻辑（Java，多处相同）：

```java
if (authConfig.getHasAppointUser() != null && authConfig.getHasAppointUser().equals(1)) {
    var appointUserName = authConfig.getAppointUserName();
    if (StringUtils.isNotBlank(appointUserName)) {
        if (appointUserName.contains(user.getName())) {
            return authConfig;
        } else {
            return null;
        }
    }
}
```

> **注意**：当前使用 `String.contains()` 子串匹配，未按 `;` 做精确账号匹配，存在误匹配风险（如 `admin` 匹配 `admin_test`）。

### 4.2 不会尊重「指定用户」（仍对全员生效）

| 功能 | 代码位置 | 说明 |
|------|----------|------|
| 页面访问强制改密 | `Mallcoo.MPUserIdentity/.../Auth/Authorizer.cs` | 调用 `IsPasswordEffect`，不传入用户名 |
| 密码有效期 API | `mc-mall-core/.../AuthConfigService.checkPassForceModifyPassword()` | 仅按 `ModifyValidDays` 与 `updateDays` 比较 |
| 密码有效期 API 入口 | `mc-mpuser-auth-host/.../AuthConfigController.isPasswordEffect()` | 请求体 `GetAuthConfigRequest` 无用户名字段 |
| 闲置自动退出 | `Mallcoo.MPUserIdentity/.../AuthConfigController.GetUserAuthConfig()` | 直接 `GetByMallGroup`，无指定用户过滤；前端 `settimeFF.js` 调用 |
| 登录二次验证 | `Mallcoo.MPUserIdentity/.../Portal/HomeController.cs` → `PostLogin` | 直接 `GetByMallGroup` |
| 登录时强制改密 | 同上 | 直接 `GetByMallGroup`，且强制改密时设 `firstLogin = true`（与 Java 不同） |

### 4.3 汇总表

| 功能 | 指定用户是否生效 | 主要链路 |
|------|------------------|----------|
| 登录二次验证 | **部分** | Java passport ✅；.NET Portal ❌ |
| 登录时强制改密 | **部分** | Java passport ✅；.NET Portal ❌ |
| 页面访问强制改密 | **否** | Authorizer + `isPasswordEffect` 对全员校验 |
| 闲置自动退出 | **否** | .NET `GetUserAuthConfig` 对全员生效 |

---

## 5. 已知问题：120 天周期 + 指定用户

### 5.1 现象（大悦城 / 标准环境反馈）

- 修改密码周期设为 **120 天** 后，登录**不跳转**改密页；
- 同时配置 **指定用户生效** 时，出现**全员无法正常使用**；
- 改为 **365 天** 后恢复「正常」。

### 5.2 原因分析

1. **周期缩短**：更多用户 `ModifyPasswordTime` 距今天数 ≥ 120，`isPasswordEffect` 返回 `false`（密码视为过期）。
2. **指定用户未在页面链路生效**：登录时 Java 可能对非指定用户跳过强制改密，但进入后台后 `Authorizer` 仍对**全员**调用 `IsPasswordEffect`，过期用户被 `loginInRedirectAct` 拦截。
3. **Java 登录不跳转改密页**：密码过期时 Java 返回 `forceModifyPwd = 1` 但 `firstLogin = 0`；而 `login.js` 仅在 `res.firstLogin == true` 时处理 `forceModifyPw`，导致不跳转改密页。
4. **Java 登录先写 Cookie 再判改密**：`HomeController.postLogin()` 在强制改密判断之前已 `writeCookie`，用户处于「已登录但未改密」的中间状态。
5. **365 天掩盖问题**：多数人密码未超过 365 天，`isPasswordEffect` 通过，问题不明显。

### 5.3 相关代码引用

**Java 登录：强制改密时 firstLogin = false**

`mc-mpuser-passport-host/.../HomeController.java`：

```java
if (authConfig.getModifyValidDays() <= passwordModifyDays) {
    return buildPostLoginDTO(..., false, ..., 1);  // firstLogin=false, forceModifyPwd=1
}
```

**.NET 登录：强制改密时 firstLogin = true**

`Mallcoo.MPUserIdentity/.../Portal/HomeController.cs`：

```csharp
firstLogin = true;
return Json(new { firstLogin = firstLogin, forceModifyPw = 1, ... });
```

**前端：仅 firstLogin 时处理 forceModifyPw**

`Mallcoo.MPUserIdentity/.../assets/scripts/login.js`：

```javascript
else if (res.firstLogin) {
    if (res.forceModifyPw == 1) {
        url = "/Home/PasswordChange?...&isForceModifyPW=true";
    }
}
```

**页面访问：不区分指定用户**

`mc-mall-core/.../AuthConfigService.java`：

```java
public boolean checkPassForceModifyPassword(Integer updateDays, Long mallId, Long groupId, Integer authOrgType) {
    AuthConfig authConfig = authConfigDao.getByMallGroup(...);
    if (authConfig == null || !authConfig.isForceModifyPassword()) {
        return true;
    }
    if (updateDays < 0 || authConfig.getModifyValidDays() <= updateDays) {
        return false;
    }
    return true;
}
```

---

## 6. 建议修复方向

1. ~~**`checkPassForceModifyPassword` / `IsPasswordEffect`**：`HasAppointUser = 1` 时，非名单用户直接返回 `true`（通过）。~~ **已实现：Java 从 URL 参数 `_token` 解析当前用户，无需请求体传 `UserName`**
2. ~~**.NET `Authorizer`**：调用 `IsPasswordEffect` 时传入当前登录用户名。~~ **已改为 Token 方案：`_token` 由 `AuthAPIClient.DefaultUrlParametersHandler` 自动附加，无需改客户端**
3. **`.NET Portal PostLogin`**：读取配置前增加与 Java 一致的指定用户过滤（待办）
4. **`.NET GetUserAuthConfig`（闲置退出）**：增加指定用户过滤（待办）
5. **Java 登录**：密码过期时设 `firstLogin = true`，或前端在 `forceModifyPw == 1` 时也跳转改密页（待办）
6. ~~**指定用户匹配**：将 `contains()` 改为按 `;` 分隔的精确账号匹配。~~ **已在 isPasswordEffect 链路实现**

---

## 7. mpauth.service 强制改密校验排查

> **mpauth.service** 对应本仓库模块 **`mc-mpuser-auth-host`**（`spring.application.name=mp-user-auth`）。  
> 排查结论：**mpauth.service 本身不在登录接口里做强制改密**；它只提供密码有效期 API，由 MP 各后台站点在**登录后每次进页**时调用。

### 7.1 mpauth.service 内相关能力

| 项目 | 说明 |
|------|------|
| 登录接口 | **无**（登录在 passport / .NET Portal） |
| 强制改密 Filter/Interceptor | **无**（仅有 `TraceFilter`、`CorsFilter`） |
| 相关 API | `POST /authConfig/isPasswordEffect` |
| 实现 | `AuthConfigController` → `AuthConfigService.checkPassForceModifyPassword()` |

```java
// mc-mpuser-auth-host/.../AuthConfigController.java
@RequestMapping(value = "/isPasswordEffect", method = {RequestMethod.GET, RequestMethod.POST})
public boolean isPasswordEffect(@RequestBody GetAuthConfigRequest authConfig,
                                @RequestParam("_token") String token) {
   CMSUser user = authTokenService.getUserByToken(token);
   String userName = user != null ? user.getName() : null;
   return authConfigService.checkPassForceModifyPassword(
       authConfig.getUpdateDays(), authConfig.getMallId(),
       authConfig.getGroupId(), authConfig.getAuthOrgType(), userName);
}
```

请求体 `GetAuthConfigRequest` 不含用户名；当前用户由 URL 参数 `_token` 解析（与 `user/get` 等接口一致）。`.NET AuthAPIClient` 已通过 `DefaultUrlParametersHandler` 自动附加 `_token`，**仅需部署 mpauth.service（Java）即可生效**。

### 7.2 谁在登录后触发校验

强制改密**不是** mpauth.service 主动拦截，而是 MP 后台 .NET 站点上的 **`CheckTokenAttribute`** 在每次 Action 执行前调用 **`Authorizer.Init`**，再 RPC 调用 mpauth.service：

```
用户已登录（Cookie 有效）
    → 访问 mp.mallcoo.cn/a/... 任意后台页
    → CheckTokenAttribute.OnActionExecuting
    → Authorizer.Init(..., loginInRedirectAct: GetLoginRedirect)
    → AuthAPIClient.IsPasswordEffect(...)  // POST authConfig/isPasswordEffect
    → 若返回 false → GetLoginRedirect → 跳转登录页（非改密页）
```

客户端 URL 配置：`authConfig/isPasswordEffect`（见 `AuthAPIUrlConfig.DeclareUserIsPassInValidCycle`）。

### 7.3 哪些账号会被校验

**会校验**（`Authorizer` 内硬编码三种身份）：

| 用户类型 | `AuthOrgType` | 匹配配置维度 |
|----------|---------------|--------------|
| 单商家用户 `ShopUser` | Shop | 商场 `MallID` |
| 单商场用户 `MallUser` | Mall | 商场 `MallID` |
| 集团商场用户 `MallGroupUser` | Group | 集团 `GroupID` |

**不会走此校验**：

- 内部用户 `InnerUser`
- 运营/总部用户 `OperatingUser`
- 区域账号 `GroupMallUser`
- 连锁商户等其它 `IdentityType`

对上述三类用户：只要其商场/集团存在 **`IsForceModifyPassword = true`** 的 `AuthConfig`，且密码修改天数 ≥ `ModifyValidDays`，**该用户所属组织下的所有此类账号都会校验**，**不区分** `HasAppointUser` / `AppointUserName`。

### 7.4 校验逻辑（mpauth.service 侧）

```java
// mc-mall-core/.../AuthConfigService.checkPassForceModifyPassword
AuthConfig authConfig = authConfigDao.getByMallGroup(...);  // 无指定用户过滤
if (authConfig == null || !authConfig.isForceModifyPassword()) {
    return true;   // 通过
}
if (updateDays < 0 || authConfig.getModifyValidDays() <= updateDays) {
    return false;  // 不通过 → 调用方认为密码过期
}
return true;
```

- `updateDays < 0`：无 `ModifyPasswordTime` 时，.NET 传 `-100`，也会判为不通过。
- 返回值语义：`true` = 密码仍在有效期内；`false` = 需强制改密。

### 7.5 与「指定用户生效」的关系

| 环节 | 是否尊重指定用户 |
|------|------------------|
| mpauth.service `isPasswordEffect` | **否** |
| .NET `Authorizer` 调用方 | **否**（未传 userName） |

因此：**配置「指定用户生效」后，登录后页面访问链路仍会对该组织下全部商家/商场/集团用户做强制改密校验**，与配置意图不一致。这也是 120 天周期 + 指定用户时「全员进不去后台」的直接原因之一。

### 7.6 过期后的跳转行为

`CheckTokenAttribute.GetLoginRedirect` 在密码过期时 **跳转到登录页 `LoginUrl`**，**不是** Portal 的 `/Home/PasswordChange` 改密页。  
这与「登录时不跳改密页、进后台又被踢回登录」的现象一致。

---

## 8. 关键文件索引

### 本仓库（mc-mp-user-identity / mpauth.service）

| 文件 | 说明 |
|------|------|
| `mc-mpuser-auth-host/.../ServiceInitializer.java` | mpauth.service 启动类 |
| `mc-mpuser-auth-host/.../FilterConfig.java` | 无强制改密 Filter |
| `mc-mpuser-auth-host/.../AuthConfigController.java` | **`POST /authConfig/isPasswordEffect`**（登录后改密校验唯一入口） |
| `mc-mpuser-model/.../AuthConfig.java` | 登录配置实体 |
| `mc-mall-core/.../AuthConfigService.java` | `checkPassForceModifyPassword` |
| `mc-mpuser-passport-host/.../HomeController.java` | Java 登录 + `getUserAuthConfig` |
| `mc-mpuser-passport-host/.../AuthController.java` | Java 登录（同上） |
| `mc-mpuser-pmsn-host/.../FrameController.java` | `GET /authConfig/current` |
| `mc-mpuser-pmsn-host/.../AuthConfigController.java` | 登录配置 CRUD API |
| `mc-mpuser-contract/.../GetAuthConfigRequest.java` | 密码有效性请求 DTO（当前无 userName） |

### Mallcoo.MPUserIdentity（.NET，同级目录）

| 文件 | 说明 |
|------|------|
| `.../PmsnManager/Views/AuthConfig/Edit.cshtml` | 登录设置编辑页 UI |
| `.../PmsnManager/assets/scripts/authconfig/edit.js` | 编辑页保存逻辑 |
| `.../PmsnManager/assets/scripts/settimeFF.js` | 闲置退出 |
| `.../PmsnManager/Controllers/AuthConfigController.cs` | `GetUserAuthConfig` |
| `.../Portal/Controllers/HomeController.cs` | .NET 登录 `PostLogin` |
| `.../Portal/assets/scripts/login.js` | 登录前端 |
| `.../AuthService.MVCStandard/Auth/Authorizer.cs` | **登录后**每次进页调用 `IsPasswordEffect` |
| `.../AuthService.MVCStandard/CheckTokenAttribute.cs` | 挂载 Authorizer；过期时 `GetLoginRedirect` |
| `.../AuthService.Client/AuthAPIUrlConfig.cs` | `authConfig/isPasswordEffect` 路径 |
