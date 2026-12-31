## Task 5: MapStruct Mapper — 7 个 Mapping

**Files:**
- Create: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/objmapping/FieldMapping.java`
- Create: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/objmapping/CapabilityMapping.java`
- Create: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/objmapping/VersionMapping.java`
- Create: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/objmapping/RouteMapping.java`
- Create: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/objmapping/PlanMapping.java`
- Create: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/objmapping/SubscriptionMapping.java`
- Create: `mc-model-engine-mp/src/main/java/com/jd/mallcoo/objmapping/ChangeLogMapping.java`

**Interfaces:**
- Consumes: Task 2 的实体类、Task 6 的 Vo / Request 类。
- Produces: 7 个 `@Mapper` 接口，`INSTANCE = Mappers.getMapper(...)`，供 Task 4 的 Service 使用。

- [ ] **Step 1: 创建 FieldMapping**

```java
package com.jd.mallcoo.objmapping;

import com.jd.mallcoo.contract.request.FieldSaveRequest;
import com.jd.mallcoo.contract.vo.FieldVo;
import com.jd.mallcoo.pojo.mongo.model.ModelEngineField;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

import java.util.List;

/**
 * @author mallcoo
 */
@Mapper
public interface FieldMapping {
    FieldMapping INSTANCE = Mappers.getMapper(FieldMapping.class);

    FieldVo toVo(ModelEngineField entity);
    List<FieldVo> toVoList(List<ModelEngineField> entities);
    ModelEngineField toEntity(FieldSaveRequest request);
}
```

- [ ] **Step 2: 创建 CapabilityMapping**

同上模式：`toVo(ModelEngineCapability)` / `toVoList(List<ModelEngineCapability>)` / `toEntity(CapabilitySaveRequest)`。`List<Integer> fieldCodes` 直接映射。

- [ ] **Step 3: 创建 VersionMapping**

`toVo(ModelEngineVersion)` / `toVoList(...)` / `toEntity(VersionSaveRequest)`。`List<Long> capabilityIds` / `List<Integer> fieldCodes` 直接映射。

- [ ] **Step 4: 创建 RouteMapping**

`toVo(ModelEngineRoute)` / `toVoList(...)` / `toEntity(RouteSaveRequest)`。`List<RouteField> fields` 直接映射（RouteField 是 POJO，MapStruct 自动映射同名字段）。

- [ ] **Step 5: 创建 PlanMapping**

`toVo(ModelEnginePlan)` / `toVoList(...)` / `toEntity(PlanSaveRequest)`。`List<PlanRoute> routes` 直接映射。

- [ ] **Step 6: 创建 SubscriptionMapping**

`toVo(ModelEngineSubscription)` / `toVoList(...)` / `toEntity(SubscriptionSaveRequest)`。

- [ ] **Step 7: 创建 ChangeLogMapping**

`toVo(ModelEngineChangeLog)` / `toVoList(...)`。

---
