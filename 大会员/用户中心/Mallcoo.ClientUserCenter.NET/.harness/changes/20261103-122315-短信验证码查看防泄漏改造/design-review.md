# 技术方案评审（短信验证码查看防泄漏改造）

**结论**：核心做法与目标对齐——脱敏选择服务端置空而非前端遮挡方向正确，`CheckPermission(SMSVCodeList)` + 类级 `[MallPermission]` + `ID+MallID` 双条件三层防线经源码核验可闭合（越权两条路径均拿不到明文），权限点按名称字符串校验（`IsHasPermission` 走 `permissionName.ToString()`），枚举末尾追加不影响存量权限数据，导出删列后其余列完整，MP 站点内无其他 SMSVCode 明文出口（HostApi 的 `DownExcelBLL` 同名方法确无调用方）。存在 1 个已证实的前端链路断点（小眼睛 `data-mallid` 取值来源不成立，会直接破坏 AC-002 主流程）和 1 个待确认的历史页查询条件缺口。

## 1. 【已证实】小眼睛按钮 `data-mallid="@mallID"` 引用了视图中不存在的变量，Controller 修改也未传 mallID，明文查看主链路断开

| 项目 | 内容 |
|---|---|
| **问题** | design 2.4.5 的按钮 HTML 写 `data-mallid="@mallID"`，但 `SMSVCodeListView.cshtml` 视图上下文中不存在 `mallID` 变量；design 2.4.2 对 Controller 的修改只有置空循环，没有向该视图传 `ViewBag.mallID`。 |
| **影响** | Razor 视图按 build 时编译，`@mallID` 是未声明标识符，站点编译失败；即便当作空值渲染，POST 缺 mallID 时类级 `[MallPermission]` 直接拦截返回"请指定商场"，单条接口永远调不通——AC-002（点击查看）整体失败。 |
| **证据** | 现有 `SMSVCodeListView.cshtml` 顶部 `@{}` 块仅声明 `SMSVCodeList`（取自 `ViewBag.SMSVCodeList`），无 `mallID`；`MessageController#SMSVCodeListView` 只赋值 `ViewBag.SMSVCodeList`/`ViewBag.pager`；`MallPermissionAttribute#OnActionExecuting` 要求请求内 `mallID` 非空且大于 0，否则 `EndRequest("请指定商场")`。另外每行实体 `SMSVCode.MallID` 本身存在且等于查询商场（列表按 `Eq(MallID)` 过滤）。 |
| **建议修复** | 改用行内实体自带的 `@item.MallID`（最小改动）；或在该 Action 里补 `ViewBag.mallID = mallID` 并在视图使用。 |

<details>
<summary>查看原文：SMSVCodeListView.cshtml 顶部块 / MessageController#SMSVCodeListView / MallPermissionAttribute#OnActionExecuting / design 2.4.5</summary>

- **方案**：`#### 2.4.5 列表视图小眼睛交互` → `data-mallid="@mallID"`；`#### 2.4.2` → Controller 修改仅有置空循环。
- **源码**：`SMSVCodeListView.cshtml` 顶部 `@{}` 块、`MessageController#SMSVCodeListView`、`MallPermissionAttribute#OnActionExecuting`。

```cshtml
@* SMSVCodeListView.cshtml 现状：视图上下文只有 SMSVCodeList，没有 mallID *@
@{
    Layout = null;
    var SMSVCodeList = ViewBag.SMSVCodeList == null ? new List<SMSVCode>() : ViewBag.SMSVCodeList as List<SMSVCode>;
}
```

```csharp
// MessageController#SMSVCodeListView（现状）：只传列表与分页，未传 mallID
ViewBag.SMSVCodeList = smsvcodelist;
ViewBag.pager = pager;
return View();
```

```csharp
// MallPermissionAttribute#OnActionExecuting：请求缺 mallID 直接终止
var mallID = filterContext.HttpContext.Request.TryGetValue("mallID");
long mid = 0;
bool b = long.TryParse(mallID, out mid);
if (string.IsNullOrEmpty(mallID) || mid == 0 || !b)
{
    EndRequest(filterContext, "请指定商场", mallID, groupID);
}
```

```html
<!-- design 2.4.5 片段：@mallID 无来源 -->
<a href="javascript:void(0);" class="btn default btn-xs black js-view-vcode"
   data-id="@item.ID" data-mallid="@mallID">
```
</details>

