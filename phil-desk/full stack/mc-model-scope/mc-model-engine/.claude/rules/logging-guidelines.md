# Logging Guidelines

## 声明方式

**禁止 `@Slf4j` 注解**，必须手动声明 Logger：
```java
@Service
public class PlanService {
    private static final Logger logger = LoggerFactory.getLogger(PlanService.class);
}
// logger.info / logger.error / logger.debug / logger.warn
```

## 级别选择

| 级别 | 场景 |
|------|------|
| ERROR | 外部服务失败、未预期异常 |
| WARN | 重试、降级、潜在问题 |
| INFO | 关键业务节点（方案上线、订阅生效、模型调用） |
| DEBUG | 请求/响应数据、中间状态 |

## 必须打印的场景

- 外部服务调用前后（info 入参，debug 响应，error 失败）
- 关键状态变更（plan status、subscription status）
- 异常捕获（必须带上下文，不能只打 "Error"）

```java
// 外部调用
logger.info("调用模型 inference, planId={}, mallId={}", planId, mallId);
logger.debug("模型响应 code={}, msg={}", res.code, res.msg);
logger.error("模型调用失败 planId={}", planId, e);

// 异常上下文
logger.error("处理失败 planId={}, mallId={}", planId, mallId, e);
```

## 参数格式

**必须用 `{}` 占位符，禁止字符串拼接：**
```java
logger.info("planId={} mallId={}", planId, mallId);  // ✅
logger.info("planId=" + planId);                      // ❌ 性能差
```

## ❌ 禁止

- `System.out.println()` / `e.printStackTrace()`
- 循环内打 INFO
- 打印密码、手机号、token 等敏感信息（手机号需掩码：`138****8888`）
- 捕获异常后不打日志
