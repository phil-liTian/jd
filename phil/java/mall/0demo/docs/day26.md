# Day26：Sentinel 熔断限流与 Gateway

对应30天学习计划第26天。源码位于 `com.phil.learning.day26`，可在 IDEA 直接运行 `Day26Main.main`；重点类为 `Day26Main`。

```bash
bash run.sh day26
```

## 理解代码

Sentinel并发阈值1：持有一个Entry时第二次进入被拒绝。异常计数阈值1，在本例版本中两次异常超过阈值后打开熔断器。GatewayDemo 使用真正的 Spring Cloud Gateway Server MVC 路由 /api/**，校验Bearer token并经过Sentinel资源。

## 调试与验收

运行时检查限流/熔断打印，401未登录、200成功转发。可在网关filter和后端HttpLab处理器同时打断点。Gateway与原Day11 Web不互相扫描，独立启动和关闭。

## 容易混淆的地方

限流是控制进入量；熔断是下游失败达到阈值后快速拒绝，恢复阶段通常半开探测。QPS资源维度目前按路由资源，若按用户/IP需另外规则。示例是MVC Gateway，未混用WebFlux启动器。

## 运行边界

本地真实HTTP与Sentinel库，不需要控制台。CorsFilter仅允许http://localhost:3000、指定方法与请求头；预检先由过滤器处理，真实业务调用仍需鉴权。代码验证预检200与允许来源头。默认网关路由资源QPS阈值20。

公共环境变量、服务启动步骤见 [后半程运行指南](remaining-guide.md)。完成后用自己的话复述流程，并记录一个错误假设和修改后的结论。
