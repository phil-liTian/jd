# mc-custom 项目结构分析

## 触发条件

当需要理解 mc-custom 项目架构、定位功能位置、按项目约定添加新功能时使用：
- 理解项目模块划分
- 定位某个功能的实现位置
- 添加新的商场定制功能
- 理解各模块间的依赖关系

## 项目模块结构

```
mc-custom/source/
├── pom.xml                       # 根 POM（Maven 多模块）
├── mc-custom-pojo/               # 实体类 + MyBatis Mapper
│   ├── entity/                   # 数据库实体（对应表结构）
│   ├── mapper/                   # Mapper 接口
│   └── mapper/xml/               # MyBatis XML
├── mc-custom-contract/           # C端 DTO（Request/Response）
├── mc-custom-mpcontract/         # 后台 MP 端 DTO
├── mc-custom-core/               # C端 Service 层
│   └── service/custom/           # 各商场 Service
├── mc-custom-mpcore/             # MP端 Service 层
│   └── service/custom/           # 各商场 MpService
├── mc-custom-host-api/           # C端 Controller
│   └── web/controller/           # API 接口
├── mc-custom-host-mp/            # MP端 Controller
│   └── web/controller/           # 后台接口
├── mc-custom-host-service/       # 内部服务 Controller
├── mc-custom-host-task/          # 定时任务
├── mc-custom-common/             # 公共（异常、工具）
├── mc-custom-third-core/         # 第三方服务调用
└── mc-custom-mp/                 # MP 公共模块
```

## 新增功能的标准流程

1. **建表** → `docs/sql/` 编写 DDL
2. **实体+Mapper** → `mc-custom-pojo`
3. **DTO** → `mc-custom-contract`（C端）/ `mc-custom-mpcontract`（MP端）
4. **Service** → `mc-custom-core`（C端）/ `mc-custom-mpcore`（MP端）
5. **Controller** → `mc-custom-host-api`（C端）/ `mc-custom-host-mp`（MP端）

## 已有商场项目缩写

| 缩写 | 商场 |
|------|------|
| BFC | BFC |
| CDDYC | 成都大悦城 |
| GH | 光环集团 |
| HJ | 荟聚 |
| Jiale | 家乐 |

## 关键基类

- `BaseController` — Controller 基类，提供 `getResult()` 方法
- `ServiceBase` — Service 基类，提供 `getCurrUserCard()`、标签操作等
- `BaseUserIdRequest` — C端请求基类（含 mallID + userID）
- `BaseMallIDRequest` — MP端请求基类（含 mallID）
- `BizResult<T>` — 统一响应包装
- `BizException` — 业务异常

## 快速定位

- 找某商场的 C 端接口：`mc-custom-host-api/.../controller/{缩写}Controller.java`
- 找某商场的后台接口：`mc-custom-host-mp/.../controller/{缩写}MpController.java`
- 找某商场的业务逻辑：`mc-custom-core/.../service/custom/{缩写}Service.java`
- 找 DTO 定义：`mc-custom-contract/.../request/{缩写小写}/` 或 `response/{缩写小写}/`
