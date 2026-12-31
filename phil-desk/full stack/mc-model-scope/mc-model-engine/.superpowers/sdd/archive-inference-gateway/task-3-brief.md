## Task 3: Repository 层 — 7 个 Repository

**Files:**
- Create: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/repository/FieldRepository.java`
- Create: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/repository/CapabilityRepository.java`
- Create: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/repository/VersionRepository.java`
- Create: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/repository/RouteRepository.java`
- Create: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/repository/PlanRepository.java`
- Create: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/repository/SubscriptionRepository.java`
- Create: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/repository/ChangeLogRepository.java`

**Interfaces:**
- Consumes: `BaseRepository<TEntity, Long>`（已有，`extends MongoRepository<TEntity, Tkey>`，提供 `generateNormalQuery()` / `super.get(Query)` / `super.getList(Query)` / `super.insert(entity)` / `super.insertBatch(Collection)` / `super.updateOne(Query, Update)` / `super.findOneAndUpdate(Query, Update)` / `mongoTemplate` 字段）、`AuthRepUtil.buildUpdate()`、`BizStatusEnum.NORMAL.getCode()`。
- Produces: 7 个 `@Repository` 类，供 Task 4 的 Service 调用。方法签名见各 Repository 定义。

**关键约束:**
- 所有查询以 `generateNormalQuery()` 起点（强制 `biz_status=1`）
- Update 用 `AuthRepUtil.buildUpdate()` 构建（mp 有登录上下文）
- 查询枚举值用 `.is(Enum.CODE)` 不用枚举对象
- 分页查询带 `sort()`（按 `_id` 倒序配合 lastId 分页）
- 禁 `mongoTemplate.upsert()`
- 批量插入用 `super.insertBatch`，单条用 `super.insert`
- version.capabilityIds 改数组后，`getByCapabilityId` 可用 `Criteria.where("capability_ids").is(capId)` 原生查询
- `MongoRepository` 来自外部 jar `mc-mongodb-repository:0.1.10`，方法签名（insert/updateOne/findOneAndUpdate/get/getList/getPage）在首次编译时验证，若不一致即时调整

- [ ] **Step 1: 创建 FieldRepository**

```java
package com.jd.mallcoo.repository;

import com.jd.mallcoo.pojo.mongo.model.ModelEngineField;
import com.jd.mallcoo.repository.base.BaseRepository;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * @author mallcoo
 */
@Repository
public class FieldRepository extends BaseRepository<ModelEngineField, Long> {

    /**
     * 分页查询字段列表
     */
    public List<ModelEngineField> getPageList(Integer code, String name, String dataType, Long lastId, int pageSize) {
        Query query = generateNormalQuery();
        if (code != null) {
            query.addCriteria(Criteria.where("code").is(code));
        }
        if (StrUtil.isNotBlank(name)) {
            query.addCriteria(Criteria.where("name").regex(name));
        }
        if (StrUtil.isNotBlank(dataType)) {
            query.addCriteria(Criteria.where("data_type").is(dataType));
        }
        if (lastId != null && lastId > 0L) {
            query.addCriteria(Criteria.where("_id").lt(lastId));
        }
        query.with(Sort.by(Sort.Direction.DESC, "_id"));
        query.limit(pageSize);
        return super.getList(query);
    }

    /**
     * 按 code 查询字段（唯一性校验用）
     */
    public ModelEngineField getByCode(Integer code) {
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("code").is(code));
        return super.get(query);
    }

    /**
     * 排除自身的 code 重复检查
     */
    public boolean existsByCode(Integer code, Long excludeId) {
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("code").is(code));
        if (excludeId != null && excludeId > 0L) {
            query.addCriteria(Criteria.where("_id").ne(excludeId));
        }
        return super.get(query) != null;
    }
}
```

> 需 import `cn.hutool.core.util.StrUtil` 和 `org.springframework.data.domain.Sort`。

- [ ] **Step 2: 创建 CapabilityRepository**

方法：`getPageList(String code, Integer status, Long lastId, int pageSize)` / `getByCode(String code)` / `getByFieldCode(Integer fieldCode)`（反查包含某 fieldCode 的能力域，用 `Criteria.where("field_codes").is(fieldCode)`）。

```java
@Repository
public class CapabilityRepository extends BaseRepository<ModelEngineCapability, Long> {

