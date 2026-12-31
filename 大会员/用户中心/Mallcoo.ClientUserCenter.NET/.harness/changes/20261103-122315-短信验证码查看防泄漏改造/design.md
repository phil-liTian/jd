---
change_id: 20261103-122315-短信验证码查看防泄漏改造
mode: full
profile: react16-hibo
status: confirmed
version: 2
upstream:
  - spec.md@1
---

# 技术方案设计：短信验证码查看防泄漏改造

> **方案主旨**：通过"列表脱敏 + 小眼睛单条查看 + 查看留痕 + 查看历史页 + 导出脱敏"五点闭环，把 MP 后台短信验证码的明文可见面收敛到单条、可审计的粒度。
> **关键决策速览**：脱敏采用服务端剔除字段而非前端遮挡（D1）；单条查看权限沿用 `SMSVCodeList` 权限点 + mallID 归属双重校验（D2）。

**日期**：2026-11-03

## 1. 方案概述

### 1.1 业务目标

MP 后台「短信明细列表」（`/Message/SMSVCodeList`）当前把短信内容与验证码明文直接下发给前端（列表接口 + Excel 导出两个口子），有该页面权限的运营人员翻列表即可批量获取验证码。本次改造：

- 列表接口与导出文件不再包含 `Content`、`VCode` 明文。
- 列表页"短信内容"与"验证码"两列默认显示小眼睛图标，点击后单独调接口取该条明文，原位展示。
- 每次单条查看落一条 MongoDB 查看日志（谁、何时、看了哪条、哪个商场）。
- 新增"验证码查看历史记录"页面按条件审计查看日志。

### 1.2 实现方案

1. **列表脱敏**：`SMSVCodeListView` 返回实体集合前将每条 `Content`、`VCode` 置空，视图两列改渲染小眼睛图标；分页、搜索、既有列表查询日志（`SMSVCodeListLog`）逻辑不动。
2. **单条查看接口**：`MessageController` 新增 `GetSMSVCodeDetail`，沿用 `SMSVCodeList` 权限点 + mallID 归属过滤（`ID + MallID` 双条件查库，越权返回无数据），返回该条 `Content`/`VCode`。
3. **查看留痕**：新增实体 `SMSVCodeViewLog` 与 Repo，单条查看成功后插入一条日志；日志写入 try-catch 降级，失败不阻断明文返回（记日志供排查）。
4. **历史记录页**：复用项目 List + ListView 双视图与 Revealing Module JS 模式，新增 `SMSVCodeViewLogList`/`SMSVCodeViewLogListView` 页面与配套 JS，按操作人/手机号/时间/商场查询，新增权限点 `SMSVCodeViewLogList`。
5. **导出脱敏**：`GetSMSVcodeHistoryDataTable` 删除"短信内容""验证码"两列，其余列保留。

### 1.3 关键设计决策

| # | 决策 | 为什么这么定 | 被否方案 / 代价 |
|---|---|---|---|
| D1 | 脱敏在服务端完成：列表接口直接把 `Content`、`VCode` 置空/剔除，明文只在单条查看接口出现 | 目标是防泄漏：若仅在视图层遮挡（CSS/JS 隐藏），抓包列表接口仍能拿全量明文，等于没改 | 前端遮挡方案零后端改动但完全不满足安全目标，直接否决 |
| D2 | 单条查看沿用 `SMSVCodeList` 权限点，不新增独立权限；越权防护靠 `ID + MallID` 双条件查库 | spec 已确认沿用（拆分权限点待产品定）；DB 层双条件使"传别的商场记录 ID"查不到数据，天然满足 AC-004，不依赖应用层前置校验 | 新增独立权限点需平台侧同步配置菜单/权限才能用，会阻塞上线且留痕页已单独设权限点覆盖审计面 |

### 1.4 假设与模糊点

