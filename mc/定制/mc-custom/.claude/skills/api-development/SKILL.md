# API 接口开发规范

## 触发条件

当需要在 mc-custom 项目中新增 API 接口时使用：
- 添加 C 端接口（小程序/APP 调用）
- 添加 MP 端接口（后台管理调用）
- 添加 ServiceAPI（内部服务/MQ 调用）

## 接口类型

| 类型 | Controller | Service | DTO |
|------|-----------|---------|-----|
| API（C端） | `mc-custom-host-api` | `mc-custom-core` | `mc-custom-contract` |
| MPAPI（后台） | `mc-custom-host-mp` | `mc-custom-mpcore` | `mc-custom-mpcontract` |
| ServiceAPI（内部） | `mc-custom-host-service` | `mc-custom-core` | `mc-custom-contract` |

## 命名规范

### Controller 命名
- API：`{缩写}Controller`（如 `GHController`）
- MPAPI：`{缩写}MpController`（如 `GHMpController`）

### Service 命名
- `{缩写}Service` / `{缩写}MpService`

### 方法前缀
| 操作 | 前缀 | 示例 |
|------|------|------|
| 单条查询 | `get` | `getDetail` |
| 列表查询 | `query` / `list` | `queryPetList` |
| 保存/新增 | `save` | `saveBreed` |
| 更新 | `update` | `updateStatus` |
| 删除 | `delete` | `deleteConfig` |
| 判断 | `is` / `has` / `check` | `isVipMember` |
| 批量 | `batch` + 操作 | `batchImport` |

### API 路径
- 格式：`/{缩写}/{PascalMethodName}`
- 示例：`/GH/GetPetList`、`/GH/SaveBreed`

### Request/Response
- 格式：`{缩写}{功能}{Request|Response}`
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

// MongoDB Repository(数据访问层)
// C 端 API 的 Repository 放 core 模块
com.jd.mallcoo.custom.core.repository.mongo
com.jd.mallcoo.custom.core.repository.mongo.{商场缩写}
// MPAPI 的 Repository 放 mpcore 模块
com.jd.mallcoo.custom.mpcore.repository.mongo
com.jd.mallcoo.custom.mpcore.repository.mongo.{商场缩写}
```

## 分层规范（CRITICAL）

**Service 层禁止直接持有 `MongoTemplate` / `SqlSession` 等数据访问组件。** 所有 MongoDB 查询、更新、计数语句必须下沉到 Repository 层。

| 层 | 职责 | 禁止 |
|----|------|------|
| Controller | 参数路由、登录校验、返回包装 | 写业务逻辑 |
| Service | 业务编排、字段映射、调用 Repository / RPC | 直接写 `mongoTemplate.find/update/count` |
| Repository | 构造 `Criteria` / `Query` / `Update`，执行数据库操作 | 写业务判断、调用 RPC |

> **Repository 模块归属**：C 端 API（host-api → core）的 Repository 放 `mc-custom-core` 的 `core.repository.mongo`；MPAPI（host-mp → mpcore）的 Repository 放 `mc-custom-mpcore` 的 `mpcore.repository.mongo`。不要混用。

### Repository 命名
- 格式：`{缩写}{实体}Repository`
- 示例：`GHPetInfoRepository`、`OwnerInviteRepository`
- 继承 `BaseRepository<T extends BaseEntity>`（含 MallID 字段）或 `BaseIDRepository<T extends BaseIDEntity>`
- 字段名使用 `DBConsts` 常量（`DBConsts.ID`、`DBConsts.MAll_ID`、`DBConsts.STATUS`、`DBConsts.IS_DEL`、`DBConsts.CREATE_TIME`、`DBConsts.UPDATE_TIME`），禁止硬编码字符串

### 软删除约定
**删除业务记录时，记录必须保留，状态字段改为非 1（通常 `Status=0`），不使用 `IsDel=true`。**

- 列表 / 计数查询以 `Status=1` 为有效过滤条件，改 `Status` 可保证统计准确
- `IsDel=true` 仅用于真正需要隐藏的脏数据，不作为业务删除标记
- 示例：`Update update = new Update().set(DBConsts.STATUS, 0).set(DBConsts.UPDATE_TIME, LocalDateTime.now());`

## 关键节点日志

Repository 方法必须在关键节点打印日志，便于定位数据异常：

| 方法类型 | 必打日志 |
|---------|---------|
| 写操作（insert/update/delete） | 操作关键字段（id/mallId/userId）+ `MatchedCount` + `ModifiedCount` |
| 计数（count） | 查询条件关键值 + 返回 count |
| 单条查询（findOne） | 关键 id + 是否命中 |

示例：
```java
var result = mongoTemplate.updateFirst(query, update, GHPetInfo.class);
logger.info("softDeletePet petId={}, matched={}, modified={}",
        petId, result.getMatchedCount(), result.getModifiedCount());
```

## 代码模板

### Controller

```java
@RestController
@RequestMapping("/{缩写}")
@Api(tags = "{描述}")
public class XXController extends BaseController {

    @Autowired
    private XXService xxService;

    @ApiOperation("接口描述")
    @PostMapping("/MethodName")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<ResponseType> methodName(@RequestBody RequestType request) {
        return getResult(x -> xxService.method(x), request);
    }
}
```

### Service

```java
@Service
public class XXService extends ServiceBase {

    @Autowired
    private XXRepository xxRepository;

    public ResponseType method(RequestType request) {
        // 业务编排:字段映射、调用 Repository、调用 RPC
        return response;
    }
}
```

### Repository

```java
@Repository
public class XXRepository extends BaseRepository<XXEntity> {

    private static final Logger logger = LoggerFactory.getLogger(XXRepository.class);

    public XXEntity findActiveById(long id) {
        Query query = new Query(Criteria.where(DBConsts.ID).is(id)
                .and(DBConsts.IS_DEL).ne(true));
        return mongoTemplate.findOne(query, XXEntity.class);
    }

    public boolean softDelete(long id) {
        Query query = new Query(Criteria.where(DBConsts.ID).is(id)
                .and(DBConsts.IS_DEL).ne(true));
        Update update = new Update()
                .set(DBConsts.STATUS, 0)
                .set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        var result = mongoTemplate.updateFirst(query, update, XXEntity.class);
        logger.info("softDelete id={}, matched={}, modified={}",
                id, result.getMatchedCount(), result.getModifiedCount());
        return result.getModifiedCount() > 0;
    }
}
```

## 新增接口检查清单

- [ ] Controller 类名符合命名规范
- [ ] Service 类名符合命名规范
- [ ] Request/Response 命名规范
- [ ] API 路径规范（`/缩写/PascalMethod`）
- [ ] 代码放在正确模块
- [ ] 类注释和方法注释完整
- [ ] `@ApiOperation` 注解
- [ ] 权限注解按需添加
- [ ] Service 方法名前缀正确
- [ ] MongoDB 操作下沉到 Repository（Service 不直接持有 MongoTemplate）
- [ ] Repository 字段名使用 `DBConsts` 常量
- [ ] 软删除用 `Status=0`，不用 `IsDel=true`
- [ ] 写操作 / 计数 / 单条查询打印关键节点日志
