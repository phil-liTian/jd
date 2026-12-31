# QueryRedeemableGifts 可兑换礼品方案可扩展性分析

> 仅分析，未修改任何代码。

| 项 | 值 |
|---|---|
| 文档日期 | 2026-08-18 |
| 分支 | `dev-lp-hj-gift` |
| 作者 | Liu-Peng |
| 相关接口 | `POST /HuiJu/QueryRedeemableGifts` |
| 相关类 | `HJService.queryRedeemableGifts` |
| 实体 | `HJPointsMallGift`（`@Document(collection = "HJPointsMallGift")`） |
| 价格模型 | `GiftGradePriceModel`（`CardTypeID` / `CardLevel` / `OriginalPoints` / `CurrentPoints`） |

---

## 一、当前方案本质

`HJService.queryRedeemableGifts` 做三件事：

1. `hjPointsMallGiftRepository.query(where(MallID + Status=1))` —— 一次性把该商场**所有上架礼品完整文档**拉进 JVM；
2. 在 Java 里逐个遍历，按用户 `cardTypeID` 在 `GradePrices` 数组里匹配出该用户的 `requiredPoints`，收集 `req > 0` 的进 `candidates`；
3. `selectTieredGifts` 在内存里排序 + 分档（低 4 / 中 6 / 高 2）+ 级联回填。

即：**过滤、排序、分档全部发生在应用内存**，MongoDB 只负责"把这个商场的全量上架礼品给我"。

分档阈值用整数交叉乘避免浮点：
- 低档 `req*2 < P`（即 `< P×50%`）
- 中档 `req < P`（即 `≥ P×50%` 且 `< P`）
- 高档 `req*5 < P*6`（即 `≥ P` 且 `< P×120%`）

退化保护：`P/2 < minReq` → 返回积分最低的 12 个（覆盖 `P=0`）。

---

## 二、优点

| 优点 | 说明 |
|---|---|
| 简单 | 一次 DB 往返，逻辑全在内存，分档/回填基于完整数据，边界情况不漏 |
| 无 DB 侧复杂度 | 不需要聚合管道、不需要 `$elemMatch`、不依赖特殊索引（只要 `{MallID, Status}` 能定位即可） |
| 可读/可维护 | 分档与回填是纯 Java 流式逻辑，易于理解和测试 |
| 正确性强 | 全量排序后再选档，三档边界、级联回填、"总数尽量接近 12"都能精确满足，无分次查询拼接遗漏 |

---

## 三、缺点

| 缺点 | 量级影响 |
|---|---|
| O(N) 内存 | 每个礼品文档约 0.5–1.5 KB（含 `GradePrices` 数组），N 越大堆内存线性增长，且每次请求都是短命大对象 |
| O(N) 网络传输 + BSON 反序列化 | 全量文档跨网络搬运 + 反序列化，这是真正的瓶颈（不是排序 CPU） |
| O(N log N) 排序 | CPU 上不贵，10 万级仅毫秒级，但会叠加在 GC/反序列化之上 |
| GC 压力 | 大量短命数组/List 对象，高频请求下 Young GC 频繁 |
| 并发放大效应 | 100 并发 × 全量加载 = 内存/连接池/网络瞬间打满 |
| 无 DB 端下推 | 排序、分档、limit 都没推到 MongoDB，无法利用索引裁剪结果集 |

**关键瓶颈是 I/O + 内存 + 反序列化，不是排序算法本身。** 优化方向应是"少拉数据"，而非"换个更快的排序"。

---

## 四、不同数据量下的可行性

以单文档 ~1 KB 估算（含 `GradePrices`）：

| 可兑换礼品量 | 单次请求内存/网络 | 延迟（单用户） | 结论 |
|---|---|---|---|
| 几千（~1k–5k） | ~1–5 MB | 5–50 ms | ✅ 完全可行，无需改动 |
| 几万（~1万–5万） | ~10–50 MB | 50–500 ms | ⚠️ 临界。单用户勉强，并发明显劣化，GC 抖动可见，建议尽快重构 |
| 几十万（~10万+） | ~100 MB+ | 秒级 | ❌ 不可行。单请求即百 MB 级，并发下 OOM/超时风险高，必须重构 |

**结论：几千量级完全没问题；几万是临界点需要预警；几十万不可行。**

---

## 五、关键结构性约束

这是评估替代方案的前提：**用户的 `requiredPoints` 不是顶层可查询字段**，它来自 `GradePrices` 数组里匹配 `cardTypeID` 的那个元素。

