# dev 环境认证旁路 实现计划

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** dev 环境加开关 `mallcoo.auth.bypass.enabled`，开启时跳过 jar 的 `LoginInterceptor`（不调 `mpuser.api.url`），`CurrentUserResolver` 直接从 dev 配置读 operatorId/operatorName；mpSession 仍从 cookie 取。test/product 显式配 false，鉴权链路不变。

**Architecture:** Maven `@..@` 资源过滤注入三处 prop 文件的开关值。`WebAppConfig` 用 `@Value` 注入开关，true 时 `addInterceptors` 直接 return 跳过注册 `LoginInterceptor`。`CurrentUserResolver` 加旁路分支读配置、dto 传 null，`resolveMallId` 适配 u=null（仅取 URL 参数）。`AuthController.me` 兼容 dto=null。jar 内 `LoginFilter`（`@WebFilter`）经反编译确认**不调 mpuser**（仅做 POST body 包装），旁路时无需处理。

**Tech Stack:** Spring Boot 3.3.5、`@Value` 注入、Maven resources filtering、mpuser auth-filter 3.0.1。

**关于测试:** 本任务为 Spring 容器配置 + 认证旁路逻辑，无可单测的纯函数（行为依赖容器装配 + HTTP 请求）。验证方式为：构建后解压 jar 检查 `application.properties` 占位符替换正确（dev=true/非dev=false），dev 启动后不联网 mpuser 调 `/api/auth/me` 返回配置值。这是对配置正确性的端到端验证，等价于"运行测试"。

**关键前置结论（已验证）：** 反编译 `mc-mpuser-auth-filter:3.0.1` 的 `LoginFilter.class`，`doFilter` 字节码仅对 POST 请求包一层 `BodyReaderHttpServletRequestWrapper` 后 `chain.doFilter`，**无任何 mpuser/AuthApi 调用**。故旁路只需跳过 `LoginInterceptor`，`LoginFilter` 由 `@ServletComponentScan` 照常注册不影响。

---

## 文件结构

| 文件 | 责任 | 操作 |
|---|---|---|
| `mc-gateway/src/main/prop/dev.properties` | dev 环境配置值 | 追加 3 个 key（enabled=true + 假操作人） |
| `mc-gateway/src/main/prop/test.properties` | test 环境配置值 | 追加 3 个 key（enabled=false + 空） |
| `mc-gateway/src/main/prop/product.properties` | product 环境配置值 | 追加 3 个 key（enabled=false + 空） |
| `mc-gateway/src/main/resources/application.properties` | 主配置 | 追加 3 个 `@..@` 占位 |
| `mc-gateway/src/main/java/cn/mallcoo/ai/gateway/config/WebAppConfig.java` | 拦截器注册 | 加 `@Value` 开关 + 条件注册 |
| `mc-gateway/src/main/java/cn/mallcoo/ai/gateway/security/CurrentUserResolver.java` | 当前用户解析 | 加旁路分支 + resolveMallId 适配 u=null |
| `mc-gateway/src/main/java/cn/mallcoo/ai/gateway/controller/AuthController.java` | `/api/auth/me` | 兼容 dto=null |

---

### Task 1: dev.properties 追加旁路配置

**Files:**
- Modify: `mc-gateway/src/main/prop/dev.properties`

- [ ] **Step 1: 追加 3 个 key**

在 `mc-gateway/src/main/prop/dev.properties` 末尾追加（保留原有内容不动）。追加内容：

```properties

# ==================== dev 认证旁路 ====================
# 开关：true 时跳过 mpuser 鉴权拦截器，从下方配置读操作人（仅 dev 用）
auth.bypass.enabled=true
# 旁路时的假操作人（仅 dev 调试用，不涉及凭据）
dev.user.operator-id=10086
dev.user.operator-name=本地调试
```

- [ ] **Step 2: Commit**

```bash
git add mc-gateway/src/main/prop/dev.properties
git commit -m "feat(config): dev.properties 加认证旁路开关与假操作人"
```

---

### Task 2: test.properties 追加旁路配置（关闭）

**Files:**
- Modify: `mc-gateway/src/main/prop/test.properties`

- [ ] **Step 1: 追加 3 个 key（enabled=false，操作人留空）**

在 `mc-gateway/src/main/prop/test.properties` 末尾追加。追加内容：