    public List<ModelEngineCapability> getPageList(String code, Integer status, Long lastId, int pageSize) {
        Query query = generateNormalQuery();
        if (StrUtil.isNotBlank(code)) { query.addCriteria(Criteria.where("code").is(code)); }
        if (status != null) { query.addCriteria(Criteria.where("status").is(status)); }
        if (lastId != null && lastId > 0L) { query.addCriteria(Criteria.where("_id").lt(lastId)); }
        query.with(Sort.by(Sort.Direction.DESC, "_id"));
        query.limit(pageSize);
        return super.getList(query);
    }

    public ModelEngineCapability getByCode(String code) {
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("code").is(code));
        return super.get(query);
    }

    /** 反查包含某 fieldCode 的能力域 */
    public List<ModelEngineCapability> getByFieldCode(Integer fieldCode) {
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("field_codes").is(fieldCode));
        return super.getList(query);
    }
}
```

- [ ] **Step 3: 创建 VersionRepository**

方法：`getPageList(Integer status, String modelName, Long capabilityId, Long lastId, int pageSize)` / `getByIds(List<Long>)` / `getByCapabilityId(Long capId)`（数组 contains 查询）/ `updateStatus(Long id, Integer status)`（updateOne）。

```java
@Repository
public class VersionRepository extends BaseRepository<ModelEngineVersion, Long> {

    public List<ModelEngineVersion> getPageList(Integer status, String modelName, Long capabilityId, Long lastId, int pageSize) {
        Query query = generateNormalQuery();
        if (status != null) { query.addCriteria(Criteria.where("status").is(status)); }
        if (StrUtil.isNotBlank(modelName)) { query.addCriteria(Criteria.where("model_name").regex(modelName)); }
        if (capabilityId != null) { query.addCriteria(Criteria.where("capability_ids").is(capabilityId)); }
        if (lastId != null && lastId > 0L) { query.addCriteria(Criteria.where("_id").lt(lastId)); }
        query.with(Sort.by(Sort.Direction.DESC, "_id"));
        query.limit(pageSize);
        return super.getList(query);
    }

    public List<ModelEngineVersion> getByIds(List<Long> ids) {
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("_id").in(ids));
        return super.getList(query);
    }

    /** capability_ids 数组 contains 查询（原生数组格式后可用 .is） */
    public List<ModelEngineVersion> getByCapabilityId(Long capabilityId) {
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("capability_ids").is(capabilityId));
        return super.getList(query);
    }

    /** 状态流转 */
    public void updateStatus(Long id, Integer status) {
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("_id").is(id));
        Update update = AuthRepUtil.buildUpdate();
        update.set("status", status);
        super.updateOne(query, update);
    }
}
```

> 需 import `org.springframework.data.mongodb.core.query.Update`。

- [ ] **Step 4: 创建 RouteRepository**

方法：`getPageList(Long capabilityId, Integer status, Long lastId, int pageSize)` / `getOnlineByCapability(Long capId)`（查某能力域上线模板）/ `getRoutesReferencingVersion(Long versionId)`（反查 fields 引用该 version 的 route）。

```java
@Repository
public class RouteRepository extends BaseRepository<ModelEngineRoute, Long> {

    public List<ModelEngineRoute> getPageList(Long capabilityId, Integer status, Long lastId, int pageSize) {
        Query query = generateNormalQuery();
        if (capabilityId != null) { query.addCriteria(Criteria.where("capability_id").is(capabilityId)); }
        if (status != null) { query.addCriteria(Criteria.where("status").is(status)); }
        if (lastId != null && lastId > 0L) { query.addCriteria(Criteria.where("_id").lt(lastId)); }
        query.with(Sort.by(Sort.Direction.DESC, "_id"));
        query.limit(pageSize);
        return super.getList(query);
    }

