# MongoDB → MySQL (MyBatis-Plus) 迁移执行文档

## 1. 概述

将 mc-cardvoucher 项目中所有 MongoDB 数据库操作迁移至 MySQL，ORM 驱动使用 MyBatis-Plus 3.5.5。

**迁移范围**：

| 维度 | 数量 | 说明 |
|------|------|------|
| `@Document` 实体 | 87 | mc-cardvoucher-entity 模块 |
| Repository 文件 | 195 | coupon-api:52, mp:84, clientapp:5, repository:21, ts:33 |
| 活跃 Base 基类 | 6 | CardVoucher / ExtCardVoucher / Mall / CouponCenter + 2 Hidden |
| MongoDB 数据库 | 4 | Coupon, Coupon_Ext, CouponCenter, SP_Mall |
| MongoConfig 文件 | 16 | 4 库 × 4 service 模块 |
| 外部依赖 | 1 | mc-mongodb-repository (MongoRepository / MongoSequence / @AutoIncKey) |

**不在范围内**：Elasticsearch 仓储（CardVoucherBaseESRepository 等）、Doris 工具（CardVoucherInfoDorisUtil）、Redis、已注释的废弃代码。

## 2. 已确认设计决策

| 决策项 | 选定方案 |
|--------|---------|
| 多库路由 | dynamic-datasource-spring-boot3-starter，4 个 datasource：coupon(主)、coupon_ext、coupon_center、sp_mall |
| Hidden 只读副本 | 暂时指向主库，@DS 注解同主库，不做读写分离 |
| 复杂字段 (List/Map/Object) | MySQL JSON 列 + TypeHandler 自动序列化/反序列化 |
| Base 基类策略 | 新建 MySqlBaseRepository 兼容层，提供与原 MongoRepository 同名方法签名，内部用 BaseMapper+Wrapper 实现 |
| 字段名/表名 | 保持 MongoDB 集合名和字段名不变（PascalCase） |
| 无等价能力的 Mongo 操作 | 打 `// TODO(mongo-to-mysql): 原因` 标记 |
| findOneAndUpdate | 已实现方案：`UPDATE ... WHERE` 原子语句 + `affectedRows` 判断 + `SELECT` 返回更新后行，非 TODO |

## 3. 前置条件