```properties

# ==================== dev 认证旁路 ====================
# 非开发环境关闭旁路，LoginInterceptor 正常注册走 mpuser 鉴权
auth.bypass.enabled=false
dev.user.operator-id=
dev.user.operator-name=
```

> `auth.bypass.enabled` 必须显式写 false：`@..@` 过滤要求 prop 文件有此 key，否则 `application.properties` 的 `@auth.bypass.enabled@` 占位符原样残留，`@Value` 解析 boolean 失败导致启动报错。operator-id/name 留空（bypass=false 时这些值不被使用）。

- [ ] **Step 2: Commit**

```bash
git add mc-gateway/src/main/prop/test.properties
git commit -m "feat(config): test.properties 加认证旁路开关（关闭）"
```

---

### Task 3: product.properties 追加旁路配置（关闭）

**Files:**
- Modify: `mc-gateway/src/main/prop/product.properties`

- [ ] **Step 1: 追加 3 个 key（enabled=false，操作人留空）**

在 `mc-gateway/src/main/prop/product.properties` 末尾追加。追加内容：

```properties

# ==================== dev 认证旁路 ====================
# 生产环境关闭旁路，LoginInterceptor 正常注册走 mpuser 鉴权
auth.bypass.enabled=false
dev.user.operator-id=
dev.user.operator-name=
```

- [ ] **Step 2: Commit**

```bash
git add mc-gateway/src/main/prop/product.properties
git commit -m "feat(config): product.properties 加认证旁路开关（关闭）"
```

---

### Task 4: application.properties 加 `@..@` 占位

**Files:**
- Modify: `mc-gateway/src/main/resources/application.properties`

- [ ] **Step 1: 在文件末尾追加旁路配置段**

在 `mc-gateway/src/main/resources/application.properties` 末尾（`logging.level.io.agentscope=DEBUG` 之后）追加：

```properties

# ===================== dev 认证旁路 =====================
# 开关：true 时跳过 mpuser 鉴权拦截器，从下方配置读操作人（仅 dev 用）
# 由 Maven profile 的 prop 文件替换（@..@ 过滤），见 mc-gateway/src/main/prop/*.properties
mallcoo.auth.bypass.enabled=@auth.bypass.enabled@
# 旁路时的假操作人（仅 dev.properties 填值，test/product 留空）
mallcoo.auth.bypass.operator-id=@dev.user.operator-id@
mallcoo.auth.bypass.operator-name=@dev.user.operator-name@
```

- [ ] **Step 2: 确认未误改其他项**

检查 `application.properties` 中以下项**未被改动**：
- `user.api.url=@mpuser.api.url@`（原有 `@..@`，不动）
- `mallcoo.agent.model-name=${AGENT_MODEL:...}` 等 `${ENV}` 占位（不动）
- 12 项已提取的 `@..@`（mongo/redis/dify/upload/tools，不动）

- [ ] **Step 3: Commit**

```bash
git add mc-gateway/src/main/resources/application.properties
git commit -m "feat(config): application.properties 加认证旁路 @..@ 占位"
```

---

### Task 5: WebAppConfig 条件注册拦截器

**Files:**
- Modify: `mc-gateway/src/main/java/cn/mallcoo/ai/gateway/config/WebAppConfig.java`

- [ ] **Step 1: 读取当前文件确认结构**

Run: `cat mc-gateway/src/main/java/cn/mallcoo/ai/gateway/config/WebAppConfig.java`
Expected: `WebAppConfig implements WebMvcConfigurer`，`addInterceptors` 注册 `LoginInterceptor` 拦截 `/**`。

- [ ] **Step 2: 加 `@Value` 开关字段**

将 `mc-gateway/src/main/java/cn/mallcoo/ai/gateway/config/WebAppConfig.java` 中：

```java
@Configuration
@RequiredArgsConstructor
public class WebAppConfig implements WebMvcConfigurer {

    private final LoginInterceptor loginInterceptor;

    @Override
    public void addInterceptors(InterceptorRegistry registry) {
        registry.addInterceptor(loginInterceptor)
                .addPathPatterns("/**")
                .excludePathPatterns(
                        "/doc.html",
                        "/swagger-ui.html",
                        "/swagger-resources/**",
                        "/webjars/**",
                        "/favicon.ico",
                        "/v3/api-docs/**"
                );
    }
}
```

