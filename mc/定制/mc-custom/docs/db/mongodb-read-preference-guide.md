# MongoDB 主从延迟与 ReadPreference 使用规范

## 一、问题背景

mc-custom 项目的 `MongoTemplate` 默认读偏好为 `secondaryPreferred`（优先读从节点），用于分担主节点压力。但 MongoDB 主从复制存在延迟（通常毫秒级，高负载下可能秒级），**写完立即读** 时从节点可能还没同步到最新数据，导致读到旧数据。

### 典型案例

**宠物删除后计数错误：** 删除宠物后 `remainCount` 仍为 1，导致"无宠物时移除会员标签"逻辑未触发。

**根因：** `softDeletePet` 写主节点后，`countActivePetsByUser` 立即读从节点，从节点尚未同步，读到旧数据。

**现象特征：** 第一次删除返回 remainCount=1（错误），再次调用返回 remainCount=0（正确）。这是主从延迟的典型表现。

### 社区身份认证审核场景

审核和解除认证操作中，先读记录做状态校验，再更新。如果读从节点拿到旧状态，会导致：

- **重复审核**：记录已审核通过，但从节点还显示"审核中"，再次审核会通过
- **解除失败**：记录已解除认证，但从节点还显示"已认证"，可以再次解除

---

## 二、什么时候需要考虑

**判断原则**：如果读到的数据会被用于**业务判断或状态校验**，且该数据可能刚被修改过，就必须从主节点读。

| 场景 | 是否需要 primaryPreferred | 说明 |
|------|--------------------------|------|
| 列表分页查询（展示用） | ❌ 不需要 | 从节点延迟可接受 |
| **写操作后立即读同一记录** | ✅ 必须 | 从节点可能还没同步 |
| **审核/解除认证前的状态校验** | ✅ 必须 | 依赖最新状态做判断 |
| C端提交后立即查询状态 | ✅ 必须 | 刚写入的记录从节点可能没有 |
| 删除后计数 | ✅ 必须 | count 依赖删除结果 |
| 新增后查询 | ✅ 必须 | 从节点可能还没有新记录 |
| 统计/报表查询 | ❌ 不需要 | 实时性要求不高 |

常见写后读场景：
- 删除后计数（如 softDeletePet → countActivePetsByUser）
- 新增后查询（insert → findOne）
- 更新后读取（update → find/count）
- 状态变更后判断（status 改写 → 依赖新状态的查询）

---

## 三、正确写法

### 方式一：临时切换 ReadPreference（推荐）

```java
/**
 * 从主节点读取认证记录（避免主从延迟导致读到旧数据）
 */
private Xtd3WhiteCollarAuth findByIdFromPrimary(Long id) {
    try {
        mongoTemplate.setReadPreference(ReadPreference.primaryPreferred());
        return mongoTemplate.findOne(
                new Query(Criteria.where("_id").is(id)),
                Xtd3WhiteCollarAuth.class);
    } finally {
        mongoTemplate.setReadPreference(ReadPreference.secondaryPreferred());
    }
}
```

**要点：**
1. `try-finally` 确保读完后**恢复**为 `secondaryPreferred`，不影响其他查询
2. 用 `findOne` + `Query` 替代 `findById`（`findById` 不受 ReadPreference 影响）
3. 仅在写后读的方法内切换，不要在类级别或全局修改
4. 用 `primaryPreferred` 而非 `primary`：主节点不可用时仍可降级读从，保证可用性

### 方式二：使用 BaseRepository 的 primaryPreferred 重载

```java
// BaseRepository 提供了 primaryPreferred 参数的重载
entity = repository.queryById(id, true);   // true = 从主节点读
entity = repository.query(criteria, true);  // true = 从主节点读
```

`BaseRepository` 内部实现与方式一一致，已封装好切换/恢复逻辑。

---

## 四、项目已有案例

| Repository / Service | 方法 | 场景 |
|----------------------|------|------|
| CommunityUserRepository | 写后读 | 用户数据变更后查询 |
| MetaZXOldMemberRepository | 写后读 | 会员信息变更后查询 |
| GHPetInfoRepository | countActivePetsByUser | 删除宠物后计数 |
| NationalExchangeRecordRepository | 查询 | 兑换记录查询 |
| NationalImportRecordRepository | 查询 | 导入记录查询 |
| Xtd3IdentityAuthMpService | findByIdFromPrimary | 审核/解除认证前状态校验 |

---

## 五、错误示例

```java
// ❌ findById 不受 ReadPreference 影响，无法临时切换
Xtd3WhiteCollarAuth auth = mongoTemplate.findById(request.getId(), Xtd3WhiteCollarAuth.class);

// ❌ 忘记恢复 ReadPreference
mongoTemplate.setReadPreference(ReadPreference.primaryPreferred());
Xtd3WhiteCollarAuth auth = mongoTemplate.findOne(query, Xtd3WhiteCollarAuth.class);
// 没有恢复！后续所有查询都会走主节点，增加主节点压力

// ❌ 不需要主节点读的场景也用 primaryPreferred
//    列表分页查询不需要，白白增加主节点压力
```

---

## 六、自查清单

新增或修改涉及 MongoDB 写操作时，检查：

- [ ] 写操作之后是否有立即读同一集合？
- [ ] 读操作是否依赖写操作的结果（计数、状态判断、返回新增记录）？
- [ ] 如果是，读操作是否已加 `ReadPreference.primaryPreferred()`？
- [ ] `try-finally` 是否恢复 `secondaryPreferred()`？
- [ ] 优先使用 `BaseRepository.queryById(id, true)` 等已封装方法
- [ ] 列表/统计等非实时查询**不要**用 `primaryPreferred`