- MyBatis-Plus 3.5.5 已在父 pom 声明（已确认）
- mysql-connector-java 已在 mc-cardvoucher-repository pom（已确认）
- mybatis-plus.mapper-locations=classpath:mapper/*.xml 已在各 hostweb 配置（已确认）
- MongoDB MCP 连接 `MongoDB-标准版测试` 可用，4 库均存在（已确认）
- 本地无 mongosh，索引提取通过 MCP `$indexStats` 聚合完成

## 4. 执行阶段

### 阶段 0：依赖与基础设施

| 编号 | 工作项 | 涉及文件 | 验证标准 |
|------|--------|---------|---------|
| 0.1 | 父 pom 引入 `dynamic-datasource-spring-boot3-starter` | `pom.xml` `<dependencyManagement>` | mvn dependency:tree 可见 |
| 0.2 | 14 个模块 pom 移除 `spring-boot-starter-data-mongodb` | coupon-api-service, mp-service, ts-service, clientapp-service, entity, repository, service-client, 各 business, 各 repository 模块的 pom.xml | 编译不报 mongo 缺失 |
| 0.3 | 所有模块 pom 移除 `mc-mongodb-repository` 依赖 | 同上引用该依赖的 pom | mvn dependency:tree 无该 artifact |
| 0.4 | 确认 mybatis-plus-spring-boot3-starter 下沉到全部 5 个 repository 模块 | mc-coupon-api-repository, mc-cardvoucher-mp-repository, mc-cardvoucher-clientapp-repository, mc-cardvoucher-repository, mc-cardvoucher-ts-repository 的 pom | 各 repository 模块可 import com.baomidou.mybatisplus.* |
| 0.5 | 确认 mysql-connector-java 在全部 5 个 repository 模块 | 同上 | 各模块可加载驱动 |

### 阶段 1：数据源配置

| 编号 | 工作项 | 涉及文件 | 验证标准 |
|------|--------|---------|---------|
| 1.1 | 4 个 hostweb application.properties 替换 Mongo URI 为 MySQL datasource | mc-coupon-api-hostweb, mc-cardvoucher-mp-website, mc-cardvoucher-clientapp-website, mc-cardvoucher-ts-hostweb, mc-cardvoucher-ts-mpsend-hostweb, mc-cardvoucher-export-hostweb 的 application.properties | 无 spring.data.mongodb.* 残留 |
| 1.2 | 配置 dynamic-datasource | 同上 | 配置格式见下方模板 |
| 1.3 | 删除 16 个 MongoConfig 文件 | clientapp-service, mp-service, ts-service, coupon-api-service 各 4 个 `*MongoConfig.java` | 无 MongoTemplate/MongoSequence Bean |
| 1.4 | 删除 MongoConverterConfig.java、MongoDatabaseConfig.java | mc-cardvoucher-repository/.../config/ | 无 MongoDB 映射器配置 |

**datasource 配置模板**（每个 hostweb application.properties）：

```properties
# 移除以下 4 行：
# spring.data.mongodb.coupon.uri=...
# spring.data.mongodb.couponext.uri=...
# spring.data.mongodb.couponcenter.uri=...
# spring.data.mongodb.spmall.uri=...

# 替换为：
spring.datasource.dynamic.primary=coupon
spring.datasource.dynamic.strict=true
spring.datasource.dynamic.datasource.coupon.url=${mysql.coupon.url}
spring.datasource.dynamic.datasource.coupon.username=${mysql.coupon.username}
spring.datasource.dynamic.datasource.coupon.password=${mysql.coupon.password}
spring.datasource.dynamic.datasource.coupon.driver-class-name=com.mysql.cj.jdbc.Driver
spring.datasource.dynamic.datasource.coupon_ext.url=${mysql.coupon_ext.url}
spring.datasource.dynamic.datasource.coupon_ext.username=${mysql.coupon_ext.username}
spring.datasource.dynamic.datasource.coupon_ext.password=${mysql.coupon_ext.password}
spring.datasource.dynamic.datasource.coupon_ext.driver-class-name=com.mysql.cj.jdbc.Driver
spring.datasource.dynamic.datasource.coupon_center.url=${mysql.coupon_center.url}
spring.datasource.dynamic.datasource.coupon_center.username=${mysql.coupon_center.username}
spring.datasource.dynamic.datasource.coupon_center.password=${mysql.coupon_center.password}
spring.datasource.dynamic.datasource.coupon_center.driver-class-name=com.mysql.cj.jdbc.Driver
spring.datasource.dynamic.datasource.spmall.url=${mysql.spmall.url}
spring.datasource.dynamic.datasource.spmall.username=${mysql.spmall.username}
spring.datasource.dynamic.datasource.spmall.password=${mysql.spmall.password}
spring.datasource.dynamic.datasource.spmall.driver-class-name=com.mysql.cj.jdbc.Driver
```

### 阶段 2：TypeHandler 实现

位置：`mc-cardvoucher-repository/src/main/java/com/jd/mallcoo/cardvoucher/repository/ado/typehandle/`

| 编号 | 工作项 | 处理类型 | 说明 |
|------|--------|---------|------|
| 2.1 | 检查现有 LongListTypeHandler 可用性 | `List<Long>` ↔ JSON 列 | 已存在，确认 extends BaseTypeHandler |
| 2.2 | 新建 StringListTypeHandler | `List<String>` ↔ JSON 列 | 如 Shop.photos |
| 2.3 | 新建 JsonObjectListTypeHandler\<T\> | `List<嵌套对象>` ↔ JSON 列 | 泛型基类，各实体按需建子类指定泛型 |
| 2.4 | 新建 MapTypeHandler | `Map<String,Boolean>` ↔ JSON 列 | 如 CouponExpiredNoticeTask.requestResult |
| 2.5 | 新建 JsonTypeHandler | `Object` ↔ JSON 列 | 如 OperatingLog.contentBefore/contentAfter, PaperTicketTemplate.jsonObj, PushHis.responseMsg |
| 2.6 | 新建 IntegerListTypeHandler | `List<Integer>` ↔ JSON 列 | 如 cancelTypeList, partTimeList, applyChannelList, typeList |
| 2.7 | 各实体按需创建具体 TypeHandler 子类 | List\<JoinMall\>、List\<GraphicDesc\>、List\<Entrance\>、List\<DailyPartTime\>、List\<OptCoupon\>、List\<MPPutInInfo\> 等 | 继承 JsonObjectListTypeHandler\<T\> |

**TypeHandler 实现模板**：

```java
public class JsonObjectListTypeHandler<T> extends BaseTypeHandler<List<T>> {
    private final Class<T> type;
    public JsonObjectListTypeHandler(Class<T> type) { this.type = type; }
    @Override
    public void setNonNullParameter(PreparedStatement ps, int i, List<T> list, JdbcType jdbcType) throws SQLException {
        ps.setString(i, JSON.toJSONString(list));
    }
    @Override
    public List<T> getNullableResult(ResultSet rs, String columnName) throws SQLException {
        String json = rs.getString(columnName);
        return json == null ? null : JSON.parseArray(json, type);
    }
    // ... 其他 getNullableResult 重载
}
```

### 阶段 3：实体迁移（87 个 @Document 实体）

位置：`mc-cardvoucher-entity/src/main/java/com/jd/mallcoo/cardvoucher/entity/`

**注解映射规则**：

| MongoDB 注解 | MyBatis-Plus 注解 | 说明 |
|---|---|---|
| `@Document(collection="X")` | `@TableName("X")` | 表名不变 |
| `@Id` + `@AutoIncKey` | `@TableId(type = IdType.AUTO)` | MySQL 原生 AUTO_INCREMENT，不再需要 MongoSequence |
| `@Field("X")` | `@TableField("X")` | 字段名不变 |
| `@BsonIgnore` | `@TableField(exist = false)` | 非持久化字段（各 *Desc 计算字段） |
| 无注解的 List/Map/Object 字段 | `@TableField(typeHandler = XxxTypeHandler.class)` | JSON 列 |
| 实体类 | `@TableName(autoResultMap = true)` | 有 TypeHandler 字段时必须加 |

**import 替换**：

| 移除 | 替换为 |
|------|--------|
| `org.springframework.data.mongodb.core.mapping.Document` | `com.baomidou.mybatisplus.annotation.TableName` |
| `org.springframework.data.mongodb.core.mapping.Field` | `com.baomidou.mybatisplus.annotation.TableField` |
| `org.springframework.data.annotation.Id` | `com.baomidou.mybatisplus.annotation.TableId` |
| `org.bson.codecs.pojo.annotations.BsonIgnore` | `com.baomidou.mybatisplus.annotation.TableField` |
| `com.jd.mallcoo.mongo.annotation.AutoIncKey` | (移除，用 @TableId 替代) |
| `org.bson.types.ObjectId` | (移除，改用 String) |

**复杂字段实体清单**（需 TypeHandler + autoResultMap）：

| 实体 | 字段 | 类型 | TypeHandler |
|------|------|------|-------------|
| CardVoucherInfo | joinMallIDList | List\<Long\> | LongListTypeHandler |
| CardVoucherRule | graphicDescList | List\<GraphicDesc\> | GraphicDescListTypeHandler |
| CardVoucherRule | busineServiceList | List\<Long\> | LongListTypeHandler |
| CardVoucherRule | entranceList | List\<Entrance\> | EntranceListTypeHandler |
| CardVoucherRule | partTimeList | List\<Integer\> | IntegerListTypeHandler |
| CardVoucherRule | joinMallList | List\<JoinMall\> | JoinMallListTypeHandler |
| CardVoucherRule | joinShopList | List\<JoinShop\> | JoinShopListTypeHandler |
| CardVoucherRule | dptList | List\<DailyPartTime\> | DailyPartTimeListTypeHandler |
| CardVoucherRule | applyChannelList | List\<Integer\> | IntegerListTypeHandler |
| CouponAffiliate | graphicDescList, busineServiceList, partTimeList, dptList, applyChannelList | 同上 | 同上 |
| VerificationRule | joinShopList, joinMallList | List\<嵌套\> | 对应 TypeHandler |
| Shop | photos | List\<String\> | StringListTypeHandler |
| OperatingLog | contentBefore, contentAfter | Object | JsonTypeHandler |
| PaperTicketTemplate | jsonObj | Object | JsonTypeHandler |
| PushHis | responseMsg | Object | JsonTypeHandler |
| CouponExpiredNoticeTask | requestResult | Map\<String,Boolean\> | MapTypeHandler |
| OfflineDelivery | joinShop | Object | JsonTypeHandler |
| OfflineDelivery | joinMallUserIDList | List\<Object\> | JsonTypeHandler |
| MPPutInCouponRule | cardTypeIDList | List\<Long\> | LongListTypeHandler |
| MPPutInCouponRule | picmList | List\<MPPutInInfo\> | MPPutInInfoListTypeHandler |
| CatOptCoupon | optCouponList | List\<OptCoupon\> | OptCouponListTypeHandler |
| CatSendCoupon | joinMallUserIDList | List\<JoinMallUser\> | JoinMallUserListTypeHandler |
| JoinShop | shopIDList, shopNameList | List\<Long\>, List\<String\> | LongList, StringList |
| ShopRelationTask | shopIDList | List\<Long\> | LongListTypeHandler |
| UseChannel | mallIDList | List\<Long\> | LongListTypeHandler |
| PutInChannel | mallIDList | List\<Long\> | LongListTypeHandler |
| PlatformConfig | mallIDList | List\<Long\> | LongListTypeHandler |
| ChangeCouponFollowUpTask | couponIDList | List\<Long\> | LongListTypeHandler |
| SendAbandonedTask | couponIDList | List\<Long\> | LongListTypeHandler |
| SendCouponFollowUpTask | couponIDList | List\<Long\> | LongListTypeHandler |
| SendCouponNoticeTask | cviList | List\<Long\> | LongListTypeHandler |
| RuleEditJoinPartTask | updateCvrIDList | List\<Long\> | LongListTypeHandler |
| VerCancelRecord | cancelTypeList | List\<Integer\> | IntegerListTypeHandler |
| CouponOperating | cancelTypeList | List\<Integer\> | IntegerListTypeHandler |
| CouponLifeCycle | cancelTypeList | List\<Integer\> | IntegerListTypeHandler |
| CouponConfig | typeList | List\<Integer\> | IntegerListTypeHandler |
| JoinShopS | joinShopList | List\<JoinShop\> | JoinShopListTypeHandler |

**执行顺序**：按 entity 子包逐个迁移（auditrule → basic → catbutler → catmanager → couponcenter → couponsettlement → info → keep → log → rule → sendcoupon → smallticketqrcode → statistics → task → tools → mall.entity）。

### 阶段 4：兼容 Base 层（核心杠杆点）

位置：`mc-cardvoucher-repository/src/main/java/com/jd/mallcoo/cardvoucher/repository/`

| 编号 | 工作项 | 说明 |
|------|--------|------|
| 4.1 | 新建 `mysql/MySqlBaseRepository<TEntity, TKey>` | 核心兼容层 |
| 4.2 | 实现 `insert(entity)` | BaseMapper.insert |
| 4.3 | 实现 `insertBatch(list)` | 批量 insert，分批 500 条 |
| 4.4 | 实现 `get(QueryWrapper)` → 单条 | selectOne |
| 4.5 | 实现 `getList(QueryWrapper)` → 列表 | selectList |
| 4.6 | 实现 `count(QueryWrapper)` → long | selectCount |
| 4.7 | 实现 `delete(QueryWrapper)` → 返回删除数 | delete |
| 4.8 | 实现 `updateOne(UpdateWrapper)` / `updateMany(UpdateWrapper)` | update，MyBatis-Plus 的 update 不区分 one/many，由 Wrapper 条件决定 |
| 4.9 | 实现 `findOneAndUpdate(QueryWrapper, UpdateWrapper)` | **已实现方案**：`UPDATE ... WHERE` 原子语句 + `affectedRows` 判断 + `SELECT` 返回更新后行。详见下方实现说明 |
| 4.10 | 改造 CardVoucherBaseRepository → extends MySqlBaseRepository + @DS("coupon") | 82 个子类的父类 |
| 4.11 | 改造 ExtCardVoucherBaseRepository → @DS("coupon_ext") | 82 个子类 |
| 4.12 | 改造 MallBaseRepository → @DS("spmall") | 18 个子类 |
| 4.13 | 改造 CouponCenterBaseRepository → @DS("coupon_center") | 8 个子类 |
| 4.14 | 改造 CouponCenterHiddenBaseRepository → @DS("coupon_center")（暂时主库） | 2 个子类 |
| 4.15 | 改造 ExtCardVoucherHiddenBaseRepository → @DS("coupon_ext")（暂时主库） | 2 个子类 |
| 4.16 | 删除 CardVoucherBsonContextMongo | BSON 原始操作上下文，不再需要 |
| 4.17 | 删除/注释 CouponSettlementBaseRepository、PPMallBaseRepository、SystemConfigBaseRepository | 已是注释状态，确认清理 |

**4.9 findOneAndUpdate 实现说明**：

核心思路：MySQL 的 `UPDATE ... WHERE` 是单条原子语句，WHERE 条件等价于 Mongo 的 find 条件，不需要 `SELECT FOR UPDATE`。

```java
public TEntity findOneAndUpdate(QueryWrapper<TEntity> qw, UpdateWrapper<TEntity> uw) {
    // 1. UPDATE table SET ... WHERE <uw 中的条件> — 单条 SQL，MySQL 保证原子性
    int affectedRows = mapper.update(null, uw);
    // 2. affectedRows > 0：条件匹配且更新成功 → SELECT 返回更新后行
    //    affectedRows == 0：条件不匹配 → 返回 null（等价 Mongo findOneAndUpdate 返回 null）
    if (affectedRows > 0) {
        return mapper.selectOne(qw);
    }
    return null;
}
```

原理：
- MySQL 的 `UPDATE ... WHERE` 是单条原子语句，WHERE 条件等价于 Mongo 的 find 条件
- `affectedRows > 0`：条件匹配且更新成功 → SELECT 返回更新后行
- `affectedRows == 0`：条件不匹配 → 返回 null（等价 Mongo findOneAndUpdate 返回 null）
- 并发安全：两个并发请求只有一个能匹配到目标状态并更新成功，另一个 `affectedRows=0`
- 不需要 `SELECT FOR UPDATE`：悲观锁反而引入死锁风险，`UPDATE WHERE` 已保证原子性

`.inc()` 场景：
- 原 Mongo: `Update.inc("CancelCount", 1)`
- MySQL: `uw.setSql("CancelCount = CancelCount + 1")`
- 同样是原子操作

微小差异：
- UPDATE 和 SELECT 之间有极窄窗口，理论上另一事务可能再次修改该行
- 返回值通常用于接口响应/展示，不用于后续写入判断
- 状态流转正确性由 UPDATE 的 WHERE 条件保证，不依赖 SELECT 结果
- 如需绝对一致，调用方加 `@Transactional` 即可（同事务内行锁保护）

调用方迁移示例（以核销 `use()` 为例）：

```java
// 原 MongoDB:
Query query = Query.query(Criteria.where("_id").is(param.getId())
        .and("State").is(State.Normal.getCode())
        .and("ReceiveState").is(ReceiveState.Receive.getCode()));
Update update = new Update()
        .set("UseState", UseCouponState.Used.getCode())
        .set("UpdateTime", LocalDateTime.now());
return findOneAndUpdate(query, update);

// 迁移后 MyBatis-Plus:
UpdateWrapper<CardVoucherInfo> uw = new UpdateWrapper<>();
uw.eq("_id", param.getId())
  .eq("State", State.Normal.getCode())
  .eq("ReceiveState", ReceiveState.Receive.getCode())
  .set("UseState", UseCouponState.Used.getCode())
  .set("UpdateTime", LocalDateTime.now());
QueryWrapper<CardVoucherInfo> qw = new QueryWrapper<CardVoucherInfo>().eq("_id", param.getId());
return findOneAndUpdate(qw, uw);
```

**MySqlBaseRepository 骨架**：

```java
public class MySqlBaseRepository<TEntity, TKey> {
    @Autowired
    protected SqlSession sqlSession;
    protected Class<TEntity> entityClass;

    @SuppressWarnings("unchecked")
    protected MySqlBaseRepository() {
        this.entityClass = (Class<TEntity>) ((ParameterizedType) getClass()
            .getGenericSuperclass()).getActualTypeArguments()[0];
    }

    protected BaseMapper<TEntity> mapper() {
        return sqlSession.getMapper(/* 动态获取或注册 */);
    }

    public void insert(TEntity entity) { mapper().insert(entity); }
    public void insertBatch(List<TEntity> list) { /* 分批 500 条 */ }
    public TEntity get(QueryWrapper<TEntity> qw) { return mapper().selectOne(qw); }
    public List<TEntity> getList(QueryWrapper<TEntity> qw) { return mapper().selectList(qw); }
    public long count(QueryWrapper<TEntity> qw) { return mapper().selectCount(qw); }
    public long delete(QueryWrapper<TEntity> qw) { return mapper().delete(qw); }
    public void updateOne(UpdateWrapper<TEntity> uw) { mapper().update(null, uw); }
    public void updateMany(UpdateWrapper<TEntity> uw) { mapper().update(null, uw); }

    public TEntity findOneAndUpdate(QueryWrapper<TEntity> qw, UpdateWrapper<TEntity> uw) {
        int affectedRows = mapper().update(null, uw);
        if (affectedRows > 0) {
            return mapper().selectOne(qw);
        }
        return null;
    }
}
```

**注意**：MyBatis-Plus 的 BaseMapper 需要注册为 Mapper 接口。由于原 Repository 是 class 而非 interface，有两种方案：
- 方案 A：为每个实体建一个 `interface XxxMapper extends BaseMapper<XxxEntity>` 接口，MySqlBaseRepository 通过 `@Autowired` 注入对应 Mapper
- 方案 B：MySqlBaseRepository 内部用 `SqlSessionTemplate` 直接执行，不走 Mapper 接口

建议方案 A，更符合 MyBatis-Plus 惯例。

### 阶段 5：Repository 迁移（195 个文件）

**查询构造映射规则**：

| MongoDB 写法 | MyBatis-Plus 写法 |
|---|---|
| `Query.query(Criteria.where("X").is(v))` | `new QueryWrapper<TEntity>().eq("X", v)` |
| `Criteria.where("X").in(list)` | `.in("X", list)` |
| `.nin(list)` | `.notIn("X", list)` |
| `.ne(v)` | `.ne("X", v)` |
| `.gt(v)` | `.gt("X", v)` |
| `.lt(v)` | `.lt("X", v)` |
| `.lte(v)` | `.le("X", v)` |
| `.gte(v)` | `.ge("X", v)` |
| `.regex(kw)` | `.like("X", kw)` |
| `new Criteria().orOperator(c1, c2)` | `.or(w -> w.eq(...), w -> w.eq(...))` 或嵌套 wrapper |
| `new Criteria().andOperator(c1, c2)` | `.and(w -> ...)` |
| `query.fields().include("A","B")` | `wrapper.select("A", "B")` |
| `query.fields().exclude("A")` | 无直接等价，改为显式 select 需要的列 |
| `query.skip(s).limit(n)` | `new Page<>((s/n)+1, n)` 或 `wrapper.last("LIMIT s, n")` |
| `query.with(Sort.by(ASC, "X"))` | `.orderByAsc("X")` |
| `query.with(Sort.by(DESC, "X"))` | `.orderByDesc("X")` |
| `Update.set("X", v)` | `new UpdateWrapper<TEntity>().set("X", v)` |
| `Update.inc("X", 1)` | `.setSql("X = X + 1")` |
| `Update.update("X", v)` | `.set("X", v)` |
| `Criteria.where("_id").is(id)` | `.eq("_id", id)` 或 `.eq("id", id)` 视主键列名 |

**分模块执行顺序**（建议按依赖关系从底层到上层）：

| 编号 | 模块 | 文件数 | 依赖说明 |
|------|------|--------|---------|
| 5.1 | mc-cardvoucher-repository | 21 | Base 层 + 工具类，ES/Doris 不改 |
| 5.2 | mc-cardvoucher-clientapp-repository | 5 | 最少，先验证模式 |
| 5.3 | mc-coupon-api-repository | 52 | 核心券 API |
| 5.4 | mc-cardvoucher-ts-repository | 33 | 定时任务 |
| 5.5 | mc-cardvoucher-mp-repository | 84 | 最大，最后做 |

**每个 Repository 的迁移步骤**：
1. 移除 `org.springframework.data.mongodb.*` import
2. 移除 `import static org.springframework.data.mongodb.core.query.Criteria.where` 等
3. 添加 `com.baomidou.mybatisplus.core.conditions.query.QueryWrapper` / `UpdateWrapper` import
4. 将每个方法中的 `Query`/`Criteria` 构造改为 `QueryWrapper`
5. 将每个方法中的 `Update` 构造改为 `UpdateWrapper`
6. 确认调用基类方法签名不变（insert/getList/get/count/delete/updateOne/updateMany/findOneAndUpdate）
7. 编译验证

### 阶段 6：MongoDB 特有能力 → TODO 标记

**TODO 标记格式**：`// TODO(mongo-to-mysql): <原因> / <建议方案>`