替换为：

```java
@Configuration
@RequiredArgsConstructor
public class WebAppConfig implements WebMvcConfigurer {

    private final LoginInterceptor loginInterceptor;

    /** dev 认证旁路开关：true 时跳过 mpuser 鉴权拦截器（仅 dev 置 true） */
    @Value("${mallcoo.auth.bypass.enabled:false}")
    private boolean bypassAuth;

    @Override
    public void addInterceptors(InterceptorRegistry registry) {
        // dev 旁路：不注册 mpuser 鉴权拦截器，跳过 mpuser.api.url 调用
        if (bypassAuth) {
            return;
        }
        registry.addInterceptor(loginInterceptor)
                .addPathPatterns("/**")
                .excludePathPatterns(
                        "/doc.html",
                        "/swagger-ui.html",
                        "/swagger-resources/**",
                        "/webjars/**",
                        "/favicon.ico",
                        "/v3/api-docs/**"
                );
    }
}
```

- [ ] **Step 3: 补 import**

确认文件顶部 import 区有（`@Value` 需显式 import）：

```java
import org.springframework.beans.factory.annotation.Value;
```

若无则补在 `import org.springframework.context.annotation.Configuration;` 之前。

- [ ] **Step 4: Commit**

```bash
git add mc-gateway/src/main/java/cn/mallcoo/ai/gateway/config/WebAppConfig.java
git commit -m "feat(auth): WebAppConfig 支持 dev 认证旁路开关"
```

---

### Task 6: CurrentUserResolver 加旁路分支

**Files:**
- Modify: `mc-gateway/src/main/java/cn/mallcoo/ai/gateway/security/CurrentUserResolver.java`

- [ ] **Step 1: 读取当前文件确认结构**

Run: `cat mc-gateway/src/main/java/cn/mallcoo/ai/gateway/security/CurrentUserResolver.java`
Expected: `resolve(req)` 调 `AuthContextUtil.getCurrentUser()`，null 返回 null；`resolveMallId(req, u)` 静态方法优先级 URL mallID → AuthContext.MallID → mallIdList 首项。

- [ ] **Step 2: 加 `@Value` 字段 + 旁路分支 + resolveMallId 适配 u=null**

将整个 `mc-gateway/src/main/java/cn/mallcoo/ai/gateway/security/CurrentUserResolver.java` 替换为：

```java
package cn.mallcoo.ai.gateway.security;

import com.jd.mallcoo.mp.user.auth.AuthContext;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import jakarta.servlet.http.HttpServletRequest;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.stereotype.Component;

import java.util.List;

/**
 * 从 mpuser 鉴权 ThreadLocal（LoginInterceptor 设置）+ 请求参数解析当前运营人员。
 *
 * <p>用法：Controller 注入后调用 {@link #resolve(HttpServletRequest)}，未登录返回 null。
 *
 * <p>dev 旁路模式（{@code mallcoo.auth.bypass.enabled=true}）下跳过 ThreadLocal，
 * 直接从配置读 operatorId/operatorName，dto 传 null（{@link AuthController} 需兼容）。
 */
@Component
public class CurrentUserResolver {

    /** dev 认证旁路开关：true 时跳过 mpuser 鉴权，从配置读操作人 */
    @Value("${mallcoo.auth.bypass.enabled:false}")
    private boolean bypassAuth;

    /** 旁路时的假操作人 ID（仅 dev.properties 填值） */
    @Value("${mallcoo.auth.bypass.operator-id:}")
    private String bypassOperatorId;

    /** 旁路时的假操作人姓名（仅 dev.properties 填值） */
    @Value("${mallcoo.auth.bypass.operator-name:}")
    private String bypassOperatorName;

    public CurrentUser resolve(HttpServletRequest req) {
        // dev 旁路：跳过 AuthContextUtil，直接从配置读操作人
        if (bypassAuth) {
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

    private static String pickName(CMSUserDTO u) {
        String rn = u.getRealName();
        if (rn != null && !rn.isBlank()) {
            return rn;
        }
        String nm = u.getName();
        return nm == null ? "" : nm;
    }

    private static Long resolveMallId(HttpServletRequest req, CMSUserDTO u) {
        // 优先 URL 查询参数 mallID（Mallcoo SaaS 约定，路径常带 ?mallID=10008）
        String p = req.getParameter("mallID");
        if (p != null && !p.isBlank()) {
            try {
                return Long.parseLong(p.trim());
            } catch (NumberFormatException ignored) {
                // 非数字，降级走下一级
            }
        }
        // 旁路模式无 CMSUserDTO，mallId 只能从 URL 参数取
        if (u == null) {
            return null;
        }
        // 其次 LoginInterceptor 解析出的当前商场（请求参数/请求头）
        AuthContext ctx = AuthContextUtil.getContext();
        if (ctx != null && ctx.MallID != 0L) {
            return ctx.MallID;
        }
        // 最后用户关联商场列表首项（List<Long>，元素可能为 null）
        List<Long> list = u.getMallIdList();
        if (list != null && !list.isEmpty()) {
            Long first = list.get(0);
            if (first != null) {
                return first;
            }
        }
        return null;
    }
}
```

