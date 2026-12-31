# dev 环境认证旁路设计

## 背景

本地 dev 调试时，后端依赖 jar `mc-mpuser-auth-filter:3.0.1` 的 `LoginInterceptor` 拦截所有请求，强制调用 `mpuser.api.url`（测试环境 `http://mpauth.service-t.mallcoo.cn/`）验 token 并取 `CMSUserDTO`。本地若无法连通该认证域（VPN/网络隔离），所有接口返回未登录，前端无法调试。

当前 dev 的 `mp_session` 已由前端 `.env.development` 的 `VITE_DEV_MP_SESSION` 写死注入 cookie。但 operatorId/operatorName 仍依赖后端调 `mpuser.api.url` 获取，本地网络不通时拿不到。

## 目标

dev 环境加一个开关 `mallcoo.auth.bypass.enabled`：
- 开关为 **true**：跳过 jar 内 `LoginInterceptor`（不调 `mpuser.api.url`），`CurrentUserResolver` 直接从 dev 配置文件读 operatorId/operatorName；mpSession 仍从请求 cookie 取（前端已注入）。
- 开关为 **false**（默认）：走原 jar 拦截器 + mpuser.api.url 逻辑，行为不变。test/product 不配此 key，自动 false，鉴权正常。

## 现有机制

- `WebAppConfig` 注册 jar 的 `LoginInterceptor` 拦截 `/**`
- `LoginInterceptor.preHandle`：从请求取 token → `AuthApiClientProxy.getUser(token)` → HTTP 调 `mpuser.api.url` 验证 → 成功则 `AuthContextUtil.setContext(...)`（ThreadLocal），失败返回 1001/1002 JSON
- `CurrentUserResolver.resolve(req)`：从 `AuthContextUtil.getCurrentUser()` 取 `CMSUserDTO`，组装 `CurrentUser(operatorId, operatorName, mallId, dto)`
- `TroubleshootingController.start`：调 `resolver.resolve()` 取 operatorId/operatorName/mallId，调 `extractMpSession(httpRequest)` 从 cookie 取 mpSession
- mpSession 透传：Controller → SessionFactory → TroubleshootingSession → MasterAgent → DataSourceTools/ParallelQueryDispatcher → 各工具 `Cookie: mp_session=xxx` 调外部 API
- 前端 `auth.ts`：DEV 构建时 `document.cookie = mp_session=${VITE_DEV_MP_SESSION}`，同源自动携带
- 配置机制：Maven profile + `@..@` 资源过滤，`prop/{dev,test,product}.properties` 经 `maven-resources-plugin` 替换 `application.properties` 中的 `@var@` 占位符

## 设计

### 开关

新增配置项 `mallcoo.auth.bypass.enabled`，默认 false。

| profile | 取值 | 说明 |
|---|---|---|
| dev | true（dev.properties 配 `auth.bypass.enabled=true`） | 本地调试旁路鉴权 |
| test | false（test.properties 配 `auth.bypass.enabled=false`） | 正常鉴权 |
| product | false（product.properties 配 `auth.bypass.enabled=false`） | 正常鉴权 |

> 三处 prop 文件都**必须显式写** `auth.bypass.enabled` 这个 key：`@..@` 资源过滤要求 prop 文件里有对应 key，否则 `application.properties` 中的 `@auth.bypass.enabled@` 占位符会原样残留，导致 `mallcoo.auth.bypass.enabled` 值为字符串 `@auth.bypass.enabled@`，`@Value` 解析 boolean 失败启动报错。`@Value("${mallcoo.auth.bypass.enabled:false}")` 里的 `:false` 默认值仅在属性完全不存在时兜底（如 prop 漏配），作为二道防线保留，不依赖它。

实现上用 Spring `@Value("${mallcoo.auth.bypass.enabled:false}")` 注入 boolean。

> 注：CLAUDE.md 要求配置集中到 `@ConfigurationProperties` 类。但本项目当前所有 `mallcoo.*` 配置（dify/tools/upload）均用 `@Value` 散落注入，未建统一的 `@ConfigurationProperties` 类。本次新增开关与现有风格保持一致用 `@Value`，不单独为这一个开关新建配置类（避免过度设计）。若后续统一整改，再一并迁移。

### dev 用户配置

dev.properties 新增 2 个 key（mpSession 不配，仍走 cookie）：

```properties
# dev 认证旁路：本地调试用的假操作人（仅 bypass.enabled=true 时生效）
dev.user.operator-id=10086
dev.user.operator-name=本地调试
```

application.properties 新增对应占位 + 开关：

