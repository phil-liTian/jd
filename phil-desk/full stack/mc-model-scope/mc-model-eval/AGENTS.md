<comet-ambient-resume>
<!-- Managed by Comet. Edits inside this block may be replaced by comet init/update. -->
<!-- Contract: comet.resume_probe.v2 -->

## Comet Ambient Resume

在这个仓库中，开始处理需要改动或调查的任务前，如果可能存在活跃 Comet workflow，把当前用户请求传入只读探针：`comet resume-probe . --stdin --json`。

- 如果用户通过宿主明确调用任意 Comet Skill（例如 `@comet`、`/comet`、`@comet-native` 或 `/comet-hotfix`），显式调用优先于本恢复协议；不要运行 resume probe，直接进入被调用的 Skill。
- 只信任返回的 `workflow`、`skill` 和 `entrySource`；它们只由项目配置或无配置兼容回退决定。不得扫描或切换另一套 workflow。
- 如果 probe 返回 `auto_resume`，简短说明选中的 active change，并进入 `nextCommand` 指向的永久入口。不要把状态命令当作恢复入口直接推进。
- 如果 probe 返回 `ask_user`，只问一个简短问题并等待用户回复。
- 如果当前请求未明确调用 Comet Skill，且 probe 返回 `out_of_scope` 或 `none`，不要进入 Comet workflow。
- 如果配置或状态无效且没有 `nextCommand`，停止并报告原因；不要猜测另一个 workflow。
- 不能只因为存在 active change 就把无关任务挂到该 change。Native 的未提交改动由 Native 入口检查，不由探针自动归因。
</comet-ambient-resume>

## 模型评估项目强制代码约定

以下约定来自项目代码评审，后续新增或修改代码必须遵守：

1. 所有业务枚举必须实现 `CommonEnum`，并提供稳定的 `code` 和 `desc`；持久化或查询枚举值时使用 `getCode()`。
2. 本项目可以容忍一定程度的数据不一致，不使用 Spring/MongoDB 事务。禁止增加 `@Transactional`、`MongoTransactionManager` 或其他事务封装。
3. 不得修改 `GlobalExceptionHandler`。新增业务错误通过既有返回体和错误码体系处理。
4. MongoDB Repository 必须继承项目统一的 `BaseRepository`。`BaseRepository` 保持 `initRepo`、`CriteriaBase` 分页查询和 `generateNormalQuery` 的标准实现，不自行修改读偏好或增加额外初始化逻辑。
5. Controller 中所有业务接口统一使用 `@PostMapping`，不使用 `@GetMapping`、`@PutMapping`、`@DeleteMapping` 或 `@PatchMapping`。
6. 所有分页请求必须继承 `BasePageRequest`。该基类统一提供 `lastId`、`prePageIndex`、`pageIndex`、`pageSize`，并使用项目规定的校验消息和 OpenAPI 3 注解。
7. MongoDB 索引由运维/开发人员手动建立。实体上禁止增加 `@Indexed`、`@CompoundIndex`、`@CompoundIndexes`，应用中也禁止增加自动建索引代码。
8. Repository 分页能力统一使用 `com.jd.mallcoo.mp.filter` 下的 `CriteriaBase`、`CriteriaPool`、`PagingSpec` 和 `PagingResult`；这些类的当前源码就是标准实现，不另建替代分页模型。
9. `@PostMapping` 的值只用于描述接口动作，使用扁平名称（如 `getById`、`itemGetById`）。禁止在映射值中放 `{id}` 路径变量，Controller 禁止使用 `@PathVariable`；接口所需的 ID 必须定义在经过 `@Valid` 校验的请求体中。
10. DTO 不使用 `@JsonSerialize` 或 `ToStringSerializer`。字段按其 Java 类型使用项目默认 JSON 序列化行为。
11. 评测集由导入流程一次性写入。导入成功后，评测集元数据、样本、图片地址和基线结果永久不可修改或删除；Controller、Service 和 Repository 均不得提供评测集或样本的更新、删除、追加接口。需要调整数据时必须重新导入为新的评测集。
12. 所有资源型返回 DTO 必须继承项目统一的 `BaseDTO`，不得在具体 DTO 中重复声明 `creatorId`、`creator`、`updatorId`、`updator`、`createTime`、`updateTime`。内嵌值对象不继承 `BaseDTO`，避免输出无意义的审计字段。
13. 用户可能在生成代码后自行调整实体、DTO 或其他数据结构。发现 README 与代码存在冲突时，必须先向用户说明冲突并确认以哪一方为准；在用户确认前，不得擅自修改代码或 README。用户确认后，才能按确认结果修改代码、README，或同步修改两者。
14. 分页查询由 Repository 负责构造完整的 `Pager<TEntity>`，包括初始化空结果、查询条件、总数、排序、`skip`、`limit` 和数据列表。Service 禁止手工 `new Pager` 或复制分页字段；需要返回 DTO 时，由对象映射层直接转换整个 `Pager<TEntity>` 为 `Pager<TDTO>`。
15. 禁止使用 `while (true)`、`for (;;)` 等无显式终止条件的无限循环。游标分页必须先读取首批数据，并以当前批次非空作为循环条件；每轮末尾更新游标并读取下一批。