```
GiftGradePriceModel: cardTypeID / cardLevel / originalPoints / currentPoints
HJPointsMallGift:    List<GiftGradePriceModel> gradePrices
```

含义：
- 不能直接 `Criteria.where("CurrentPoints").lt(P)` —— 那会匹配**任意卡级**的价格，不是用户这一档的；
- 但 MongoDB 的 **`$elemMatch` 可以**把"匹配用户卡级 + 价格区间"推到 DB 侧；
- `$elemMatch` 要快，依赖 **`GradePrices.CardTypeID`（最好带 `CurrentPoints`）的多键索引**。索引是否存在，是所有 DB 侧替代方案的前提（近期有 `docs(db)…索引设计` 的提交，说明索引是活的关注点）。

---

## 六、替代方案（仅分析，不实现）

### 方案 A：聚合管道下推
`$match MallID+Status → $unwind GradePrices → $match CardTypeID + CurrentPoints>0 → $project(含 requiredPoints) → $sort`
- 把过滤/投影/排序推到 DB，只回传投影后的小结果；
- 分档仍可在内存做（结果已排序且小），或用 `$facet` 分三桶；
- 依赖 `GradePrices.CardTypeID` 索引，否则 `$unwind`+扫描反而更慢；
- 只动 `HJService`（用 `mongoTemplate`，已可访问），不碰 POJO/公共层。

### 方案 B：分档分次小查询
三档各发一条 `$elemMatch(CardTypeID + CurrentPoints 区间)` + `sort ASC` + 小 `limit`（4/6/2）；回补时再补 1–2 条小查询；退化场景一条 `sort limit 12`。
- 每条结果 ≤12，内存恒定；多条小往返换内存；
- **强依赖多键索引**，无索引则每次 `$elemMatch` 都是全表扫，比现在更差；
- 适合索引到位、且想严格控制内存的场景。

### 方案 C：预计算/缓存索引
在礼品同步入口（`SyncPointsMallGift` 已存在）维护 Redis 有序集合：`hj:gift:points:{mallId}:{cardTypeId}`，member=giftId、score=requiredPoints。查询用 `ZRANGEBYSCORE` 按档取。
- O(log N) 取数，亚毫秒；几十万量级的最优解；
- 改动较大：动同步路径 + 引入 Redis 依赖 + 失效逻辑（下架/同步时更新）。跨入缓存基础设施，需用户确认。

### 方案 D（推荐）：DB 端 sort + 小窗口内存回填
只拉一个**有上限的有序窗口**：`$elemMatch(CardTypeID + CurrentPoints < P×1.2)` + `sort ASC` + `limit ~50`，然后在这 ≤50 条的小集合上跑现有 `selectTieredGifts`。
- 为什么 `P×1.2` 上限安全：三档区间是 `[0, P/2) ∪ [P/2, P) ∪ [P, P×1.2)`，回填只从相邻**低**档补，永远不会用到 `≥ P×1.2` 的礼品；
- 内存恒定 ≤50 条，与总量 N 无关；**单次往返**；改动最小（基本是把"全量 query"换成"带 `$elemMatch`+sort+limit 的 query"，分档逻辑不动）；
- 依赖 `GradePrices` 多键索引；无索引则退化为带上限的扫描，仍比全量好（limit 截断了输出）。

### 方案 E：Schema 反范式化
把每个卡级的 `requiredPoints` 提升为顶层索引字段。
- 查询最优，但**触碰 POJO 层（`HJPointsMallGift` 实体）+ 同步逻辑 + 索引重建**，属于公共/底层改动，按项目规范必须先经用户明确批准。非首选。

---

## 七、推荐结论

- **当前规模若在几千以内**：现状可接受，无需动。
- **预期会到几万**：优先采用**方案 D**（改动最小、收益最大、不碰底层）。前提是确认/补建 `GradePrices.CardTypeID` 的多键索引。
- **预期几十万**：**方案 D 作为短期止血**，中期上**方案 C**（Redis 预计算）。
- **方案 B/A** 作为有索引时的备选；**方案 E** 需用户批准后才考虑。

所有 DB 侧方案的前提都是**多键索引**——这是决定"下推是否值得"的开关。

---

## 八、待确认事项

- [ ] 确认 `HJPointsMallGift` 集合上 `GradePrices` 的多键索引现状（只读查询即可），把"依赖索引"这一前提从假设变成事实。
  - 建议查询：`db.HJPointsMallGift.getIndexes()`，查看是否存在 `{MallID:1, Status:1, "GradePrices.CardTypeID":1}` 或类似索引。