| 编号 | 场景 | 涉及文件 | TODO 原因 | 建议方案 |
|------|------|---------|----------|---------|
| 6.1 | 聚合框架 `$group`/`$match`/`$project`/`count()` | TotalSCStatisticsRepository (mp + coupon-api)、DailySCStatisticsRepository (mp + coupon-api)、PutInCouponManageRepository | MongoDB Aggregation Pipeline 无 MyBatis-Plus Wrapper 等价 | 用自定义 Mapper XML + SQL GROUP BY 重写，或用 MyBatis-Plus `selectMaps` + `groupBy` |
| 6.2 | 原生 BSON 动态查询 `Document.parse(jsonfind)` + `FindIterable` + `ObjectId` | OperatingBsonLogRepository | 动态 JSON 查询条件 + ObjectId/NumberLong 格式化，MySQL 无等价 | 重新设计为基于字段的条件查询；如需保留动态查询，用 MyBatis 动态 SQL |
| 6.3 | 数组字段包含查询 `Criteria.where("JoinMallIDList").in(mallID)` | CardVoucherInfoRepository (多处 getListForUse, getForCheckVCode, getMallAnVCodeList 等) | MongoDB 数组包含查询；MySQL JSON 列需 `JSON_CONTAINS` | QueryWrapper `.apply("JSON_CONTAINS(JoinMallIDList, CAST({0} AS JSON))", mallID)` 或自定义 Mapper SQL |
| 6.4 | fields().exclude() 反向投影 | CardVoucherInfoRepository.getByUserAndIdOrVCode | MyBatis-Plus 只支持正向 select | 改为显式列出需要的列 |

