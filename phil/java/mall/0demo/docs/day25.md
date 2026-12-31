# Day25：OpenFeign 与负载均衡

对应30天学习计划第25天。源码位于 `com.phil.learning.day25`，可在 IDEA 直接运行 `Day25Main.main`；重点类为 `Day25Main`。

```bash
bash run.sh day25
```

## 理解代码

UserClient 用 @RequestLine/@Param/@Headers 描述 HTTP 请求。真实 OpenFeign Client 通过 Spring Cloud RoundRobinLoadBalancer 选取本地两个用户HTTP实例，转发请求。

## 调试与验收

调用4次命中两个实例，实例503触发 FeignException；配置连接/读取超时1秒，Retryer.NEVER_RETRY。不在默认例子自动重试创建订单。可在 balanced Client 的 execute 设置断点。

## 容易混淆的地方

此处用 OpenFeign 核心 API；Spring Cloud @FeignClient 是进一步自动注册/装配封装。Feign走HTTP，不等于Dubbo协议。客户端负载均衡是在调用方选择实例；选实例和真正连接成功是不同阶段。

## 运行边界

不需要Nacos，本地临时HTTP服务结束即关闭；Day30 live 实例列表来自真实Nacos。

公共环境变量、服务启动步骤见 [后半程运行指南](remaining-guide.md)。完成后用自己的话复述流程，并记录一个错误假设和修改后的结论。