| 类型 | 内容 | 不成立 / 待澄清的后果 | 处置 |
|---|---|---|---|
| 假设 | 列表脱敏采用"实体字段置空"而非投影查询：`GetList` 返回完整实体，Controller 渲染前置空 `Content`、`VCode` | 不影响正确性（等价）；若未来要求 DB 层不出明文，需改 Repo 投影 | 实现时按置空做，改动最小、不触碰共享 Repo |
| 模糊点 | 历史记录页面的菜单挂载位置与权限点是否默认对所有管理员开放（spec open 项） | 不影响开发；影响上线配置步骤 | 上线前由产品/运营在权限平台配置菜单时确认；代码按平台级独立权限点实现 |
| 模糊点 | 同一记录重复点击是否加频控（spec open 项） | 不加频控则日志量可能偏大，但每次明文下发留痕正是审计目标 | 默认不加频控（spec 已定默认口径），如需再补 |
| 已确认 | 历史页查询口径（评审 R2）：支持手机号、时间区间、操作人姓名；`mallID` 取 URL 参数不回落，靠 `[MallPermission]` + `Eq(MallID)` 双层防越权 | — | 已落实进 2.4.1 / 2.4.6 |

## 2. 架构设计与实现

### 2.1 架构设计

本次全部改动收敛在 MP 后台站点的 MVC 层与既有数据访问层，不触碰短信发送/校验链路，不改动 user.api。

```mermaid
flowchart TB
    subgraph MP站点[Mc.ClientUser.MP.WebSite]
        List[短信明细列表页] -->|修改| ListCtrl[MessageController 列表/导出]
        List -->|修改| ListView[SMSVCodeListView 视图]
        Eye[小眼睛交互 smsvcodelist.js] -->|修改| Detail[GetSMSVCodeDetail 单条查看 - 新增]
        Detail --> ViewLog[查看日志写入 - 新增]
        LogList[查看历史记录页 - 新增] --> LogListView[历史列表视图 - 新增]
        LogList --> LogJS[历史页 JS - 新增]
    end
    subgraph 数据层[既有数据层 复用不变]
        ListCtrl --> VCodeRepo[SMSVCodeRepo]
        Detail --> VCodeRepo
        ViewLog --> ViewLogRepo[SMSVCodeViewLogRepo - 新增]
        LogListView --> ViewLogRepo
        ListCtrl --> ListLogRepo[SMSVCodeListLogRepo 既有查询日志 不动]
    end
    Detail -.->|权限| Perm[CheckPermission SMSVCodeList + MallPermission 复用]
```

### 2.2 核心流程

单条查看流程（输入：验证码记录 ID + 当前登录态；输出：该条明文或无数据；边界：越权查不到、留痕失败不阻断）：

```mermaid
sequenceDiagram
    participant U as 运营人员
    participant JS as 列表页JS
    participant C as MessageController#GetSMSVCodeDetail
    participant R as SMSVCodeRepo
    participant L as SMSVCodeViewLogRepo

    U->>JS: 点击某行小眼睛
    JS->>C: POST GetSMSVCodeDetail(id, mallID)
    Note over C: CheckPermission(SMSVCodeList) + MallPermission 过滤器先行
    C->>R: GetByID(ID, MallID) 双条件
    alt 未命中（含越权ID）
        R-->>C: null
        C-->>JS: JsonError("没有找到该记录")
    else 命中
        R-->>C: SMSVCode 明文
        C->>L: InsertAsync 查看日志
        Note over C,L: 日志写入 try-catch，失败仅记日志不抛出
        C-->>JS: JsonSuccess(data: Content/VCode)
        JS->>JS: 该行原位展示明文，图标切为 icon-eye-close
    end
```

### 2.3 接口设计

本次新增 1 个内部 HTTP 接口、1 个新页面路由，契约简单，不拆 `api.md`。

**GetSMSVCodeDetail（单条查看接口，计划新增）**

**实现位置**：[`MessageController#GetSMSVCodeDetail`](/Users/qubo16/.superset/worktrees/source/bittersweet-research/source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite/Controllers/MessageController.cs)（计划新增）。

```csharp
/// <summary>
/// 查询单条短信验证码明文（每次调用落查看日志）
/// </summary>
[HttpPost]
[CheckPermission(PermissionList.SMSVCodeList)]
public async Task<JsonResult> GetSMSVCodeDetail(long id, long? mallID)
```

**请求参数**（表单字段，沿用站点既有 POST 表单风格）：

| 字段 | 类型 | 必填 | 说明 / 对齐先 |
|---|---|---|---|
| `id` | long | 是 | 验证码记录 ID（列表行 `SMSVCode.ID`） |
| `mallID` | long? | 是 | 所属商场；缺省取 `Identity.MallID`，对齐 [`SMSVCodeListView`](/Users/qubo16/.superset/worktrees/source/bittersweet-research/source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite/Controllers/MessageController.cs) 现有参数处理 |

