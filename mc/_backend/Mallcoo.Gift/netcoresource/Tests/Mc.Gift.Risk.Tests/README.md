# 风控隔离测试

运行 `dotnet test netcoresource/Tests/Mc.Gift.Risk.Tests/Mc.Gift.Risk.Tests.csproj`，从 Mallcoo.Gift 仓库执行。

本机只有 .NET 9 SDK；此项目用 net9.0 链接实际新增业务源文件，测试首次风控、核验重试、HTTP 响应事实、消息字段、规则验证及实付更新。BoundaryStubs.cs 仅代替不可还原的私有包和周边应用契约，模拟仓储/HTTP/MQ，不启动任何业务宿主，不读取业务连接配置。它不能证明私有 API 签名兼容、net6.0 宿主编译通过或真实联调成功。

不要在此目录之外运行未筛选的宿主/集成测试。完整构建仍需组织提供私有 NuGet 源；取得后应另行编译三个真实宿主。

RedisLockTests 需要 PATH 中有 redis-server，仅启动随机端口、127.0.0.1 绑定、关闭持久化的临时进程，测试后终止并清理；不读取任何业务 Redis 配置。另用回环地址不可用端口验证修改被拒绝。