    /** 查某能力域上线模板（唯一约束校验） */
    public ModelEngineRoute getOnlineByCapability(Long capabilityId) {
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("capability_id").is(capabilityId));
        query.addCriteria(Criteria.where("status").is(RouteStatusEnum.ONLINE.getCode()));
        return super.get(query);
    }

    /** 反查 fields 引用该 version 的 route（缓存清理用） */
    public List<ModelEngineRoute> getRoutesReferencingVersion(Long versionId) {
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("fields.model_version_id").is(versionId));
        return super.getList(query);
    }
}
```

- [ ] **Step 5: 创建 PlanRepository**

方法：`getPageList(Integer status, Integer type, Long lastId, int pageSize)` / `getDefaultPlan()` / `getPlansReferencingRoute(Long routeId)` / `clearOldDefault(Long excludeId)` / `updateStatus(Long id, Integer status)` / `updateDefault(Long id, Boolean isDefault)`。

```java
@Repository
public class PlanRepository extends BaseRepository<ModelEnginePlan, Long> {

    public List<ModelEnginePlan> getPageList(Integer status, Integer type, Long lastId, int pageSize) {
        Query query = generateNormalQuery();
        if (status != null) { query.addCriteria(Criteria.where("status").is(status)); }
        if (type != null) { query.addCriteria(Criteria.where("type").is(type)); }
        if (lastId != null && lastId > 0L) { query.addCriteria(Criteria.where("_id").lt(lastId)); }
        query.with(Sort.by(Sort.Direction.DESC, "_id"));
        query.limit(pageSize);
        return super.getList(query);
    }

    /** 查默认方案 type=1 & is_default=true & status=1 */
    public ModelEnginePlan getDefaultPlan() {
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("type").is(PlanTypeEnum.FORMAL.getCode()));
        query.addCriteria(Criteria.where("is_default").is(true));
        query.addCriteria(Criteria.where("status").is(PlanStatusEnum.ONLINE.getCode()));
        return super.get(query);
    }

    /** 反查 routes 引用该 route 的 plan（缓存清理用） */
    public List<ModelEnginePlan> getPlansReferencingRoute(Long routeId) {
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("routes.route_id").is(routeId));
        return super.getList(query);
    }

    /** 设新默认时取消旧默认 */
    public void clearOldDefault(Long excludeId) {
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("type").is(PlanTypeEnum.FORMAL.getCode()));
        query.addCriteria(Criteria.where("is_default").is(true));
        query.addCriteria(Criteria.where("_id").ne(excludeId));
        Update update = AuthRepUtil.buildUpdate();
        update.set("is_default", false);
        super.updateOne(query, update);
    }

    public void updateStatus(Long id, Integer status) {
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("_id").is(id));
        Update update = AuthRepUtil.buildUpdate();
        update.set("status", status);
        super.updateOne(query, update);
    }

    public void updateDefault(Long id, Boolean isDefault) {
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("_id").is(id));
        Update update = AuthRepUtil.buildUpdate();
        update.set("is_default", isDefault);
        super.updateOne(query, update);
    }
}
```

- [ ] **Step 6: 创建 SubscriptionRepository**

方法：`getPageList(Long mallId, Long planId, Integer status, Long lastId, int pageSize)` / `getEffectiveByMall(Long mallId)` / `deactivateByMall(Long mallId)` / `getMallIdsByPlanId(Long planId)`。

```java
@Repository
public class SubscriptionRepository extends BaseRepository<ModelEngineSubscription, Long> {