**响应**：`BaseController.JsonSuccess`/`JsonError` 既有约定（`success`/`msg`/`data`，PascalCase 随 MVC 默认序列化，前端按 `res.data.XXX` 读取）：

| 字段 | 类型 | 说明 |
|---|---|---|
| `success` | bool | 成功与否 |
| `msg` | string | 提示信息 |
| `data.Content` | string | 短信内容明文 |
| `data.VCode` | string | 验证码明文 |

**历史记录页面路由（计划新增，同 Controller）**：

| 路由 | 权限 | 说明 |
|---|---|---|
| `GET /Message/SMSVCodeViewLogList` | `PermissionList.SMSVCodeViewLogList`（新增权限点） | 历史记录主页面 |
| `POST /Message/SMSVCodeViewLogListView` | 同上 | 列表分页局部视图，`jsFunc` 跳页回调对齐既有 `Pager.GetJumperForAjax` 模式 |

### 2.4 实现设计

#### 2.4.1 查看日志实体与仓储（计划新增）

**实现位置**：[`SMSVCodeViewLog`](/Users/qubo16/.superset/worktrees/source/bittersweet-research/source/Mc.ClientUser.Shared/Mc.ClientUser.Entity/SMSVCodeViewLog.cs)（计划新增，命名与字段风格对齐既有 [`SMSVCodeListLog`](/Users/qubo16/.superset/worktrees/source/bittersweet-research/source/Mc.ClientUser.Shared/Mc.ClientUser.Entity/SMSVCodeListLog.cs)）。

**实体**：`IAutoIncr<long>` + `[BsonIgnoreExtraElements]`，集合名默认取类名（`SMSVCodeViewLog`），落 `SP_UserCenter` 库，ID 由 `MongoSequence` 自增（继承自 `ClientUserBaseRepository_Mongo` 的既有行为）。

```csharp
/// <summary>
/// 用户中心短信验证码单条查看日志
/// </summary>
[BsonIgnoreExtraElements]
public class SMSVCodeViewLog : IAutoIncr<long>
{
    /// <summary>
    /// 编号
    /// </summary>
    [BsonId]
    public long ID { get; set; }
    /// <summary>
    /// 商场id
    /// </summary>
    public long MallID { get; set; }
    /// <summary>
    /// 被查看的短信验证码记录id
    /// </summary>
    public long SMSVCodeID { get; set; }
    /// <summary>
    /// 被查看记录的手机号码
    /// </summary>
    public string Mobile { get; set; }
    /// <summary>
    /// 操作人ID
    /// </summary>
    public long OperatorID { get; set; }
    /// <summary>
    /// 操作人
    /// </summary>
    public string Operator { get; set; }
    /// <summary>
    /// 创建时间
    /// </summary>
    [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
    public DateTime CreateTime { get; set; }

    public SMSVCodeViewLog()
    {
        CreateTime = DateTime.Now;
    }
}
```

**仓储**：[`SMSVCodeViewLogRepo`](/Users/qubo16/.superset/worktrees/source/bittersweet-research/source/Mc.ClientUser.Shared/Mc.ClientUser.Repository/SMSVCodeViewLogRepo.cs)（计划新增，骨架对齐 [`SMSVCodeListLogRepo`](/Users/qubo16/.superset/worktrees/source/bittersweet-research/source/Mc.ClientUser.Shared/Mc.ClientUser.Repository/SMSVCodeListLogRepo.cs)，基类同 `ClientUserBaseRepository_Mongo`），提供列表页查询（操作人按姓名精确匹配，对齐展示字段 `Operator`；商场条件必传，见 2.4.6 越权边界）：