**聚合 Repository 详细 TODO 清单**：

| 文件 | 方法 | Mongo 聚合操作 | SQL 等价 |
|------|------|--------------|---------|
| mp/TotalSCStatisticsRepository | flushRepeat | `$match` + `$group` by MallID+SendDate | `SELECT MallID, SendDate, COUNT(*) FROM TotalSendCouponStatistics WHERE ... GROUP BY MallID, SendDate` |
| coupon-api/TotalSCStatisticsRepository | flushRepeat | 同上 | 同上 |
| mp/DailySCStatisticsRepository | flushRepeat | `$match` + `$group` by MallID+SendDate | `SELECT ... FROM DailySendCouponStatistics ... GROUP BY ...` |
| coupon-api/DailySCStatisticsRepository | flushRepeat | 同上 | 同上 |
| mp/PutInCouponManageRepository | getAggregateCount | `$match` + `$group("CouponCenterRuleID").count()` + `$project` | `SELECT CouponCenterRuleID, COUNT(*) FROM PutInCouponManage WHERE ... GROUP BY CouponCenterRuleID` |

### 阶段 7：清理与验证

| 编号 | 工作项 | 说明 | 验证标准 |
|------|--------|------|---------|
| 7.1 | 全量编译 | `mvn clean compile -DskipTests` | BUILD SUCCESS |
| 7.2 | 全局搜索残留 | 搜索 `org.springframework.data.mongodb`、`com.mongodb`、`com.jd.mallcoo.mongo`、`org.bson` | 零残留（ES 模块除外） |
| 7.3 | 确认 ES/Doris 不受影响 | CardVoucherBaseESRepository、CardVoucherInfoESRepository、CardVoucherInfoDorisUtil 保持原样 | 无改动 |
| 7.4 | 通过 MCP 提取 MongoDB 索引，生成 MySQL 索引 DDL | 详见 7.4 子步骤 | 每张表有对应索引 DDL |
| 7.5 | 生成建表 DDL SQL | 87 张表，列名=实体 @Field 值，JSON 列类型，AUTO_INCREMENT 主键 | DDL 可在 MySQL 执行 |
| 7.6 | 各 hostweb 启动验证 | `mvn -pl mc-coupon-api-hostweb spring-boot:run -Dport=8081` 等 | /actuator/health 返回 UP |

