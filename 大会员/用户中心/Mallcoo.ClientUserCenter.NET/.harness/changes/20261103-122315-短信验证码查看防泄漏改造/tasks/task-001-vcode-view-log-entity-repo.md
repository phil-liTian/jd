---
task_id: "001"
name: vcode-view-log-entity-repo
priority: P0
task_type: logic
depends_on: []
parallel_with: []
---

# 查看日志实体与仓储 + 权限点 + 单条查询能力

**设计依据**：`design.md` §2.4.1（查看日志实体与仓储）、§2.4.4（SMSVCodeRepo 补充单条查询）、§2.4.7（权限点定义）

## 目标

交付数据层支撑能力：新增 `SMSVCodeViewLog` 查看日志实体与 `SMSVCodeViewLogRepo`（含按商场/操作人姓名/手机号/时间区间查询），`SMSVCodeRepo` 补 `ID+MallID` 双条件单条查询，`PermissionList` 枚举追加历史页权限点。这些是单条查看接口（任务002）与历史页（任务003）的共同前置。

## 业务边界

- `SMSVCodeViewLog` 集合名默认取类名，落 `SP_UserCenter` 库，ID 由 `MongoSequence` 自增（继承 `ClientUserBaseRepository_Mongo` 既有行为，不自定义）。
- `SMSVCodeRepo` 只追加 `GetByID`，不改动既有 `GetList`/`GetCount`/`GetFilter`（列表逻辑不动）。
- `PermissionList` 只在枚举**末尾**追加 `SMSVCodeViewLogList`，不动任何既有枚举项（权限按名称字符串校验，末尾追加不影响存量权限数据）。
- 不建索引脚本（`{MallID: 1, CreateTime: -1}` 索引由平台侧部署时操作）。

## Consumes / Produces

- Consumes：既有 `ClientUserBaseRepository_Mongo<TEntity, TKey>` 基类；既有实体 `SMSVCodeListLog` 的命名与字段风格。
- Produces：
  - `Entity.SMSVCodeViewLog`（实体，字段见骨架），供任务002 使用
  - `SMSVCodeViewLogRepo.GetList/GetCount(long mallID, string @operator, string mobile, DateTime? viewTimeStart, DateTime? viewTimeEnd, ...)`，供任务003 使用（任务002 仅用继承自基类的 `InsertAsync`）
  - `SMSVCodeRepo.GetByID(long ID, long MallID)`，供任务002 使用
  - `PermissionList.SMSVCodeViewLogList` 枚举项，供任务003 使用

## 实施

- **新增** `source/Mc.ClientUser.Shared/Mc.ClientUser.Entity/SMSVCodeViewLog.cs`：新建实体类，对应 `design.md §2.4.1`。
- **新增** `source/Mc.ClientUser.Shared/Mc.ClientUser.Repository/SMSVCodeViewLogRepo.cs`：新建仓储类，对应 `design.md §2.4.1`。
- **修改** `source/Mc.ClientUser.Shared/Mc.ClientUser.Repository/SMSVCodeRepo.cs`：在 `SMSVCodeRepo` 中追加 `GetByID` 方法，对应 `design.md §2.4.4`。
- **修改** `source/Mc.ClientUser.Shared/Mc.ClientUser.Enum/PermissionList.cs`：枚举末尾追加 `SMSVCodeViewLogList`，对应 `design.md §2.4.7`。

### 关键决策

| 场景 | 处理规则 | 不允许的行为 |
|---|---|---|
| 仓储查询的商场条件 | `GetFilter` 中 `MallID` 为必传必过滤（`Eq` 无条件加入） | 不得把 `MallID` 做成可选条件，防止无商场上下文的全量日志查询 |
| 操作人查询维度 | 按 `Operator`（姓名）精确 `Eq` 匹配，对齐展示字段 | 不得按 `OperatorID` 数字查询（评审 R2 已确认姓名口径） |
| 权限枚举追加位置 | 只追加在枚举末尾 | 不得插入中间改变既有项顺序 |

### 代码骨架