- [ ] **Step 3: Commit**

```bash
git add mc-gateway/src/main/java/cn/mallcoo/ai/gateway/security/CurrentUserResolver.java
git commit -m "feat(auth): CurrentUserResolver 加 dev 旁路分支，dto 可为 null"
```

---

### Task 7: AuthController.me 兼容 dto=null

**Files:**
- Modify: `mc-gateway/src/main/java/cn/mallcoo/ai/gateway/controller/AuthController.java`

- [ ] **Step 1: 读取当前文件确认结构**

Run: `cat mc-gateway/src/main/java/cn/mallcoo/ai/gateway/controller/AuthController.java`
Expected: `me(req)` 调 `resolver.resolve(req)`，用 `c.dto().getName()` 等（dto 为 null 会 NPE）。

- [ ] **Step 2: 改 me 方法兼容 dto=null**

将 `mc-gateway/src/main/java/cn/mallcoo/ai/gateway/controller/AuthController.java` 中 `me` 方法：

```java
    @GetMapping("/api/auth/me")
    public ResponseEntity<?> me(HttpServletRequest req) {
        CurrentUser c = resolver.resolve(req);
        if (c == null) {
            return ResponseEntity.status(401).body(Map.of("error", "未登录"));
        }
        Map<String, Object> body = new LinkedHashMap<>();
        body.put("id", c.operatorId());
        body.put("name", c.dto().getName());
        body.put("realName", c.dto().getRealName());
        body.put("mallId", c.mallId());
        body.put("mallIdList", c.dto().getMallIdList());
        body.put("avatar", c.dto().getAvatar());
        return ResponseEntity.ok(body);
    }
```

替换为：

```java
    @GetMapping("/api/auth/me")
    public ResponseEntity<?> me(HttpServletRequest req) {
        CurrentUser c = resolver.resolve(req);
        if (c == null) {
            return ResponseEntity.status(401).body(Map.of("error", "未登录"));
        }
        // dev 旁路模式 dto 为 null，用 operatorName 兜底 name/realName
        CMSUserDTO dto = c.dto();
        Map<String, Object> body = new LinkedHashMap<>();
        body.put("id", c.operatorId());
        body.put("name", dto != null ? dto.getName() : c.operatorName());
        body.put("realName", dto != null ? dto.getRealName() : c.operatorName());
        body.put("mallId", c.mallId());
        body.put("mallIdList", dto != null ? dto.getMallIdList() : null);
        body.put("avatar", dto != null ? dto.getAvatar() : null);
        return ResponseEntity.ok(body);
    }
```

- [ ] **Step 3: 补 import**

确认文件顶部 import 区有：

```java
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
```

若无则补在 `import cn.mallcoo.ai.gateway.security.CurrentUser;` 之后。

- [ ] **Step 4: Commit**

```bash
git add mc-gateway/src/main/java/cn/mallcoo/ai/gateway/controller/AuthController.java
git commit -m "feat(auth): AuthController.me 兼容 dev 旁路 dto=null"
```

---

### Task 8: 构建验证（dev profile）

**Files:** 无（仅构建 + 检查产物）

- [ ] **Step 1: 用 dev profile 构建**

Run: `mvn clean package -pl mc-gateway -am -Pdev -DskipTests`
Expected: BUILD SUCCESS

- [ ] **Step 2: 解压 jar 检查旁路配置已替换**