### BaseRepository 标准结构

```java
public class BaseRepository<TEntity, Tkey> extends MongoRepository<TEntity, Tkey> {

    protected MongoTemplate mongoTemplate;

    @Autowired
    public void initRepo(@Qualifier("photobonusMongoTemplate") MongoTemplate mongoTemplate,
                         @Qualifier("photobonusMongoSequence") MongoSequence sequence) {
        this.mongoTemplate = mongoTemplate;
        super.initRepository(mongoTemplate, sequence);
    }

    /**
     * 列表查询
     */
    public PagingResult<TEntity> getList(CriteriaBase<TEntity> criteria) {
        var clazz = (Class<TEntity>) ((ParameterizedType) getClass().getGenericSuperclass())
                .getActualTypeArguments()[0];
        var query = criteria.queryDefinition();
        var availCnt = mongoTemplate.count(query, clazz);
        criteria.getPaging().rectify(availCnt);

        Sort sort = Sort.by(Sort.Direction.DESC, "_id");
        query.with(sort).skip(criteria.skip()).limit(criteria.limit());
        var entities = mongoTemplate.find(query, clazz);

        return PagingResult.of(entities, criteria.getPaging());
    }

    public static Query generateNormalQuery() {
        Query query = new Query();
        query.addCriteria(Criteria.where("biz_status").is(BizStatusEnum.NORMAL.getCode()));
        return query;
    }
}
```

### BasePageRequest 标准字段

```java
@Schema(description = "分页请求通用参数")
public class BasePageRequest {
    @Min(value = 0, message = "最小不能小于0")
    @Schema(description = "上一次所在页的最后一条数据id")
    private Long lastId;

    @Min(value = 0, message = "最小不能小于0")
    @Schema(description = "上一次的页索引，可以与当前页索引相同",
            requiredMode = Schema.RequiredMode.REQUIRED)
    private int prePageIndex;

    @Min(value = 1, message = "最小不能小于1")
    @Schema(description = "页索引，从1开始", requiredMode = Schema.RequiredMode.REQUIRED)
    private int pageIndex;

    @Min(value = 1, message = "最小不能小于1")
    @Schema(description = "每页数量，最小为1", requiredMode = Schema.RequiredMode.REQUIRED)
    private int pageSize;
}
```

### BaseDTO 标准字段

```java
public class BaseDTO {
    @NotNull
    @Schema(description = "创建人Id", requiredMode = Schema.RequiredMode.REQUIRED)
    private Long creatorId;

    @NotNull
    @Schema(description = "创建人", requiredMode = Schema.RequiredMode.REQUIRED)
    private String creator;

    @NotNull
    @Schema(description = "更新人Id", requiredMode = Schema.RequiredMode.REQUIRED)
    private Long updatorId;

    @NotNull
    @Schema(description = "更新人", requiredMode = Schema.RequiredMode.REQUIRED)
    private String updator;

    @NotNull
    @Schema(description = "创建时间", requiredMode = Schema.RequiredMode.REQUIRED)
    private LocalDateTime createTime;

    @NotNull
    @Schema(description = "更新时间", requiredMode = Schema.RequiredMode.REQUIRED)
    private LocalDateTime updateTime;
}
```