```csharp
/// <summary>
/// SMS验证码查看日志
/// </summary>
public class SMSVCodeViewLogRepo : ClientUserBaseRepository_Mongo<SMSVCodeViewLog, long>
{
    /// <summary>
    /// 查看日志列表（pager）
    /// </summary>
    public async Task<List<SMSVCodeViewLog>> GetList(long mallID, string @operator,
        string mobile, DateTime? viewTimeStart, DateTime? viewTimeEnd,
        int pageIndex = 1, int pageSize = 0)
    {
        var filter = GetFilter(mallID, @operator, mobile, viewTimeStart, viewTimeEnd);
        var list = await GetListAsync(filter, null,
            Sort.Descending(x => x.CreateTime), pageSize, (pageIndex - 1) * pageSize);
        return list;
    }

    /// <summary>
    /// 查看日志列表Count
    /// </summary>
    public async Task<long> GetCount(long mallID, string @operator,
        string mobile, DateTime? viewTimeStart, DateTime? viewTimeEnd)
    {
        var filter = GetFilter(mallID, @operator, mobile, viewTimeStart, viewTimeEnd);
        return await CountAsync(filter);
    }

    private FilterDefinition<SMSVCodeViewLog> GetFilter(long mallID, string @operator,
        string mobile, DateTime? viewTimeStart, DateTime? viewTimeEnd)
    {
        List<FilterDefinition<SMSVCodeViewLog>> filterList = new List<FilterDefinition<SMSVCodeViewLog>>();
        // 商场必传：双层防越权（MallPermission 过滤器 + 数据过滤）
        filterList.Add(Filter.Eq(x => x.MallID, mallID));
        if (!string.IsNullOrEmpty(@operator))
        {
            filterList.Add(Filter.Eq(x => x.Operator, @operator));
        }
        if (!string.IsNullOrEmpty(mobile))
        {
            filterList.Add(Filter.Eq(x => x.Mobile, mobile));
        }
        if (viewTimeStart.HasValue)
        {
            filterList.Add(Filter.Gte(x => x.CreateTime, viewTimeStart.Value));
        }
        if (viewTimeEnd.HasValue)
        {
            filterList.Add(Filter.Lte(x => x.CreateTime, viewTimeEnd.Value));
        }
        return Filter.And(filterList);
    }
}
```

**查询与索引**：时间范围查询走 `CreateTime` 升序扫描，部署时对集合建 `{MallID: 1, CreateTime: -1}` 索引（平台侧操作，代码不含建索引脚本，对齐项目"索引 DBA/平台侧配置"惯例）。

#### 2.4.2 列表接口与导出脱敏

**实现位置**：[`MessageController#SMSVCodeListView`](/Users/qubo16/.superset/worktrees/source/bittersweet-research/source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite/Controllers/MessageController.cs)（修改）。

列表查询后、`ViewBag` 赋值前，把两个明文字段置空再交给视图（`GetList` 返回的是 `SMSVCode` 实体集合，置空即从响应中消失——`Content` 为 null 时视图不渲染明文，`VCode` 同理）：

```csharp
var smsvcodelist = await smsVCodeRepo.GetList(mallID, mobile, expTimeStart, expTimeEnd, pageIndex, pageSize);
long count = await smsVCodeRepo.GetCount(mallID, mobile, expTimeStart, expTimeEnd);

// 脱敏：列表不返回短信内容与验证码明文
if (smsvcodelist != null)
{
    foreach (var item in smsvcodelist)
    {
        item.Content = null;
        item.VCode = null;
    }
}

// 小眼睛按钮 data-mallid 的取值来源
ViewBag.mallID = mallID;
```

**导出脱敏**：[`DownExcelBLL#GetSMSVcodeHistoryDataTable`](/Users/qubo16/.superset/worktrees/source/bittersweet-research/source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite/Util/DownExcelBLL.cs)（修改），删除 `table.Columns.Add("短信内容", ...)`、`table.Columns.Add("验证码", ...)` 两行及循环内对应 `row[...] = gc.Content`、`row[...] = gc.VCode` 赋值，其余列不动。HostApi 项目的同名 `DownExcelBLL` 中该方法无任何调用方（已核实），不改动，避免无谓扩散。

#### 2.4.3 单条查看接口与查看日志写入

**实现位置**：[`MessageController#GetSMSVCodeDetail`](/Users/qubo16/.superset/worktrees/source/bittersweet-research/source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite/Controllers/MessageController.cs)（计划新增，同 Controller 追加）。

**实现方式**：越权防护套用 [`MallConfigRepo#GetByID`](/Users/qubo16/.superset/worktrees/source/bittersweet-research/source/Mc.ClientUser.Shared/Mc.ClientUser.Repository/MallBase/MallConfigRepo.cs) 的 `ID + MallID` 双条件骨架（在 `SMSVCodeRepo` 上新增 `GetByID`，见 2.4.4）；响应套用 `BaseController.JsonSuccess/JsonError` 既有约定。

