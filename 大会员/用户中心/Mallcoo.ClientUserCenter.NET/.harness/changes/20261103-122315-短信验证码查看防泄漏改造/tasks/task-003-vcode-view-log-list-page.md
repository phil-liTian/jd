---
task_id: "003"
name: vcode-view-log-list-page
priority: P1
task_type: logic
depends_on: ["001"]
parallel_with: ["002"]
---

# 验证码查看历史记录页面

**设计依据**：`design.md` §2.4.6（查看历史记录页面）、§2.4.7（权限点定义，枚举部分由任务001交付）

## 目标

交付"验证码查看历史记录"审计页面：新增 `SMSVCodeViewLogList`（主页面）/`SMSVCodeViewLogListView`（分页局部视图）两个视图、`MessageController` 两个 Action、配套 JS。管理员按手机号/操作人姓名/时间区间查询当前商场的验证码查看日志（spec AC-006~008）。

## 业务边界

- 🔴 越权边界（评审 R2 确认口径）：`mallID` 必传取 URL 参数，**Action 内不回落 `Identity.MallID`**——缺省由类级 `[MallPermission]` 拦截"请指定商场"；非本商场用户被 `MallPermission`（内部用户或 `MallIDList` 包含）拦截；数据层再 `Eq(MallID)` 强制过滤。双层防越权。
- 🔴 查询口径（评审 R2 确认）：搜索条件为「手机号码、操作人姓名（精确匹配）、查看时间起止」；不提供商场输入框，`mallID` 从 URL 参数经隐藏域由 JS 回传。
- 两个 Action 均标记 `[CheckPermission(PermissionList.SMSVCodeViewLogList)]`（新权限点，任务001交付）；无权限用户访问接口被拦截、菜单不可见（AC-008，菜单由平台侧配置）。
- 页面结构严格对齐项目 List + ListView 双视图模式与 Revealing Module JS 模式（`.joycode/rules/mp-development.md`）：主视图含 `Window.appInit` + `Tools.CreateJs` 引导，局部视图 `Layout = null`，分页用 `Pager.GetJumperForAjax` + `window.searchData` 暴露。
- 列表展示字段：编号、商场ID、操作人、被查看记录编号、被查看手机号码、查看时间；默认 `CreateTime` 倒序（任务001 GetList 已实现排序）。
- 不展示列表查询日志（`SMSVCodeListLog`）数据——本页面只看单条查看日志（spec 边界）。

## Consumes / Produces

- Consumes：任务001 的 `SMSVCodeViewLogRepo.GetList/GetCount(long mallID, string @operator, string mobile, DateTime? viewTimeStart, DateTime? viewTimeEnd, int pageIndex, int pageSize)` 与 `PermissionList.SMSVCodeViewLogList`；既有 `Pager.GetJumperForAjax(int, int, int, string)`；既有视图/JS 骨架 `SMSVCodeList.cshtml`、`SMSVCodeListView.cshtml`、`smsvcodelist.js`。
  - 🔴 Repo 实例获取方式（评审修复项 R1，选③局部解析）：Action 内局部 `MongoDB.Repository.RepositoryContainer.Resolve<SMSVCodeViewLogRepo>()`，**不依赖 task-002 在类顶部新增的 `smsVCodeViewLogRepo` 字段**——本任务与 task-002 无代码依赖，可真正并行（两者同改 MessageController.cs，仅存在文件合并冲突，见 README）。
- Produces：`GET /Message/SMSVCodeViewLogList` 页面路由与 `POST /Message/SMSVCodeViewLogListView` 分页局部视图接口（均权限点 `SMSVCodeViewLogList`）。

## 实施

- **新增** `source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite/Views/Message/SMSVCodeViewLogList.cshtml`：主页面视图，对应 `design.md §2.4.6`。
- **新增** `source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite/Views/Message/SMSVCodeViewLogListView.cshtml`：`Layout = null` 局部视图，对应 `design.md §2.4.6`。
- **修改** `source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite/Controllers/MessageController.cs`：追加 `SMSVCodeViewLogList` 与 `SMSVCodeViewLogListView` 两个 Action，对应 `design.md §2.4.6`。
- **新增** `source/Mc.ClientUser.MP/Mc.ClientUser.MP.WebSite/wwwroot/assets/scripts/message/smsvcodelist_log.js`：页面 JS（Revealing Module），对应 `design.md §2.4.6`。

### 关键决策

| 场景 | 处理规则 | 不允许的行为 |
|---|---|---|
| mallID 来源 | URL 查询参数 → 隐藏域 `#MallID` → JS 回传；Action 参数非空 `long mallID` | 不得回落 `Identity.MallID` 兜底（防止无商场上下文的模糊查询） |
| 越权访问 | 类级 `[MallPermission]` 拦截 + Repo `Eq(MallID)` 数据过滤双层 | 不得只依赖过滤器不做数据层过滤 |
| 操作人查询 | 姓名精确 `Eq(Operator)`（搜索框输入姓名） | 不得按数字 OperatorID 搜索 |
| 权限校验 | 两个 Action 均标 `[CheckPermission(PermissionList.SMSVCodeViewLogList)]` | 不得复用 `SMSVCodeList` 权限点（审计页独立权限，AC-008） |
| Repo 实例获取 | Action 内局部 `RepositoryContainer.Resolve<SMSVCodeViewLogRepo>()`（评审 R1 选③，与 task-002 解耦） | 不得引用 task-002 新增的类字段 `smsVCodeViewLogRepo`（避免跨任务编译依赖） |

### 代码骨架

