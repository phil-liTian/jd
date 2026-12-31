# Day28：Docker 与 K8s

对应30天学习计划第28天。源码位于 `com.phil.learning.day28`，可在 IDEA 直接运行 `Day28Main.main`；重点类为 `Day28Main`。

```bash
bash run.sh day28
```

## 理解代码

Dockerfile将已构建的带依赖JAR放进JRE17镜像，以非root UID运行MiniServiceMain。compose mini profile运行user/order/gateway三个容器。K8s文件包含三种服务的Deployment/Service与资源/readiness设置。

## 调试与验收

mvn -DskipTests package后docker build；docker compose --profile mini up -d --build，再通过18080调用。K8s先把镜像载入本地集群，再apply，port-forward网关8080。Day28默认只读取文件，不启动部署。

## 容易混淆的地方

Deployment声明副本，Pod是调度单位，Service提供稳定入口。K8s示例order用本地H2，replicas=1且重启丢数据；换生产存储需配置真实数据库/凭据与共享消息系统。镜像标签不是源代码更新自动生效。

## 运行边界

Docker/K8s操作由学习者显式执行。Docker服务不运行时只做文件结构校验，不声称镜像已构建。

公共环境变量、服务启动步骤见 [后半程运行指南](remaining-guide.md)。完成后用自己的话复述流程，并记录一个错误假设和修改后的结论。