```csharp
/// <summary>
/// 查询单条短信验证码明文（每次调用落查看日志）
/// </summary>
[HttpPost]
[CheckPermission(PermissionList.SMSVCodeList)]
public async Task<JsonResult> GetSMSVCodeDetail(long id, long? mallID)
{
    if (!mallID.HasValue)
    {
        mallID = Identity.MallID;
    }
    // ID+MallID 双条件：其他商场的记录查不到，天然防越权
    var smsVCode = await smsVCodeRepo.GetByID(id, mallID.Value);
    if (smsVCode == null)
    {
        return JsonError("没有找到该短信记录!");
    }

    // 留痕：日志写入失败不阻断明文返回，降级为错误日志
    try
    {
        await smsVCodeViewLogRepo.InsertAsync(new Entity.SMSVCodeViewLog()
        {
            MallID = mallID.Value,
            SMSVCodeID = smsVCode.ID,
            Mobile = smsVCode.Mobile,
            OperatorID = Identity.CMSUser.ID,
            Operator = Identity.CMSUser.Name
        });
    }
    catch (Exception ex)
    {
        // 查看日志写入失败：使用与项目既有异常处理一致的记录方式，不影响本次明文下发
    }

    return JsonSuccess("查询成功!", new { smsVCode.Content, smsVCode.VCode });
}
```

**补充说明**：

- 权限：`[CheckPermission(PermissionList.SMSVCodeList)]` + 类上既有 `[MallPermission]`（校验当前用户对 `mallID` 的商场权限）+ `[CheckLogin]`（BaseController 类级）三层既有过滤器全生效，无新增过滤器。
- Controller 需同步补一个字段：`SMSVCodeViewLogRepo smsVCodeViewLogRepo = MongoDB.Repository.RepositoryContainer.Resolve<SMSVCodeViewLogRepo>();`（对齐该类顶部既有 `smsVCodeListLogRepo` 的解析方式）。
- `catch` 内落地为项目既有的异常日志记录方式（编码阶段按 `MessageController` 同类 catch 的实际写法对齐），不在设计中虚构方法名。
- 异步操作直接 `await`，与同 Controller `SMSVCodeListView` 风格一致。

#### 2.4.4 SMSVCodeRepo 补充单条查询

**实现位置**：[`SMSVCodeRepo#GetByID`](/Users/qubo16/.superset/worktrees/source/bittersweet-research/source/Mc.ClientUser.Shared/Mc.ClientUser.Repository/SMSVCodeRepo.cs)（修改，追加方法）。

**实现方式**：套用 `MallConfigRepo#GetByID` 的 `Filter.And` 双条件骨架。

```csharp
/// <summary>
/// 按ID+商场获取单条短信验证码
/// </summary>
public async Task<SMSVCode> GetByID(long ID, long MallID)
{
    List<FilterDefinition<SMSVCode>> filterList = new List<FilterDefinition<SMSVCode>>();
    filterList.Add(Filter.Eq(x => x.ID, ID));
    filterList.Add(Filter.Eq(x => x.MallID, MallID));
    var filter = Filter.And(filterList);
    var list = await GetListAsync(filter);
    return list.FirstOrDefault();
}
```

#### 2.4.5 列表视图小眼睛交互

**实现位置**：[`SMSVCodeListView.cshtml`](/Users/qubo16/.superset/worktrees/source/bittersweet-research/source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite/Views/Message/SMSVCodeListView.cshtml)（修改）。

"短信内容"与"验证码"两列合并为一个展示单元（spec assumption：一次点击同时揭示两列，共用一条日志），默认渲染小眼睛，点击后调单条接口并原位替换为明文。`mallID` 取自 `ViewBag.mallID`（由 `SMSVCodeListView` Action 赋值，见 2.4.2，评审修复项 R1）：

```html
<td colspan="2" style="text-align: center;">
    <a href="javascript:void(0);" class="btn default btn-xs black js-view-vcode"
       data-id="@item.ID" data-mallid="@ViewBag.mallID">
        <i class="icon-eye-open"></i>
    </a>
    <span class="js-vcode-detail" style="display:none;"></span>
</td>
```

