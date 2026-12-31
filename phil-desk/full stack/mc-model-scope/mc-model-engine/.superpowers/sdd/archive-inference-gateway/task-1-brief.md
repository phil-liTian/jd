## Task 1: 依赖引入 + 公共常量（spring-ai + RedisKeyConstant + CodeEnum）

**Files:**
- Modify: `pom.xml`（根，dependencyManagement 引 spring-ai-bom）
- Modify: `mc-model-engine-service/pom.xml`（新增 spring-ai-openai 依赖）
- Modify: `mc-model-engine-common/src/main/java/com/jd/mallcoo/common/constant/RedisKeyConstant.java`
- Modify: `mc-model-engine-common/src/main/java/com/jd/mallcoo/common/enums/CodeEnum.java`

**Interfaces:**
- Produces: `RedisKeyConstant.buildCapabilityKey(String) -> String`（`model:capability:{code}`）；`CodeEnum.MODEL_CAPABILITY_NOT_FOUND(2116)`、`MODEL_PLAN_ROUTING_EMPTY(2117)`、`MODEL_RESPONSE_ERROR(2118)`、`MODEL_RESPONSE_PARSE_ERROR(2119)`；service pom 可解析 `org.springframework.ai.openai.api.OpenAiApi` 等类。
- Consumes: 现有 `MODEL_VERSION_NOT_ONLINE(2105)`、`MODEL_ENTITY_NOT_EXIST(2114)`（复用，不改）。

- [ ] **Step 1: 根 pom dependencyManagement 引入 spring-ai-bom**

在 `pom.xml` 的 `<dependencyManagement><dependencies>` 内、`spring-boot-starter-log4j2`（约 121 行）之后新增：

```xml
            <!-- Spring AI 模型调用 -->
            <dependency>
                <groupId>org.springframework.ai</groupId>
                <artifactId>spring-ai-bom</artifactId>
                <version>1.1.8</version>
                <type>pom</type>
                <scope>import</scope>
            </dependency>
```

> 版本 1.1.8 与设计基线一致；若 1.1.8 无法从仓库解析，Task 1.2 实测时选 1.1.x 最新 patch 并同步更新本行与 Step 2。

- [ ] **Step 2: service pom 新增 spring-ai-openai 依赖**

在 `mc-model-engine-service/pom.xml` 的 `spring-boot-starter-web` 依赖块（约 62 行）后新增：

```xml
        <!-- Spring AI OpenAI 模型调用 -->
        <dependency>
            <groupId>org.springframework.ai</groupId>
            <artifactId>spring-ai-openai</artifactId>
        </dependency>
```

> 版本号由根 pom spring-ai-bom 管理，service pom 不写 version。

- [ ] **Step 3: RedisKeyConstant 新增 capability 缓存 key**

在 `mc-model-engine-common/src/main/java/com/jd/mallcoo/common/constant/RedisKeyConstant.java` 的 `MODEL_PLAN_ROUTING_PREFIX` 常量后新增：

```java
    /** 能力域code-能力域ID缓存前缀 */
    public static final String MODEL_CAPABILITY_PREFIX = "model:capability:";
```

并在 `buildPlanRoutingKey` 方法后新增：

```java
    /**
     * 构建能力域code缓存 key
     */
    public static String buildCapabilityKey(String code) {
        return MODEL_CAPABILITY_PREFIX + Convert.toStr(code);
    }
```

- [ ] **Step 4: CodeEnum 追加识别域错误码（2116-2119）**

在 `mc-model-engine-common/src/main/java/com/jd/mallcoo/common/enums/CodeEnum.java` 的 `MODEL_STATUS_TRANSITION_INVALID(2115, ...)` 之后、分号之前新增：

```java
    /** 能力域不存在或已停用 */
    MODEL_CAPABILITY_NOT_FOUND(2116, "能力域不存在或已停用"),
    /** 该能力域在方案中无路由模板 */
    MODEL_PLAN_ROUTING_EMPTY(2117, "该能力域在方案中无路由模板"),
    /** 模型调用失败（HTTP非200/异常/超时） */
    MODEL_RESPONSE_ERROR(2118, "模型调用失败"),
    /** 模型响应非合法JSON */
    MODEL_RESPONSE_PARSE_ERROR(2119, "模型响应解析失败"),
```

- [ ] **Step 5: 首次依赖解析 + 全量编译验证**

Run:
```bash
mvn -T 1C -DskipTests compile
```
Expected: BUILD SUCCESS（spring-ai-bom 与 spring-ai-openai 1.1.8 解析成功，service 可 import `org.springframework.ai.openai.*`）。

若 spring-ai 无法从默认仓库解析，先确认本机已配置 mallcoo 内部镜像仓库（`~/.m2/settings.xml`），再重跑；仍失败则暂停并向开发者确认内部仓库的 spring-ai 代理地址。

- [ ] **Step 6: 触碰公共源文件重编防 IDE 缓存假 SUCCESS**

Run:
```bash
touch mc-model-engine-common/src/main/java/com/jd/mallcoo/common/constant/RedisKeyConstant.java mc-model-engine-common/src/main/java/com/jd/mallcoo/common/enums/CodeEnum.java && mvn -T 1C -DskipTests compile
```
Expected: BUILD SUCCESS，耗时非秒回（秒回说明命中 IDE 已编好的 target/classes 旧缓存）。

---