```properties
# ===================== dev 认证旁路 =====================
# 开关：true 时跳过 mpuser 鉴权拦截器，从下方配置读操作人（仅 dev 用）
mallcoo.auth.bypass.enabled=@auth.bypass.enabled@
# 旁路时的假操作人（仅 dev.properties 填值，test/product 留空）
mallcoo.auth.bypass.operator-id=@dev.user.operator-id@
mallcoo.auth.bypass.operator-name=@dev.user.operator-name@
```

test.properties / product.properties 新增（必须写 `auth.bypass.enabled=false`，operator-id/name 留空——因 `@..@` 过滤要求 prop 文件能找到 key，否则占位符原样残留导致启动失败）：

```properties
# dev 认证旁路：非 dev 环境关闭，operator-id/name 留空（bypass.enabled=false 时这些值不被使用）
auth.bypass.enabled=false
dev.user.operator-id=
dev.user.operator-name=
```

dev.properties 新增：

```properties
auth.bypass.enabled=true
dev.user.operator-id=10086
dev.user.operator-name=本地调试
```

### 改造点

#### 1. `WebAppConfig`（条件注册拦截器）

开关 true 时不注册 jar 的 `LoginInterceptor`。用 `@ConditionalOnProperty` 控制整个 `WebAppConfig` 是否生效，或用 `@Value` 在 `addInterceptors` 内判断。

采用后者（更简单，类仍存在但跳过注册）：

```java
@Value("${mallcoo.auth.bypass.enabled:false}")
private boolean bypassAuth;

@Override
public void addInterceptors(InterceptorRegistry registry) {
    if (bypassAuth) {
        // dev 旁路：不注册 mpuser 鉴权拦截器
        return;
    }
    registry.addInterceptor(loginInterceptor)
            .addPathPatterns("/**")
            .excludePathPatterns(
                    "/doc.html", "/swagger-ui.html", "/swagger-resources/**",
                    "/webjars/**", "/favicon.ico", "/v3/api-docs/**"
            );
}
```

> `LoginInterceptor` bean 仍由 jar 的 `@Component` 自动装配存在，只是不被注册到拦截器链。开关 false 时行为完全不变。

#### 2. `CurrentUserResolver`（开关分支）

```java
@Component
public class CurrentUserResolver {

    @Value("${mallcoo.auth.bypass.enabled:false}")
    private boolean bypassAuth;

    @Value("${mallcoo.auth.bypass.operator-id:}")
    private String bypassOperatorId;

    @Value("${mallcoo.auth.bypass.operator-name:}")
    private String bypassOperatorName;

    public CurrentUser resolve(HttpServletRequest req) {
        if (bypassAuth) {
            // dev 旁路：跳过 AuthContextUtil，直接从配置读操作人
            Long mallId = resolveMallId(req, null);
            return new CurrentUser(bypassOperatorId, bypassOperatorName, mallId, null);
        }
        CMSUserDTO u = AuthContextUtil.getCurrentUser();
        if (u == null) {
            return null;
        }
        String operatorId = String.valueOf(u.getId());
        String operatorName = pickName(u);
        Long mallId = resolveMallId(req, u);
        return new CurrentUser(operatorId, operatorName, mallId, u);
    }

    // resolveMallId 需适配 u=null 分支（旁路时跳过 mallIdList 兜底，仅取 URL 参数）
    private static Long resolveMallId(HttpServletRequest req, CMSUserDTO u) {
        String p = req.getParameter("mallID");
        if (p != null && !p.isBlank()) {
            try { return Long.parseLong(p.trim()); } catch (NumberFormatException ignored) {}
        }
        if (u == null) {
            return null;  // 旁路模式无 CMSUserDTO，mallId 只能从 URL 参数取
        }
        AuthContext ctx = AuthContextUtil.getContext();
        if (ctx != null && ctx.MallID != 0L) {
            return ctx.MallID;
        }
        List<Long> list = u.getMallIdList();
        if (list != null && !list.isEmpty()) {
            Long first = list.get(0);
            if (first != null) return first;
        }
        return null;
    }
}
```

> **mallId 旁路取值**：开关旁路时无 `CMSUserDTO`，mallId 只能从 URL 参数 `?mallID=10008` 取。dev 调试时前端 `effectiveMallId`（手动设置或账号绑定）会作为请求参数传入，可正常工作。若 URL 无 mallID 则返回 null，与未登录场景一致。

> **dto 为 null 的影响**：`AuthController.me` 在旁路模式下 `c.dto()` 为 null，`c.dto().getName()` 会 NPE。需同步处理（见改造点 3）。