#### 7.4 索引提取子步骤

**已确认**：
- 4 库存在：Coupon(37 集合)、Coupon_Ext(57 集合)、CouponCenter(24 集合)、SP_Mall(257 集合)
- `collection-indexes` MCP 工具仅限 Atlas，不可用
- `$indexStats` 聚合可用，返回 name/key(字段+方向)/spec.unique 完整信息
- 本地无 mongosh，MCP 是唯一通道

| 步骤 | 操作 | 工具 | 说明 |
|------|------|------|------|
| a | 遍历 4 库中与 87 个实体对应的集合 | MongoDB-______list-collections | 跳过 _Sequence、system.profile、*_Keep、temp_* 等非业务集合 |
| b | 对每个集合执行 `$indexStats` 聚合 | MongoDB-______aggregate, pipeline: `[{"$indexStats": {}}]` | 返回所有索引（含 ops=0 未使用的） |
| c | 解析索引信息 | - | 从 key 取字段名+方向(1→ASC, -1→DESC)；从 spec.unique 取是否唯一；跳过 _id_ 索引 |
| d | 转换为 MySQL 索引 DDL | - | 单列→CREATE INDEX；复合→按字段顺序；unique→CREATE UNIQUE INDEX；字段名保持 PascalCase |
| e | 特殊索引处理 | - | 多键索引(数组字段)→MySQL JSON 列无法直接建普通索引，用虚拟列+索引或 TODO；TTL 索引→无等价 TODO；文本索引→FULLTEXT |
| f | 合并到建表 DDL | - | 每张表 CREATE TABLE 后追加 CREATE INDEX |

