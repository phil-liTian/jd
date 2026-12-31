---
task_id: "002"
name: vcode-detail-api-and-list-masking
priority: P0
task_type: logic
depends_on: ["001"]
parallel_with: ["003"]
---

# 单条查看接口 + 列表/导出脱敏 + 小眼睛前端交互

**设计依据**：`design.md` §2.4.2（列表接口与导出脱敏）、§2.4.3（单条查看接口与查看日志写入）、§2.4.5（列表视图小眼睛交互）

## 目标

交付核心防泄漏能力：列表接口与 Excel 导出不再返回 `Content`/`VCode` 明文；新增 `GetSMSVCodeDetail` 单条查看接口（权限校验 + 双条件查库 + 落查看日志）；列表页两列改为小眼睛图标，点击后原位揭示单条明文。完成后"列表脱敏 + 单条点击查看 + 留痕"主链路可用（spec AC-001~005、AC-009、AC-010）。

## 业务边界

- 列表脱敏在 Controller 层置空 `Content`/`VCode`（design D1：服务端脱敏，非前端遮挡）；分页、搜索、`SMSVCodeListLog` 列表查询日志逻辑不动（AC-010）。
- 单条查看权限沿用 `PermissionList.SMSVCodeList`（design D2），不新增权限点；越权防护靠 `ID+MallID` 双条件查库（DB 层兜底）+ 类级 `[MallPermission]`。
- 🔴 留痕降级规则：查看日志写入 try-catch，失败仅记错误日志，**不阻断明文返回**（spec 业务规则已许可）。
- 🔴 同一条记录每次点击都调接口、都落一条日志（已展示后不重复请求，但刷新后再点仍留痕）；不加频控。
- 导出脱敏只删两列，其余列（编号/手机号码/发送结果/短信类型/发送时间）不动；HostApi 项目的同名 `DownExcelBLL` 方法无调用方，不改。
- `GetSMSVCodeListView` 必须补 `ViewBag.mallID = mallID`（评审 R1：小眼睛 `data-mallid` 的取值来源，视图本身无 mallID 变量）。

## Consumes / Produces

- Consumes：任务001 的 `SMSVCodeRepo.GetByID(long ID, long MallID)`、`SMSVCodeViewLogRepo`（InsertAsync 继承自基类）、`Entity.SMSVCodeViewLog`；既有 `BaseController.JsonSuccess/JsonError`、既有过滤器 `[CheckPermission]`/`[MallPermission]`、既有图标 `icon-eye-open`/`icon-eye-close`（mmall/bootstrap.css sprite）。
- Produces：`POST /Message/GetSMSVCodeDetail(long id, long? mallID)` JSON 接口（`success`/`msg`/`data.Content`/`data.VCode`）；脱敏后的 `SMSVCodeListView` HTML 片段；脱敏后的 Excel 导出。供任务003（历史页 JS 可共用错误提示模式）参考，无代码依赖。

## 实施

- **修改** `source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite/Controllers/MessageController.cs`：
  - `SMSVCodeListView` 中查询后置空 `Content`/`VCode` + 补 `ViewBag.mallID = mallID`，对应 `design.md §2.4.2`。
  - 类顶部追加字段 `SMSVCodeViewLogRepo smsVCodeViewLogRepo = MongoDB.Repository.RepositoryContainer.Resolve<SMSVCodeViewLogRepo>();`（对齐既有 `smsVCodeListLogRepo` 解析方式）。
  - 新增 `GetSMSVCodeDetail` Action，对应 `design.md §2.4.3`。
- **修改** `source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite/Util/DownExcelBLL.cs`：`GetSMSVcodeHistoryDataTable` 删"短信内容""验证码"两列及对应赋值，对应 `design.md §2.4.2`。
- **修改** `source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite/Views/Message/SMSVCodeListView.cshtml`：两列合并渲染小眼睛，对应 `design.md §2.4.5`。
- **修改** `source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite/wwwroot/assets/scripts/message/smsvcodelist.js`：追加 `handleViewVCode` 事件委托，对应 `design.md §2.4.5`。

### 关键决策

| 场景 | 处理规则 | 不允许的行为 |
|---|---|---|
| 列表明文出口 | Controller 置空字段，服务端消除（D1） | 不得只在 CSS/JS 层隐藏 |
| 越权（他商场记录 ID） | 双条件查库返回 null → `JsonError` | 不得仅靠前端隐藏或仅应用层校验 |
| 日志写入失败 | catch 记错误日志后继续返回明文 | 不得抛出异常或回滚明文响应 |
| 事件绑定 | `$(document).on('click', '.js-view-vcode')` 事件委托（`#list` innerHTML 局部刷新） | 不得直接 `$('.js-view-vcode').click(...)` 绑定（刷新后失效） |
| 已展示行的重复点击 | `$detail.is(':visible')` 短路返回，不重复请求 | — |

### 代码骨架

