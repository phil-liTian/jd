# Day24：Nacos 注册、配置与 RefreshScope

对应30天学习计划第24天。源码位于 `com.phil.learning.day24`，可在 IDEA 直接运行 `Day24Main.main`；重点类为 `Day24Main`。

```bash
bash run.sh day24
bash run.sh day24 live  # 先启动所需中间件
```

## 理解代码

本地 Spring 容器用 @RefreshScope 注册 Greeting；更新属性源并 refreshAll 后，同一个代理读取新版值。live 使用Nacos SDK配置监听器刷新，并注册用户/订单两个服务名。

## 调试与验收

观察同一greeting代理从版本A变版本B；live 注册两实例、发布随机DataId的配置、等待监听触发并检查值，结束后清理自己的配置与实例。可在 receiveConfigInfo 设断点。

## 容易混淆的地方

Namespace隔离环境/租户，Group分组，DataId标识具体配置；namespace应使用ID。配置刷新需属性源更新和作用域重建，不是字段任意自动变更。两个服务注册练习不启动业务端口；真实HTTP服务发现由Day30 live完成。

## 运行边界

默认无Nacos；live 用 NACOS_ADDR，默认18848，gRPC端口19848也必须可达。启用鉴权时先在控制台初始化管理员，NACOS_USERNAME/PASSWORD按实际设置。

公共环境变量、服务启动步骤见 [后半程运行指南](remaining-guide.md)。完成后用自己的话复述流程，并记录一个错误假设和修改后的结论。