## 2. 【待确认】历史记录页查询条件未覆盖 spec/AC-007 的「按操作人/时间范围/商场」全部维度：无商场条件输入、操作人按数字 ID 而非姓名搜索

| 项目 | 内容 |
|---|---|
| **问题** | 新页面搜索区仅「操作人 ID、手机号码、查看时间起止」，`mallID` 固定取 `Identity.MallID` 且页面无商场输入；日志实体同时存了 `OperatorID` 与 `Operator`（姓名），查询按 `Eq(OperatorID)`。 |
| **影响** | 若产品预期管理员做跨商场审计或按操作人姓名检索，上线后只能审计当前商场、只能先查到数字 ID 再搜；AC-007 的「商场」条件退化为固定隐式过滤。尚不能认定为已发生的缺陷。 |
| **证据** | design 2.4.6 视图描述"搜索区（操作人 ID、手机号码、查看时间起止）"，Controller `SMSVCodeViewLogListView` 缺省 `mallID = Identity.MallID`；`SMSVCodeViewLogRepo#GetFilter` 为 `Eq(x => x.OperatorID, ...)`。spec AC-007/场景 3 均写"按操作人/时间范围/商场等条件查询"，展示字段为 `Operator` 姓名。 |
| **建议修复** | 与产品确认审计口径：仅需当前商场审计则维持现状并在 design 记录决策；需跨商场/按姓名则补商场选择输入与 `Eq(x => x.Operator, name)` 精确姓名条件。 |

<details>
<summary>查看依据：design 2.4.6 Controller 片段 / SMSVCodeViewLogRepo#GetFilter / spec AC-007</summary>

- **已知依据**：design `#### 2.4.6 查看历史记录页面` 与 `#### 2.4.1 查看日志实体与仓储`；spec `## 3. 验收标准` AC-007。
- **未验证部分**：产品对历史页审计口径（是否跨商场、按姓名检索）尚未确认。

```csharp
// design 2.4.6：mallID 固定回落 Identity.MallID
public async Task<ActionResult> SMSVCodeViewLogListView(long? mallID, long? operatorID,
    string mobile, DateTime? viewTimeStart, DateTime? viewTimeEnd, ...)
{
    if (!mallID.HasValue)
    {
        mallID = Identity.MallID;
    }
    var logList = await smsVCodeViewLogRepo.GetList(mallID, operatorID, mobile, ...);
```

```csharp
// design 2.4.1：操作人按 ID 精确匹配，姓名字段仅存储不参与查询
if (operatorID.HasValue)
{
    filterList.Add(Filter.Eq(x => x.OperatorID, operatorID.Value));
}
```

```text
spec AC-007：按操作人/时间范围/商场等条件查询 → 查询结果与条件匹配，分页正常
spec 场景3：按时间/操作人/商场等条件查询查看日志
```
</details>

**已核验无问题的要点**（不列问题，仅说明核验结论）：列表脱敏在视图层真实消除明文——`SMSVCodeListView.cshtml` 中 `@item.Content`、`@(item.VCode)` 两处渲染随视图改造被小眼睛单元格替换，配合实体置空后 HTML 片段响应不含明文；AC-004 两条越权路径均闭合（传他商场记录 ID + 自己的 mallID → 双条件查不到返回 JsonError；传他商场 mallID → `MallPermission` 走 `CheckCurrentUserHasMallPermission` 拦截，ajax 下返回 `success:false` JSON）；权限校验按枚举名传字符串给 `AuthAPIClient.HavePermission`，`PermissionList` 末尾追加 `SMSVCodeViewLogList` 不影响存量权限；`DownExcelBLL#GetSMSVcodeHistoryDataTable` 删两列及对应赋值后其余列（编号/手机号码/发送结果/短信类型/发送时间）逻辑独立完整，HostApi 项目同名方法无调用方（与 design 陈述一致）；`Pager#GetJumperForAjax` 生成的 `onclick="jsFunc({0})"` 与 `window.searchData` 暴露模式及 `$(document).on` 事件委托在 `#list` innerHTML 局部刷新场景下均可行，`icon-eye-open`/`icon-eye-close` 在 `mmall/bootstrap.css` 有定义且有 `OcrBatchTestListView` 先例；MP 站点内 `SMSVCodeRepo` 唯一消费方即 `MessageController`（Service 层两处属发送/校验链路，spec 明确不动）；留痕降级策略（日志写失败不阻断明文）已获 spec 规则明示许可；一次性点击同时揭示内容与验证码为 spec 已登记 assumption，design 遵循。