#### 3. `AuthController`（兼容 dto=null）

```java
@GetMapping("/api/auth/me")
public ResponseEntity<?> me(HttpServletRequest req) {
    CurrentUser c = resolver.resolve(req);
    if (c == null) {
        return ResponseEntity.status(401).body(Map.of("error", "未登录"));
    }
    Map<String, Object> body = new LinkedHashMap<>();
    body.put("id", c.operatorId());
    body.put("name", c.operatorName());        // 旁路时用 operatorName 兜底
    body.put("realName", c.operatorName());
    body.put("mallId", c.mallId());
    CMSUserDTO dto = c.dto();
    body.put("mallIdList", dto != null ? dto.getMallIdList() : null);
    body.put("avatar", dto != null ? dto.getAvatar() : null);
    return ResponseEntity.ok(body);
}
```

### 不改动的部分

- jar 的 `LoginInterceptor` / `LoginFilter` / `AuthApiClientProxy` / `AuthApi`：jar 内代码不动
- `GatewayApplication` 的 `@ServletComponentScan`：jar 的 `LoginFilter`（`@WebFilter`）仍会被扫描注册。从反编译看 `LoginFilter` 与 `LoginInterceptor` 是两个独立类（Filter vs HandlerInterceptor），需在实现阶段验证 `LoginFilter.doFilter` 是否也调 `mpuser.api.url`：
  - **若 LoginFilter 不调 mpuser**（仅做 BodyReader 包装）：无需处理，旁路时仅跳过 `LoginInterceptor` 即可
  - **若 LoginFilter 也调 mpuser**：需在旁路时排除 `LoginFilter` 的注册（`@ServletComponentScan` 无法条件化，需改用 `FilterRegistrationBean` 手动注册并按开关启用，或旁路时在 `LoginFilter` 之前插入一个放行 Filter 覆盖其逻辑）。具体方案在实现时据反编译结果确定
- 前端 `auth.ts` 的 `VITE_DEV_MP_SESSION` cookie 注入：不动，mpSession 仍走 cookie
- `TroubleshootingController.extractMpSession`：不动，仍从 cookie 取 mpSession
- mpSession 透传链路（SessionFactory → MasterAgent → 工具层）：不动
- test/product 的鉴权行为：`auth.bypass.enabled=false`，LoginInterceptor 正常注册，完全不变

## 影响面

| 组件 | 旁路 true 时 | 旁路 false 时（默认） |
|---|---|---|
| `LoginInterceptor` 注册 | 跳过 | 注册（原行为） |
| `mpuser.api.url` 调用 | 不调用 | 调用（原行为） |
| `AuthContextUtil` ThreadLocal | 空（未 set） | 由拦截器 set |
| `CurrentUserResolver` | 读配置 | 读 ThreadLocal（原行为） |
| `AuthController.me` | 返回配置值 | 返回 mpuser 数据（原行为） |
| mpSession | cookie 取（不变） | cookie 取（不变） |
| 工具层外部 API 调用 | mpSession 透传（不变） | mpSession 透传（不变） |

## 验证

1. **dev profile 构建检查**：`mvn clean package -Pdev -DskipTests` → 解压 jar 检查 `application.properties` 中 `mallcoo.auth.bypass.enabled=true`、`mallcoo.auth.bypass.operator-id=10086` 已替换
2. **test/product profile 构建检查**：`-Ptest` / `-Pproduct` 构建 → 检查 `mallcoo.auth.bypass.enabled=false`、operator-id/name 为空
3. **dev 启动验证**（开关 true）：
   - 不联网 mpuser，`GET /api/auth/me` 返回 200 + `{id:10086, name:本地调试, ...}`
   - `POST /api/troubleshoot/start` 正常启动排障，不报未登录
   - mpSession 从 cookie 透传到工具层，外部 API 调用正常
4. **test/product 行为不变**（开关 false）：LoginInterceptor 注册，未带有效 mp_session 时返回 1002，原鉴权链路完整

## 安全提示

- `mallcoo.auth.bypass.enabled` 三处 prop 显式写值，test/product 为 false，**生产不会裸奔**；dev 为 true 仅本地调试用
- dev.properties 的假操作人 ID/name 是调试用，不涉及凭据，明文进 git 无风险
- 真实凭据仍是 mp_session cookie（由前端 VITE_DEV_MP_SESSION 注入），不进配置文件
- 若误将 `auth.bypass.enabled=true` 配进 product.properties，构建产物检查可发现（生产 jar 中该值应为 false）