**已验证的 CardVoucherInfo (Coupon_Ext) 索引映射示例**：

| MongoDB 索引 | key | unique | MySQL DDL |
|---|---|---|---|
| `_id_` | `{_id:1}` | - | 跳过（PRIMARY KEY） |
| `idx_VCode` | `{VCode:1}` | 否 | `CREATE INDEX idx_VCode ON CardVoucherInfo (VCode ASC);` |
| `CenterVCode_1_MallID_1` | `{CenterVCode:1, MallID:1}` | 是 | `CREATE UNIQUE INDEX idx_centerVcode_mallid ON CardVoucherInfo (CenterVCode, MallID);` |
| `MallID_1_UserID_1_TraceID_1` | `{MallID:1, UserID:1, TraceID:1}` | 是 | `CREATE UNIQUE INDEX idx_mallid_userid_traceid ON CardVoucherInfo (MallID, UserID, TraceID);` |
| `MallID_1_CreateTime_-1` | `{MallID:1, CreateTime:-1}` | 否 | `CREATE INDEX idx_mallid_createtime ON CardVoucherInfo (MallID ASC, CreateTime DESC);` |
| `MallID_1_UseState_1` | `{MallID:1, UseState:1}` | 否 | `CREATE INDEX idx_mallid_usestate ON CardVoucherInfo (MallID, UseState);` |
| `UserID_1_UseState_1__id_-1` | `{UserID:1, UseState:1, _id:-1}` | 否 | `CREATE INDEX idx_userid_usestate_id ON CardVoucherInfo (UserID, UseState, _id DESC);` |
| `UseState_1_CreateTime_1_OperatorTime_1` | `{UseState:1, CreateTime:1, OperatorTime:1}` | 否 | `CREATE INDEX idx_usestate_createtime_operatortime ON CardVoucherInfo (UseState, CreateTime, OperatorTime);` |
| `UpdateTime_-1` | `{UpdateTime:-1}` | 否 | `CREATE INDEX idx_updatetime ON CardVoucherInfo (UpdateTime DESC);` |
| `CVRID_1` | `{CVRID:1}` | 否 | `CREATE INDEX idx_cvrid ON CardVoucherInfo (CVRID);` |
| `GroupID_1_State_1` | `{GroupID:1, State:1}` | 否 | `CREATE INDEX idx_groupid_state ON CardVoucherInfo (GroupID, State);` |
| `BussinessID_1_MallID_1` | `{BussinessID:1, MallID:1}` | 否 | `CREATE INDEX idx_bussinessid_mallid ON CardVoucherInfo (BussinessID, MallID);` |