**验证边界**：本轮完成静态核验——通读 spec.md 与 design.md，完整读取 MessageController、SMSVCodeListView/SMSVCodeList 视图、smsvcodelist.js、SMSVCodeRepo/SMSVCodeListLogRepo、SMSVCode/SMSVCodeListLog 实体、MallPermission/CheckPermission 过滤器，并部分读取 CheckLoginUtil、DownExcelBLL、Pager、BaseController、ClientUserBaseRepository_Mongo，grep 核验了权限按名称校验、导出方法调用方、SMSVCode 全仓消费方、眼图标先例；未执行编译、运行或浏览器验证，未修改任何被评审产物。

**版本适用性**：结论仅对应本次核验版本。相关内容变化后，受影响结论应标为"待重新核验"，确认后再沿用；定位标识和指纹不会自动重定位或重新评审。

<!-- review-metadata: 仅供版本追溯，不展示为评审正文。
review_protocol: core_findings_v1
review_mode: detailed
review_scope: current_design_core_flow_and_direct_source
result: REVIEWED
reviewed_artifacts:
  - artifact: design.md
    sha256: "d2cb6b9919c24f16f94ed91904de20c77f23ce45b924e1b44cc32fb284608160"
  - artifact: spec.md
    sha256: "8bd5622b93d314f544bfc9584f1e4cfaf1723a0ab02ceb78712418271ed256cf"
review_basis:
  - symbol: "Mc.ClientUser.MP.WebSite.Controllers.MessageController"
    sha256: "a7e33be6d3c07c54c8fae645aa1edd77474d223de778739906832b4d3a91b07c"
  - symbol: "MessageController.SMSVCodeListView.cshtml (Razor view)"
    sha256: "69a1d59127a89f4d96a51c734984ba0c91891d150c1af60af048110c613aaf75"
  - symbol: "Mc.ClientUser.MP.WebSite.Views.Message.SMSVCodeList.cshtml"
    sha256: "4594f6a21c7ff9963b1d1429be1463f32003f4d4dfe4d4d2b17b916c78ac9185"
  - symbol: "MessageController smsvcodelist.js"
    sha256: "469567e596394e3db6d12ec9852710c2452ea7b82fc7a7b51fe3e0b030191630"
  - symbol: "Mc.ClientUser.Repository.SMSVCodeRepo"
    sha256: "1773ee93655ac6996b3a3f88f3eb8419b9c80ef180e81af274ea81b51cdceaef"
  - symbol: "Mc.ClientUser.Entity.SMSVCode"
    sha256: "d7d706715e2acdfdd7d38da7df67a5461658497dd4ade08264b312536050815d"
  - symbol: "Mc.ClientUser.Enum.PermissionList"
    sha256: "053acb6d2e1c17c8c4ec9901d11d76c2419a7eae381637d004bec616f6aba88a"
  - symbol: "DownExcelBLL.GetSMSVcodeHistoryDataTable"
    sha256: "313a062352e26d7884f0b7a4b5b0709c419fa2ec04e26e2706bf4ccbb10d8346"
  - symbol: "MallPermissionAttribute"
    sha256: "071319a83ca0a864d0d813eb94e918fd5c269fb211607d11195868c86ccced8d"
  - symbol: "CheckLoginUtil"
    sha256: "4e87b0dad766109b9717038fcc3740e0fb28351302b1d7b74bd9fd4976efba18"
  - rule: plan_review_detailed_review
    sha256: "2024239fe10d1f5e9410f82bc26d56433df94aa466d0fdf953b073c6a5b0eed0"
  - rule: plan_review_design_rubric
    sha256: "334b46b116451ac20020f7784a80d10fc99505b87bc2067a12aa4859b11fd950"
  - rule: plan_review_report_format
    sha256: "e7fc8b8e0104ebf232b939badff1ca2cf672de969112c4cb0931144eae51361c"
budget_used: 10 code files read, 12 code searches (shared with review agent)
finding_dispositions:
  - finding: 1
    disposition: 用户已授权修改，已整改进 design.md v2（Action 补 ViewBag.mallID = mallID，视图改用 @ViewBag.mallID）
  - finding: 2
    disposition: 用户已确认口径并授权修改，已整改进 design.md v2（操作人按姓名精确查询；mallID 必传取 URL 参数不回落，MallPermission + Eq(MallID) 双层防越权）
-->