```csharp
// ===== MessageController.cs 追加两个 Action =====
/// <summary>
/// 验证码查看历史记录
/// </summary>
[CheckPermission(PermissionList.SMSVCodeViewLogList)]
public ActionResult SMSVCodeViewLogList()
{
    // 步骤1: 直接 return this.View()（主页面无初始数据；
    //   mallID 由 URL 参数带入页面隐藏域，不在此赋值兜底）
}

/// <summary>
/// 验证码查看历史记录列表
/// </summary>
[CheckPermission(PermissionList.SMSVCodeViewLogList)]
public async Task<ActionResult> SMSVCodeViewLogListView(long mallID, string @operator,
    string mobile, DateTime? viewTimeStart, DateTime? viewTimeEnd,
    string jsFunc, int pageIndex = 1, int pageSize = 20)
{
    // 🔴 步骤0: Action 内局部解析 Repo 实例（评审 R1 选③，与 task-002 解耦）：
    //   var smsVCodeViewLogRepo =
    //       MongoDB.Repository.RepositoryContainer.Resolve<SMSVCodeViewLogRepo>();
    //   —— 不得引用 task-002 在类顶部新增的字段，保证本任务独立可编译
    // 🔴 步骤1: mallID 为必传参数（非空 long），不做任何回落——
    //   缺省/非法时类级 [MallPermission] 已拦截"请指定商场"
    // 步骤2: smsVCodeViewLogRepo.GetList(mallID, @operator, mobile,
    //        viewTimeStart, viewTimeEnd, pageIndex, pageSize)（排序 Repo 内已定 CreateTime 倒序）
    // 步骤3: smsVCodeViewLogRepo.GetCount(同条件) 取总数
    // 步骤4: new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})")
    //   —— 对齐 SMSVCodeListView 既有分页写法
    // 步骤5: ViewBag.LogList / ViewBag.pager 赋值，return View()
}
```

```html
<!-- ===== SMSVCodeViewLogList.cshtml（新增主页面，骨架抄 SMSVCodeList.cshtml） ===== -->
<!-- 步骤1: ViewBag.Title = "验证码查看历史记录" -->
<!-- 步骤2: 搜索区表单 #formInfo：
     手机号输入框 #Mobile、操作人姓名输入框 #Operator、
     查看时间起止 datetimepicker #ViewTimeStart/#ViewTimeEnd（.form_datetime 结构抄 SMSVCodeList.cshtml） -->
<!-- 🔴 步骤3: 隐藏域 <input id="MallID" type="hidden" value="@Context.Request.Query["mallID"]" />
     —— mallID 取 URL 参数，供 JS 回传；页面本身无商场输入框 -->
<!-- 步骤4: portlet 容器 <div class="portlet-body" id="list"></div> -->
<!-- 步骤5: @section scripts 内 Window.appInit → Tools.CreateJs(Menu.siteUrl +
     'assets/scripts/message/smsvcodelist_log.js', function () { List.init(); }) -->

<!-- ===== SMSVCodeViewLogListView.cshtml（新增局部视图，骨架抄 SMSVCodeListView.cshtml） ===== -->
<!-- 步骤1: @{ Layout = null; } 从 ViewBag.LogList 取 List<SMSVCodeViewLog> -->
<!-- 步骤2: 表头列：编号、商场ID、操作人、被查看记录编号、被查看手机号码、查看时间 -->
<!-- 步骤3: 数据行渲染 item.ID / item.MallID / item.Operator / item.SMSVCodeID /
     item.Mobile / item.CreateTime.ToString("yyyy-MM-dd HH:mm:ss") -->
<!-- 步骤4: 空数据行 colspan=6 显示"暂无数据" -->
<!-- 步骤5: 分页 @Html.Raw(ViewBag.pager) -->
```

```javascript
// ===== smsvcodelist_log.js（新增，骨架照抄 smsvcodelist.js） =====
var List = function () {
    var searchData = function (pageIndex) {
        // 步骤1: 组装 rqData：
        //   mallID=$("#MallID").val()（隐藏域，URL 参数来源）
        //   operator=encodeURIComponent(encodeURIComponent($("#Operator").val()))（姓名）
        //   mobile=encodeURIComponent(encodeURIComponent($("#Mobile").val()))
        //   viewTimeStart=$("#ViewTimeStart").val()、viewTimeEnd=$("#ViewTimeEnd").val()
        //   pageIndex、pageSize=20、jsfunc=searchData
        // 步骤2: $.ajax POST /Message/SMSVCodeViewLogListView?groupID=...（url 拼接对齐 smsvcodelist.js）
        // 步骤3: 成功时 $("#list").html(res)，失败时 modal_tip 提示（对齐既有错误提示写法）
    };

    var handleEdit = function () {
        // 步骤4: $(".form_datetime").datetimepicker({...}) 初始化（参数照抄 smsvcodelist.js）
    };

    return {
        init: function () {
            handleEdit();
            window.searchData = searchData;  // 分页回调暴露
            searchData();
        }
    };
}();
```

## 完成标志

- [ ] 有权限管理员进入页面，列表正常展示查看日志，字段齐全且按查看时间倒序（AC-006）
- [ ] 按操作人姓名/手机号/时间区间查询结果与条件匹配，分页正常（AC-007）
- [ ] 无 `SMSVCodeViewLogList` 权限的用户访问页面/接口被拦截，不返回数据（AC-008）
- [ ] 缺 mallID 访问被 `[MallPermission]` 拦截"请指定商场"；传非本商场 mallID 被拦截或查不到数据
- [ ] 页面不展示 `SMSVCodeListLog`（列表查询日志）数据
- [ ] 视图/JS 结构符合 List + ListView + Revealing Module 模式，`Window.appInit` 引导正常加载
- [ ] Action 内局部解析 `SMSVCodeViewLogRepo`（不引用类字段），task-001 完成后本任务可独立编译

## 依赖

- 前置 / 可并行 / 全局依赖见变更目录根层的 `README.md`
