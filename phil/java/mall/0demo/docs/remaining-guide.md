# Day15–Day30 运行与调试指南

仍使用原来的0demo工程，源码直接放在day15至day30包中。没有新增week3/week4工程。所有新增入口使用Maven加载依赖，原Day01/02/04–07与算法题的纯JDK运行方式保留。

## 本地运行

```bash
bash run.sh day15
bash run.sh day20
bash run.sh day25
bash run.sh day30
bash run.sh remaining
```

remaining顺序运行16天的有限本地示例。Day25/26/27/30临时监听loopback端口并自动关闭。默认不连接外部中间件；H2只用于SQL/事务结果，不冒充InnoDB，集合/执行器只用于缓存/MQ机制模型。

IDEA重新加载原pom.xml，SDK/Maven Runner用Java17。每个DayNNMain.main可直接Debug。依赖使用固定版本以便复现，并不表示使用了最新版本。

## 真实中间件

```bash
docker compose up -d mysql redis kafka nacos
docker compose --profile search up -d elasticsearch
docker compose ps
bash run.sh day15 live
bash run.sh day16 live
bash run.sh day17 live
bash run.sh day18 live
bash run.sh day19 live
bash run.sh day21 live
bash run.sh day22 live
bash run.sh day24 live
bash run.sh day27 live
bash run.sh day30 live
```

服务健康后再运行；Nacos首次启动时在18848控制台初始化管理员密码，默认客户端nacos/nacos，按实际修改环境变量。MySQL数据只在首次seed时填充；示例修改独立lab/mini表，不清空其他业务表。

| 环境变量 | 主机默认值 | 用途 |
| --- | --- | --- |
| MYSQL_URL | jdbc:mysql://127.0.0.1:13306/learning?useSSL=false&allowPublicKeyRetrieval=true&serverTimezone=UTC | SQL/订单 |
| MYSQL_USER / MYSQL_PASSWORD | learning / learning | 学习库账号 |
| REDIS_URL | redis://127.0.0.1:16379 | 缓存/锁 |
| KAFKA_BOOTSTRAP | 127.0.0.1:19092 | 消息 |
| KAFKA_TOPIC | learning-mini-orders | 综合项目事件 |
| NACOS_ADDR | 127.0.0.1:18848 | 注册/配置 |
| NACOS_NAMESPACE | 空（public） | Day24命名空间ID |
| NACOS_USERNAME / NACOS_PASSWORD | nacos / nacos | 按初始化结果设置 |
| ES_URL | http://127.0.0.1:19200 | 搜索 |

Compose固定镜像版本、单节点、小内存配置，只面向本机学习。volume保留数据。停止用docker compose down；不要为了重跑示例随意删卷。MySQL手动锁实验要用两个终端，详见labs/mysql/day18.sql。

## 三个独立进程

分别在三个终端运行，不加live使用H2与本地通知；订单进程重启后H2数据丢失。

```bash
PORT=18082 bash run.sh mini user
PORT=18083 USER_URL=http://127.0.0.1:18082 bash run.sh mini order
PORT=18080 ORDER_URL=http://127.0.0.1:18083 bash run.sh mini gateway
```

容器模式：先mvn -DskipTests package，再docker compose --profile mini up -d --build。user使用8080，order通过Compose DNS访问user、MySQL、Redis、Kafka，gateway对主机暴露18080。Compose模式使用DNS服务发现；Java day30 live使用Nacos，两者不要混为一谈。

## 覆盖状态

Day15–18可本地验证SQL/事务，InnoDB索引与锁需live。Day19/21默认是结构/租约模型，live访问Redis。Day20单JVM缓存，Day30 live实际Redis。Day22默认outbox/去重/模拟死信，live实际Kafka确认和消费。Day24默认真实RefreshScope，live真实Nacos。Day25/26/27默认已经使用真实HTTP、Feign、Gateway、Sentinel，ES需Day27 live。Day28生成可读部署文件，构建和部署显式执行。Day29有限故障实验。Day30在默认与live模式分别验证两种边界。

没有自动部署容器、集群，也没有把未运行的外部实验标成已实测。生产化还需配置管理/凭据、权限、观测、发布回滚、消息重试和资源隔离。
