# Spring 学习调试说明

Day08–Day14 与第一周共用 `0demo/pom.xml`。使用 Java 17、Spring Boot 3.4.5、MyBatis 3.0.4、PageHelper 6.1.1、H2 和 springdoc 2.8.8。

```text
0demo/
├── pom.xml
├── src/main/java/com/phil/learning/
│   ├── day01/ … day07/          第一周
│   ├── day08/                   生命周期、作用域、AOP、循环依赖
│   ├── day09/                   转账与事务实验
│   ├── day10/greeting/          自动配置示例
│   ├── day11/                   用户 CRUD、校验、统一异常
│   ├── day12/                   MyBatis、分页、角色映射
│   ├── day13/                   通知与 traceId 日志
│   └── Week02Application.java   Day10–Day14 共用的 Web 入口
├── src/main/resources/          application.yml、SQL、Mapper、自动配置注册
├── src/test/java/               单元测试与集成测试
└── requests.http
```

## 运行与调试

在 `0demo` 目录执行：

```bash
bash run.sh day8       # Spring 核心示例，执行后关闭容器
bash run.sh day9       # 九种事务实验，执行后关闭容器
bash run.sh web        # 启动综合 Web 服务
bash run.sh test       # 运行全部测试
```

`day10` 至 `day14` 也会启动综合 Web。原来的 `bash run.sh week2` 与 `bash run.sh week2 test` 作为兼容命令保留，但工程中没有 week2 目录。

IDEA 重新加载 `0demo/pom.xml`，Project SDK 和 Maven Runner JRE 选择 JDK 17。在 `com.phil.learning.day08.Day08Main`、`day09.Day09Main` 或 `com.phil.learning.Week02Application` 的 main 旁边选择 Debug。各包内有断点提示。Day08Main/Day09Main 不占用 HTTP 端口。

Spring 分支先用 Maven 打包，再运行包含依赖的 JAR。首次构建需联网下载依赖。纯 Java 示例和算法题走 JDK 编译分支，仍可使用 `bash run.sh day1`、`bash run.sh day7`、`bash run.sh compile`。

也可以执行：

```bash
mvn verify
mvn package
java -jar target/java-learning-demo-1.0-SNAPSHOT-spring.jar
```

普通 `java-learning-demo-1.0-SNAPSHOT.jar` 仍以 Day1 为入口；带 `-spring` 的 JAR 启动综合 Web。

## 接口与数据库

服务默认监听 `127.0.0.1:8081`：

- Swagger UI：`http://127.0.0.1:8081/swagger-ui/index.html`
- OpenAPI JSON：`http://127.0.0.1:8081/v3/api-docs`
- 自动配置实验：`http://127.0.0.1:8081/api/learning/config`

Swagger 的 Authorize 填 `learning-token`；其他客户端发送 `Authorization: Bearer learning-token`。固定 token 用于拦截器教学。根目录 `requests.http` 提供 CRUD、分页、关联、校验和事务实验用例。

```bash
curl -H 'Authorization: Bearer learning-token' \
  'http://127.0.0.1:8081/api/users?page=1&size=10'
curl -X POST -H 'Authorization: Bearer learning-token' \
  http://127.0.0.1:8081/api/learning/transactions/self-call
```

H2 自动执行 schema.sql/data.sql，预置用户、角色和转账账号，无需安装 MySQL。重启恢复初始数据。每次事务实验先重置账号与审计，实验按单请求顺序执行。

## 每日笔记

| 天数 | 内容 | 笔记 |
| --- | --- | --- |
| Day8 | Spring 核心 | [生命周期、作用域与代理](day08.md) |
| Day9 | Spring 事务 | [转账与回滚规则](day09.md) |
| Day10 | 自动配置 | [条件装配与配置优先级](day10.md) |
| Day11 | Web | [用户接口、校验与拦截器](day11.md) |
| Day12 | MyBatis | [SQL、分页与关联映射](day12.md) |
| Day13 | 测试与日志 | [JUnit、Mockito 与 traceId](day13.md) |
| Day14 | 综合复盘 | [请求链路与验收](day14.md) |

修改代码后重新运行脚本或 IDEA。端口占用时使用 `bash run.sh web --server.port=8082`，同步修改 requests.http 的 base。配置实验使用 `--learning.greeting.prefix=Hello` 或 `--learning.greeting.enabled=false`。Ctrl+C 关闭服务，可看到 PreDestroy 和连接池关闭日志。

Day10 的自动配置、条件开关和配置绑定保留在当前包内。准备发布可复用 starter 时，再把 greeting 包与 imports 资源提取为独立依赖库。