```csharp
// ===== MessageController.cs 修改1: SMSVCodeListView 内脱敏 =====
public async Task<ActionResult> SMSVCodeListView(long? mallID, string mobile,
    DateTime? expTimeStart, DateTime? expTimeEnd, string jsFunc,
    int pageIndex = 1, int pageSize = 20)
{
    // 步骤1: 既有逻辑保持不动（mallID 缺省回落 Identity.MallID、GetList、GetCount、
    //        smsVCodeIDList 组装、SMSVCodeListLog 插入 —— 列表查询日志照旧，AC-010）
    // 🔴 步骤2: 查询结果非空时 foreach 置空 item.Content = null; item.VCode = null;
    //   —— 服务端脱敏（D1），必须在 ViewBag.SMSVCodeList 赋值前完成
    // 🔴 步骤3: ViewBag.mallID = mallID;（评审R1：小眼睛 data-mallid 数据源，视图无此变量）
    // 步骤4: 既有 ViewBag.SMSVCodeList / ViewBag.pager 赋值与 return View() 不变
}

// ===== MessageController.cs 修改2: 新增单条查看接口 =====
/// <summary>
/// 查询单条短信验证码明文（每次调用落查看日志）
/// </summary>
[HttpPost]
[CheckPermission(PermissionList.SMSVCodeList)]
public async Task<JsonResult> GetSMSVCodeDetail(long id, long? mallID)
{
    // 步骤1: mallID 缺省回落 Identity.MallID（对齐 SMSVCodeListView 既有参数处理）
    // 🔴 步骤2: smsVCodeRepo.GetByID(id, mallID.Value) 双条件查询
    //   —— 未命中（含他商场越权 ID）返回 JsonError("没有找到该短信记录!")，不下发明文
    // 🔴 步骤3: try { await smsVCodeViewLogRepo.InsertAsync(new Entity.SMSVCodeViewLog {
    //        MallID, SMSVCodeID = smsVCode.ID, Mobile = smsVCode.Mobile,
    //        OperatorID = Identity.CMSUser.ID, Operator = Identity.CMSUser.Name }); }
    //    catch (Exception ex) { /* 记错误日志（对齐 MessageController 同类 catch 写法），不抛出 */ }
    //   —— 日志失败不阻断明文返回（降级规则）
    // 步骤4: return JsonSuccess("查询成功!", new { smsVCode.Content, smsVCode.VCode });
}

// ===== DownExcelBLL.cs 修改: GetSMSVcodeHistoryDataTable =====
public static DataTable GetSMSVcodeHistoryDataTable(List<SMSVCode> list)
{
    // 步骤1: 删除列定义 table.Columns.Add("短信内容", typeof(string))
    // 步骤2: 删除列定义 table.Columns.Add("验证码", typeof(string))
    // 步骤3: 删除循环内 row["短信内容"] = gc.Content; row["验证码"] = gc.VCode;
    // 步骤4: 其余列（编号/手机号码/发送结果/短信类型/发送时间）保持原样不动
}
```

```html
<!-- ===== SMSVCodeListView.cshtml 修改 ===== -->
<!-- 步骤1: 表头 7 列改 6 列："短信内容"与"验证码"两个 th 合并为一个"短信内容/验证码" -->
<!-- 🔴 步骤2: 数据行两列合并渲染，mallID 取 ViewBag.mallID（评审R1） -->
<td colspan="2" style="text-align: center;">
    <a href="javascript:void(0);" class="btn default btn-xs black js-view-vcode"
       data-id="@item.ID" data-mallid="@ViewBag.mallID">
        <i class="icon-eye-open"></i>
    </a>
    <span class="js-vcode-detail" style="display:none;"></span>
</td>
```

```javascript
// ===== smsvcodelist.js 修改: 追加事件委托 =====
var handleViewVCode = function () {
    $(document).on('click', '.js-view-vcode', function () {
        // 🔴 步骤1: 事件委托绑定 document（列表 #list 为 innerHTML 局部刷新）；
        //    $detail 已可见时 return false 短路（已展示不重复请求）
        // 步骤2: $.ajax POST /Message/GetSMSVCodeDetail，
        //    data: "id=" + $btn.data('id') + "&mallID=" + $btn.data('mallid')，
        //    url 带 groupID 查询参数（对齐本文件既有 searchData 的 url 拼接方式）
        // 步骤3: 成功且 res.success == true 时：
        //    $detail.text('内容:' + res.data.Content + ' 验证码:' + res.data.VCode) 并 show()，
        //    图标切 icon-eye-close
        // 步骤4: 失败/无权限时 $('#modal_tip_body') + $('#modal_tip').modal('show')，
        //    2 秒后 hide（对齐本文件既有错误提示写法）
    });
};
// 步骤5: init 中调用 handleViewVCode()（window.searchData = searchData 暴露保持不变）
```

## 完成标志

- [ ] `SMSVCodeListView` 响应 HTML 中不含任何 `Content`/`VCode` 明文（AC-001）
- [ ] 点击小眼睛后该行原位展示明文，图标切换，其余行不受影响（AC-002）
- [ ] 无 `SMSVCodeList` 权限直接请求 `GetSMSVCodeDetail` 被拦截，不下发明文（AC-003）
- [ ] 传他商场记录 ID 时双条件查不到，返回 `JsonError` 不下发明文（AC-004）
- [ ] 每次成功查看在 `SMSVCodeViewLog` 集合新增一条日志，字段与查看行为一致（AC-005）
- [ ] 仅搜索列表（不点小眼睛）不产生查看日志，`SMSVCodeListLog` 照旧记录（AC-010）
- [ ] 导出 Excel 不含"短信内容"与"验证码"两列，其余列正常（AC-009）
- [ ] 列表分页/搜索行为与改造前一致

## 依赖

- 前置 / 可并行 / 全局依赖见变更目录根层的 `README.md`
