# CLAUDE.md

本文件为 Claude Code 在 mc-custom 项目中工作提供指引。

## 项目概述

mc-custom 是 Mallcoo 平台的定制化后端 Java 服务，为各商场提供定制化业务接口。支持 C 端（小程序/APP）、后台管理端（MP）及内部服务调用三种接口类型。

**技术栈：** Java 8+ / Spring Boot / MyBatis / MySQL / Maven 多模块

## 项目结构

```
mc-custom/source/
├── pom.xml                     # 根 POM
├── mc-custom-pojo/             # 实体类 + Mapper
├── mc-custom-contract/         # C端 Request/Response DTO
├── mc-custom-mpcontract/       # 后台 MP端 Request/Response DTO
├── mc-custom-core/             # C端 Service 层
├── mc-custom-mpcore/           # MP端 Service 层
├── mc-custom-host-api/         # C端 Controller（面向小程序）
├── mc-custom-host-mp/          # MP端 Controller（面向后台）
├── mc-custom-host-service/     # 内部服务 Controller（MQ/定时任务）
├── mc-custom-host-task/        # 定时任务
├── mc-custom-common/           # 公共工具/异常
├── mc-custom-third-core/       # 第三方服务调用
└── mc-custom-mp/               # MP 相关公共模块
```

## 接口分层规范

| 接口类型 | Controller | Service | DTO |
|---------|-----------|---------|-----|
| **API**（C端） | `mc-custom-host-api` | `mc-custom-core` | `mc-custom-contract` |
| **MPAPI**（后台） | `mc-custom-host-mp` | `mc-custom-mpcore` | `mc-custom-mpcontract` |
| **ServiceAPI**（内部） | `mc-custom-host-service` | `mc-custom-core` | `mc-custom-contract` |

## 命名规范

### Controller
- 格式：`{项目缩写}Controller`（API）/ `{项目缩写}MpController`（MPAPI）
- 示例：`GHController`、`GHMpController`

### Service
- 格式：`{项目缩写}Service` / `{项目缩写}MpService`
- 方法前缀：`get`（单查）、`query/list`（列表）、`save`（保存）、`update`、`delete`、`is/has/check`（判断）

### API 路径
- 格式：`/{项目缩写}/{Pascal方法名}`
- 示例：`/GH/GetPetList`、`/GH/SavePet`

### Request/Response
- 格式：`{项目缩写}{功能描述}{Request|Response}`
- 示例：`GHSavePetRequest`、`GHPetListResponse`

## 包路径

```
// API Controller
com.jd.mallcoo.custom.host.open.web.controller

// MP Controller
com.jd.mallcoo.custom.host.mp.web.controller

// C端 Service
com.jd.mallcoo.custom.core.service.custom

// MP Service
com.jd.mallcoo.custom.mpcore.service.custom

// C端 DTO
com.jd.mallcoo.custom.contract.request / .response / .dto

// MP DTO
com.jd.mallcoo.custom.mp.contract.request / .response
```

## 代码模式

### Controller 模板

```java
@RestController
@RequestMapping("/{缩写}")
@Api(tags = "{描述}")
public class XXController extends BaseController {
    @Autowired
    private XXService xxService;

    @ApiOperation("接口描述")
    @PostMapping("/MethodName")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS) // C端需登录时加
    public BizResult<ResponseType> methodName(@RequestBody RequestType request) {
        return getResult(x -> xxService.method(x), request);
    }
}
```

### Service 模板

```java
@Service
public class XXService extends ServiceBase {
    @Autowired
    private XXMapper xxMapper;

    public ResponseType method(RequestType request) {
        // 业务逻辑
        return response;
    }
}
```

### 异常处理

```java
throw new BizException(0, "错误信息");
```

## 注意事项

- 每个 Controller 类必须有类注释和方法注释
- 每个方法必须加 `@ApiOperation` 注解
- 权限控制按需添加（`@UserLoginValidate` / `@CheckPermission`）
- Service 继承 `ServiceBase`，可使用 `getCurrUserCard()` 等基础方法
- 返回值统一使用 `BizResult<T>` 包装

## 禁止修改范围

**严禁修改底层公共层代码**，除非用户明确指导。以下模块为公共基础设施，不得擅自修改：

- `mc-custom-common/` — 公共工具类、异常定义、基础常量
- `mc-custom-mp/` — MP 相关公共模块
- `BaseController`、`ServiceBase`、`BaseMapper` 等基类
- `BizResult`、`BizException` 等框架级封装
- `pom.xml` 根 POM 的依赖版本和插件配置
- `com.jd.mallcoo.rpc.*`、`com.jd.mallcoo.framework.*` 等框架包
- 任何被多个业务模块共同依赖的接口/类

如需修改以上内容，必须先与用户确认。

## 编译与重启（修改后必须执行）

修改 Java 代码后，必须自动编译并重启本地服务，确保改动即时生效：

```bash
# 1. 停止旧进程
kill $(ps aux | grep 'mc-custom-host-mp.jar' | grep -v grep | awk '{print $2}')

# 2. 打包（跳过测试）
cd /Users/liuyong84/claude-tasks/6a1fa1a4b9f9d5095f08f0ea/mc-custom/source
mvn package -pl mc-custom-host-mp -am -DskipTests -q

# 3. 使用 Java 11 启动（后台运行）
/Users/liuyong84/Library/Java/JavaVirtualMachines/ms-11.0.30/Contents/Home/bin/java \
  -jar mc-custom-host-mp/target/mc-custom-host-mp.jar \
  --server.port=8081 --spring.profiles.active=dev &
```

**规则：每次修改后端代码完成后，自动执行上述流程，不需要用户额外指示。**

## Skills 框架

本项目已安装 superpowers-zh 技能框架（位于 `.claude/skills/`）。收到功能需求时，先用 `brainstorming` skill 分析；多步骤任务用 `writing-plans` 制定计划；声称完成前用 `verification-before-completion` 验证。