**注意事项**：
- 索引名统一加 `idx_` 前缀，避免与 MySQL 保留字冲突
- MongoDB 索引方向(1/-1)在 InnoDB 单列索引无性能差异，复合索引方向需保留
- `$indexStats` 覆盖全部索引（含 ops=0），但若集合为空可能无返回，需 fallback

## 5. Base 基类 → 数据源映射表

| Base 基类 | 原 Mongo DB | @DS 注解 | 子类数 | 状态 |
|---|---|---|---|---|
| CardVoucherBaseRepository | Coupon | `@DS("coupon")` | 82 | 活跃 |
| ExtCardVoucherBaseRepository | Coupon_Ext | `@DS("coupon_ext")` | 82 | 活跃 |
| MallBaseRepository | SP_Mall | `@DS("spmall")` | 18 | 活跃 |
| CouponCenterBaseRepository | CouponCenter | `@DS("coupon_center")` | 8 | 活跃 |
| CouponCenterHiddenBaseRepository | CouponCenter (读副本) | `@DS("coupon_center")` | 2 | 暂时主库 |
| ExtCardVoucherHiddenBaseRepository | Coupon_Ext (读副本) | `@DS("coupon_ext")` | 2 | 暂时主库 |
| CouponSettlementBaseRepository | CouponSettlement | - | - | 已注释，清理 |
| PPMallBaseRepository | Mallcoo | - | - | 已注释，清理 |
| SystemConfigBaseRepository | Config | - | - | 已注释，清理 |