表头由 7 列改为 6 列（原"短信内容"与"验证码"两个 `<th>` 合并为一个"短信内容/验证码"）。

**前端交互**：[`smsvcodelist.js`](/Users/qubo16/.superset/worktrees/source/bittersweet-research/source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite/wwwroot/assets/scripts/message/smsvcodelist.js)（修改），在 Revealing Module 内追加：

```javascript
//小眼睛查看单条验证码
var handleViewVCode = function () {
    $(document).on('click', '.js-view-vcode', function () {
        var $btn = $(this);
        var $detail = $btn.siblings('.js-vcode-detail');
        if ($detail.is(':visible')) {
            return false;
        }
        $.ajax({
            type: "POST",
            data: "id=" + $btn.data('id') + "&mallID=" + $btn.data('mallid'),
            url: "/Message/GetSMSVCodeDetail?groupID=" + App.getQueryStringByName('groupID'),
            success: function (res) {
                if (res != null && res.success == true) {
                    $detail.text('内容:' + res.data.Content + ' 验证码:' + res.data.VCode);
                    $detail.show();
                    $btn.find('i').attr('class', 'icon-eye-close');
                } else {
                    $('#modal_tip_body').html(res && res.msg ? res.msg : '查询失败，请重试!');
                    $('#modal_tip').modal('show');
                    setTimeout(function () {
                        $('#modal_tip').modal('hide');
                    }, 2000);
                }
            },
            error: function () {
                $('#modal_tip_body').html('查询失败，请重试!');
                $('#modal_tip').modal('show');
                setTimeout(function () {
                    $('#modal_tip').modal('hide');
                }, 2000);
            }
        });
        return false;
    });
};
```

`init` 中调用 `handleViewVCode()`；列表为 ajax 局部刷新（`#list` innerHTML 替换），故用 `$(document).on` 事件委托绑定。图标用项目自带 sprite：`icon-eye-open` / `icon-eye-close`（`bootstrap.css` 既有定义，`OcrBatchTestListView` 页面已有同款用法先例）。

#### 2.4.6 查看历史记录页面

**实现位置**：均计划新增，三件套对齐 `.joycode/rules/mp-development.md` 的 List + ListView + JS 模式。

**查询条件**（评审修复项 R2，已按确认口径调整）：搜索区支持「手机号码、查看时间起止、操作人（姓名，精确匹配）」三个维度；不提供商场输入框，`mallID` 默认取当前访问 URL 上的 `mallID` 参数（页面链接由菜单/入口携带，与全站 `MallPermission` 过滤器读取同一来源），Action 内不再回落 `Identity.MallID` 兜底——缺省时由 `[MallPermission]` 拦截返回"请指定商场"，防止无商场上下文的模糊查询。

- 视图：[`SMSVCodeViewLogList.cshtml`](/Users/qubo16/.superset/worktrees/source/bittersweet-research/source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite/Views/Message/SMSVCodeViewLogList.cshtml)（计划新增）— 搜索区（手机号码、操作人姓名、查看时间起止）+ `#list` 容器 + `Window.appInit` 引导，骨架抄 [`SMSVCodeList.cshtml`](/Users/qubo16/.superset/worktrees/source/bittersweet-research/source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite/Views/Message/SMSVCodeList.cshtml)；隐藏域 `MallID` 取 URL 参数（`Context.Request.Query["mallID"]`），供 JS 回传。
- 视图：[`SMSVCodeViewLogListView.cshtml`](/Users/qubo16/.superset/worktrees/source/bittersweet-research/source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite/Views/Message/SMSVCodeViewLogListView.cshtml)（计划新增）— `Layout = null` 局部视图，表格列：编号、商场ID、操作人、被查看记录编号、被查看手机号码、查看时间；空态"暂无数据"；分页 `@Html.Raw(ViewBag.pager)`，结构抄 [`SMSVCodeListView.cshtml`](/Users/qubo16/.superset/worktrees/source/bittersweet-research/source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite/Views/Message/SMSVCodeListView.cshtml)。