```csharp
// ===== 新增文件1: Mc.ClientUser.Entity/SMSVCodeViewLog.cs =====
using Mc.ClientUser.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mc.ClientUser.Entity
{
    /// <summary>
    /// 用户中心短信验证码单条查看日志
    /// </summary>
    [BsonIgnoreExtraElements]
    public class SMSVCodeViewLog : IAutoIncr<long>
    {
        [BsonId]
        public long ID { get; set; }
        public long MallID { get; set; }
        public long SMSVCodeID { get; set; }
        public string Mobile { get; set; }
        public long OperatorID { get; set; }
        public string Operator { get; set; }
        // 🔴 BsonDateTimeOptions Kind=Local，对齐 SMSVCodeListLog.CreateTime 既有写法
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        public SMSVCodeViewLog()
        {
            // 步骤1: 构造时默认 CreateTime = DateTime.Now，对齐 SMSVCodeListLog 构造函数风格
        }
    }
}

// ===== 新增文件2: Mc.ClientUser.Repository/SMSVCodeViewLogRepo.cs =====
using Mc.ClientUser.BaseRepository.Mongo;
using Mc.ClientUser.Entity;
using MongoDB.Driver;

namespace Mc.ClientUser.Repository
{
    public class SMSVCodeViewLogRepo : ClientUserBaseRepository_Mongo<SMSVCodeViewLog, long>
    {
        public async Task<List<SMSVCodeViewLog>> GetList(long mallID, string @operator,
            string mobile, DateTime? viewTimeStart, DateTime? viewTimeEnd,
            int pageIndex = 1, int pageSize = 0)
        {
            // 步骤1: 组装过滤条件 GetFilter(mallID, @operator, mobile, viewTimeStart, viewTimeEnd)
            // 步骤2: GetListAsync(filter, null, Sort.Descending(x => x.CreateTime), pageSize, (pageIndex-1)*pageSize)
            // 🔴 步骤3: 排序必须 CreateTime 倒序（design 2.4.6 默认按查看时间倒序）
        }

        public async Task<long> GetCount(long mallID, string @operator,
            string mobile, DateTime? viewTimeStart, DateTime? viewTimeEnd)
        {
            // 步骤1: 组装同一 GetFilter
            // 步骤2: CountAsync(filter)
        }

        private FilterDefinition<SMSVCodeViewLog> GetFilter(long mallID, string @operator,
            string mobile, DateTime? viewTimeStart, DateTime? viewTimeEnd)
        {
            // 🔴 步骤1: MallID 无条件 Eq 过滤（双层防越权的数据层一侧），不做可选
            // 步骤2: @operator 非空时 Eq(x => x.Operator, @operator) —— 姓名精确匹配
            // 步骤3: mobile 非空时 Eq(x => x.Mobile, mobile)
            // 步骤4: viewTimeStart 有值时 Gte(CreateTime)；viewTimeEnd 有值时 Lte(CreateTime)
            // 步骤5: Filter.And 合并
        }
    }
}

// ===== 修改: SMSVCodeRepo.cs 追加方法 =====
public async Task<SMSVCode> GetByID(long ID, long MallID)
{
    // 🔴 步骤1: 双条件 Filter.Eq(x => x.ID, ID) + Filter.Eq(x => x.MallID, MallID)
    //   —— 越权防护的 DB 层实现：其他商场记录查不到，返回 null
    // 步骤2: GetListAsync(filter) 后 FirstOrDefault()
    // 骨架参照: MallConfigRepo#GetByID 的 Filter.And 双条件写法
}

// ===== 修改: PermissionList.cs 枚举末尾追加 =====
/// <summary>
/// 验证码查看历史记录
/// </summary>
SMSVCodeViewLogList,
```

## 完成标志

- [ ] `SMSVCodeViewLog` 实体编译通过，字段与 design §2.4.1 一致（MallID/SMSVCodeID/Mobile/OperatorID/Operator/CreateTime）
- [ ] `SMSVCodeViewLogRepo.GetList/GetCount` 可按商场+操作人姓名+手机号+时间区间过滤，MallID 为无条件过滤项
- [ ] `SMSVCodeRepo.GetByID(ID, MallID)` 双条件实现，跨商场 ID 返回 null
- [ ] `PermissionList.SMSVCodeViewLogList` 追加在枚举末尾，solution 编译通过
- [ ] 未改动 `SMSVCodeRepo` 既有方法与既有枚举项

## 依赖

- 前置 / 可并行 / 全局依赖见变更目录根层的 `README.md`