## 6. 验收检查清单

- [ ] `mvn clean compile -DskipTests` 全量编译通过
- [ ] 全局搜索 `org.springframework.data.mongodb` 零残留（ES 模块除外）
- [ ] 全局搜索 `com.jd.mallcoo.mongo` 零残留
- [ ] 全局搜索 `org.bson` 零残留（ES 模块除外）
- [ ] 87 个实体均使用 `@TableName` + `@TableId` + `@TableField`
- [ ] 6 个 Base 基类均 extends MySqlBaseRepository + @DS 注解
- [ ] 195 个 Repository 均使用 QueryWrapper/UpdateWrapper
- [ ] findOneAndUpdate 已实现（UPDATE WHERE + SELECT 方案），非 TODO
- [ ] 所有 TODO 标记格式统一：`// TODO(mongo-to-mysql): 原因`
- [ ] 4 个 hostweb application.properties 无 mongo 配置残留
- [ ] 16 个 MongoConfig 文件已删除
- [ ] 建表 DDL SQL 生成（87 张表 + 索引）
- [ ] 至少 1 个 hostweb 启动健康检查通过

## 7. 风险与注意事项

1. **findOneAndUpdate 原子性**：已用 `UPDATE ... WHERE` + `SELECT` 方案实现。UPDATE 的 WHERE 条件保证状态流转正确性（并发只有一个能匹配成功）。UPDATE 和 SELECT 之间有极窄窗口，如需绝对一致调用方加 `@Transactional`。
2. **数组字段查询性能**：JSON 列上的 JSON_CONTAINS 查询无法走索引（除非用虚拟列+索引），JoinMallIDList 相关查询可能性能下降。
3. **聚合查询**：MongoDB Aggregation Pipeline 功能比 SQL GROUP BY 更丰富（如 $unwind 展开），如有复杂聚合需逐个确认。
4. **事务**：MongoDB 文档操作天然单文档原子，MySQL 跨表操作需考虑事务边界。dynamic-datasource 的 @DS 切换不支持跨库事务。
5. **_Sequence 集合**：MongoDB 用 _Sequence 集合 + MongoSequence 实现自增 ID，MySQL 用原生 AUTO_INCREMENT，需确认 ID 连续性不影响业务。
6. **数据迁移**：本文档仅涉及代码迁移，实际 MongoDB → MySQL 数据迁移需另行处理。