**Controller 动作**（追加进 [`MessageController`](/Users/qubo16/.superset/worktrees/source/bittersweet-research/source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite/Controllers/MessageController.cs)，模式与 `SMSVCodeList`/`SMSVCodeListView` 完全对齐）。越权边界：`mallID` 为必传参数且不回落——`[MallPermission]`（类级）校验当前用户对该 `mallID` 的商场权限（内部用户或 `MallIDList` 包含），非本商场用户的请求直接被拦截，列表查询本身再按 `Eq(MallID)` 过滤，双层防越权：

```csharp
/// <summary>
/// 验证码查看历史记录
/// </summary>
[CheckPermission(PermissionList.SMSVCodeViewLogList)]
public ActionResult SMSVCodeViewLogList()
{
    return this.View();
}

/// <summary>
/// 验证码查看历史记录列表
/// </summary>
[CheckPermission(PermissionList.SMSVCodeViewLogList)]
public async Task<ActionResult> SMSVCodeViewLogListView(long mallID, string @operator,
    string mobile, DateTime? viewTimeStart, DateTime? viewTimeEnd,
    string jsFunc, int pageIndex = 1, int pageSize = 20)
{
    // mallID 必传：缺省时类级 [MallPermission] 已拦截"请指定商场"，不回落 Identity.MallID
    var logList = await smsVCodeViewLogRepo.GetList(mallID, @operator, mobile,
        viewTimeStart, viewTimeEnd, pageIndex, pageSize);
    long count = await smsVCodeViewLogRepo.GetCount(mallID, @operator, mobile,
        viewTimeStart, viewTimeEnd);
    var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");

    ViewBag.LogList = logList;
    ViewBag.pager = pager;
    return View();
}
```

**前端 JS**：[`smsvcodelist_log.js`](/Users/qubo16/.superset/worktrees/source/bittersweet-research/source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite/wwwroot/assets/scripts/message/smsvcodelist_log.js)（计划新增，`searchData` 骨架照抄 [`smsvcodelist.js`](/Users/qubo16/.superset/worktrees/source/bittersweet-research/source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite/wwwroot/assets/scripts/message/smsvcodelist.js)，`url` 换成 `/Message/SMSVCodeViewLogListView`，搜索字段换成 `Operator`（姓名）/`mobile`/`viewTimeStart`/`viewTimeEnd`，mallID 取隐藏域 `#MallID` 的值回传，`window.searchData = searchData` 暴露分页回调）。

#### 2.4.7 权限点定义

**实现位置**：[`PermissionList`](/Users/qubo16/.superset/worktrees/source/bittersweet-research/source/Mc.ClientUser.Shared/Mc.ClientUser.Enum/PermissionList.cs)（修改，枚举末尾追加）。

```csharp
/// <summary>
/// 验证码查看历史记录
/// </summary>
SMSVCodeViewLogList,
```

菜单入口链接（平台侧配置菜单时指向 `/Message/SMSVCodeViewLogList`）；上线后需在权限平台将新权限点配置给相应角色，配置前页面不可访问——这是预期行为（AC-008）。

### 2.5 其他设计

- **数据与索引**：新集合 `SMSVCodeViewLog` 无历史数据迁移；既有集合 `SMSVCode`、`SMSVCodeListLog` 结构不变。部署时平台侧为新集合建 `{MallID: 1, CreateTime: -1}` 索引。
- **异常与失败处理**：

| 场景 | 触发条件 | 处理策略 | 兜底 |
|---|---|---|---|
| 查看日志写入失败 | Mongo 插入异常 | catch 后记错误日志，继续返回明文 | 错误日志供事后排查；不牺牲可用性 |
| 单条查询无数据/越权 | `ID+MallID` 未命中 | 返回 `JsonError`，不下发明文 | 无 |
| 无权限访问接口 | `CheckPermission`/`MallPermission` 拦截 | 既有过滤器返回无权限响应 | 无 |

- **兼容与回滚**：列表脱敏对前端无破坏（视图同步改）；单条查看是纯新增接口；历史页面纯新增。回滚方式为整包回退发布，无数据结构变更需回滚。老浏览器打开旧缓存 JS 的极端场景下小眼睛点击 404，刷新页面即恢复。
- **技术风险**：`PermissionList` 枚举追加字段后，`Mc.ClientUser.Enum` 包（项目自研共享包，随 solution 一起编译）被多个站点引用（`user.mp`、HostApi 等），整体编译发布时 HostApi/WebSite 需同步发版（既有例行流程，非本次新增风险）。