Run: `unzip -p mc-gateway/target/mc-gateway-1.0.0-SNAPSHOT.jar BOOT-INF/classes/application.properties | grep -E "auth.bypass"`
Expected:
```
mallcoo.auth.bypass.enabled=true
mallcoo.auth.bypass.operator-id=10086
mallcoo.auth.bypass.operator-name=本地调试
```
**不应**出现 `@auth.bypass.enabled@` 等占位符。

- [ ] **Step 3: 确认无残留 @..@ 占位符**

Run: `unzip -p mc-gateway/target/mc-gateway-1.0.0-SNAPSHOT.jar BOOT-INF/classes/application.properties | grep "@.*@"`
Expected: 仅 `user.api.url=@mpuser.api.url@` 这一行（若它也被过滤则无输出）。**不应**出现 `@auth.bypass.enabled@`、`@dev.user.operator-id@` 等未替换占位符。

> 若 `@auth.bypass.enabled@` 残留：检查 `dev.properties` 是否漏配 `auth.bypass.enabled` key。

- [ ] **Step 4: 启动验证（开关 true，不联网 mpuser）**

Run: `java -jar mc-gateway/target/mc-gateway-1.0.0-SNAPSHOT.jar`（启动后另开终端测）
Expected:
- 启动日志无 `mpuser.api.url` 调用（LoginInterceptor 未注册）
- `curl -b "mp_session=任意值" http://localhost:8080/api/auth/me` 返回 200 + `{"id":"10086","name":"本地调试","realName":"本地调试",...}`（不报未登录）
- `curl -b "mp_session=任意值" -X POST http://localhost:8080/api/troubleshoot/start -H "Content-Type: application/json" -d '{"question":"测试"}'` 返回 200 + `{taskId,sessionId,sseUrl}`（不报 401）

> mallId 需 URL 参数传入（旁路无 mallIdList 兜底）：`curl -b "mp_session=任意值" "http://localhost:8080/api/auth/me?mallID=10008"` 返回的 mallId 应为 10008。

---

### Task 9: 构建验证（product profile）

**Files:** 无

- [ ] **Step 1: 用 product profile 构建**

Run: `mvn clean package -pl mc-gateway -am -Pproduct -DskipTests`
Expected: BUILD SUCCESS

- [ ] **Step 2: 解压 jar 确认 product 旁路关闭**

Run: `unzip -p mc-gateway/target/mc-gateway-1.0.0-SNAPSHOT.jar BOOT-INF/classes/application.properties | grep -E "auth.bypass"`
Expected:
```
mallcoo.auth.bypass.enabled=false
mallcoo.auth.bypass.operator-id=
mallcoo.auth.bypass.operator-name=
```
证明生产 jar 旁路关闭，LoginInterceptor 正常注册，鉴权链路完整。

- [ ] **Step 3: test profile 同样验证**

Run: `mvn clean package -pl mc-gateway -am -Ptest -DskipTests && unzip -p mc-gateway/target/mc-gateway-1.0.0-SNAPSHOT.jar BOOT-INF/classes/application.properties | grep -E "auth.bypass"`
Expected: 同 Step 2（`enabled=false` + 空 operator）。

- [ ] **Step 4: 无需额外 Commit**

构建验证不产生新文件改动。若构建过程清理了 `target/`，无需提交（`target/` 在 `.gitignore` 中）。

---

## 完成标志

- 三个 prop 文件均含 `auth.bypass.enabled` + `dev.user.operator-id/name`（dev=true/10086/本地调试，test=product=false/空/空）
- `application.properties` 含 3 个 `@..@` 占位，保留项未动
- `WebAppConfig` 开关 true 时跳过注册 `LoginInterceptor`
- `CurrentUserResolver` 旁路分支读配置，dto 传 null，`resolveMallId` 适配 u=null
- `AuthController.me` 兼容 dto=null
- dev 构建产物：`bypass.enabled=true` + `operator-id=10086` 已替换，启动后 `/api/auth/me` 返回配置值
- product/test 构建产物：`bypass.enabled=false`，鉴权链路不变

## 后续（不在本计划范围）

- 若 dev 调试时 `operator-id=10086` 与真实运营 ID 冲突（如查到别人的会话），改为更明显的占位 ID（如 `999999`）
- 若后续要把开关也接入 MongoDB（K8s 运行时可变），需另建 `@ConfigurationProperties` 类 + SystemSetting 扩展，本计划不涉及