    public List<ModelEngineSubscription> getPageList(Long mallId, Long planId, Integer status, Long lastId, int pageSize) {
        Query query = generateNormalQuery();
        if (mallId != null) { query.addCriteria(Criteria.where("mall_id").is(mallId)); }
        if (planId != null) { query.addCriteria(Criteria.where("plan_id").is(planId)); }
        if (status != null) { query.addCriteria(Criteria.where("status").is(status)); }
        if (lastId != null && lastId > 0L) { query.addCriteria(Criteria.where("_id").lt(lastId)); }
        query.with(Sort.by(Sort.Direction.DESC, "_id"));
        query.limit(pageSize);
        return super.getList(query);
    }

    /** 查 mallId + status=1 生效订阅 */
    public ModelEngineSubscription getEffectiveByMall(Long mallId) {
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("mall_id").is(mallId));
        query.addCriteria(Criteria.where("status").is(SubscriptionStatusEnum.EFFECTIVE.getCode()));
        return super.get(query);
    }

    /** 切换时旧订阅置失效 */
    public void deactivateByMall(Long mallId) {
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("mall_id").is(mallId));
        query.addCriteria(Criteria.where("status").is(SubscriptionStatusEnum.EFFECTIVE.getCode()));
        Update update = AuthRepUtil.buildUpdate();
        update.set("status", SubscriptionStatusEnum.INEFFECTIVE.getCode());
        super.updateOne(query, update);
    }

    /** 查订阅某 plan 的 mallId 集合（设默认清缓存用） */
    public List<Long> getMallIdsByPlanId(Long planId) {
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("plan_id").is(planId));
        query.addCriteria(Criteria.where("status").is(SubscriptionStatusEnum.EFFECTIVE.getCode()));
        List<ModelEngineSubscription> list = super.getList(query);
        return BaseEntityUtil.toList(list, ModelEngineSubscription::getMallId);
    }
}
```

- [ ] **Step 7: 创建 ChangeLogRepository**

方法：`getPageList(Integer entityType, Long entityId, Integer changeType, LocalDateTime startTime, LocalDateTime endTime, Long lastId, int pageSize)` / `insert(ModelEngineChangeLog log)`。

```java
@Repository
public class ChangeLogRepository extends BaseRepository<ModelEngineChangeLog, Long> {

    public List<ModelEngineChangeLog> getPageList(Integer entityType, Long entityId, Integer changeType,
                                                   LocalDateTime startTime, LocalDateTime endTime,
                                                   Long lastId, int pageSize) {
        Query query = generateNormalQuery();
        if (entityType != null) { query.addCriteria(Criteria.where("entity_type").is(entityType)); }
        if (entityId != null) { query.addCriteria(Criteria.where("entity_id").is(entityId)); }
        if (changeType != null) { query.addCriteria(Criteria.where("change_type").is(changeType)); }
        if (startTime != null && endTime != null) {
            query.addCriteria(new Criteria().andOperator(
                Criteria.where("create_time").gte(startTime),
                Criteria.where("create_time").lte(endTime)
            ));
        }
        if (lastId != null && lastId > 0L) { query.addCriteria(Criteria.where("_id").lt(lastId)); }
        query.with(Sort.by(Sort.Direction.DESC, "_id"));
        query.limit(pageSize);
        return super.getList(query);
    }

    public void insert(ModelEngineChangeLog log) {
        super.insert(log);
    }
}
```

- [ ] **Step 8: 编译验证 mp 模块**

Run: `mvn -pl mc-model-engine-mp -T 1C -DskipTests compile`
Expected: BUILD SUCCESS

> 注意：首次编译会验证 `MongoRepository`（外部 jar `mc-mongodb-repository:0.1.10`）的 `insert/updateOne/findOneAndUpdate/get/getList` 方法签名。若签名不一致，按实际签名调整 Repository 代码。

- [ ] **Step 9: 触碰后重编确认**

Run: `touch mc-model-engine-mp/src/main/java/com/jd/mallcoo/repository/FieldRepository.java && mvn -pl mc-model-engine-mp -T 1C -DskipTests compile`
Expected: BUILD SUCCESS

---
