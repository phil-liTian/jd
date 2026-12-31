# 团购新增/复制 - 开启支持退款时默认勾选随时退与过期自动退

> 变更日期：2026-07-21
> 分支：dev_xyc_AI
> 关联需求：团购新增与复制团购时，如果开启了支持退款的开关，默认勾选上“随时退”与“过期自动退”选项。

## 1. 背景

B 端团购编辑页（新增团购 / 编辑团购 / 复制团购 共用同一视图 `TuanEdit.cshtml`）中，退款相关配置由一个开关与两个复选项组成：

| 控件 | 说明 | 字段 |
| --- | --- | --- |
| 支持退款开关 `#CanRefundSwitch` | 总开关，决定是否启用退款能力 | 提交时映射到 `CanRefund` / `ExpireAutoRefund` 是否参与校验 |
| 随时退 `#CanRefund` | 支持用户随时发起退款 | `TuanOffer.CanRefund` |
| 过期自动退 `#ExpireAutoRefund` | 团购券全部过期后自动退款 | `TuanOffer.ExpireAutoRefund` |
| 退款审核 `#needRefundAudit` | 随时退开启时联动展示，控制退款是否需审核 | `TuanOffer.NeedRefundAudit` |

原逻辑：用户打开“支持退款”开关后，仅展开退款选项区域（`#autoRefund`），不勾选任何退款方式，需用户手动勾选。同时前端有 `validateRefund` 校验：开关开启时至少要选择一种退款方式，否则无法保存。

需求：打开“支持退款”开关时，默认勾选“随时退”与“过期自动退”，减少操作遗漏；同时联动展示并开启“退款审核”（与原有“随时退开启 → 展示退款审核”的交互保持一致）。

## 2. 影响范围

- 仅影响**新增团购**与**复制团购**两个入口的“支持退款”开关交互（`tuan.ID <= 0`，即非已存在的团购编辑场景）。
- 已存在团购（`tuan.ID > 0`）的退款相关控件在视图层被 `disabled="disabled"` 禁用，本次改动中通过 `prop("disabled")` 判断做了保护，不会改写其状态。
- 后端实体、仓储、保存逻辑未改动；提交字段与保存路径不变。

## 3. 涉及文件

| 文件 | 说明 |
| --- | --- |
| `source/Mc.Tuan.MP/Mc.Tuan.MP.WebSite/wwwroot/assets/scripts/tuan/tuanEdit.js` | 修改 `#refundswitch` 的 `change` 事件处理（约 1611 行起） |

## 4. 改动详情

### 4.1 入口与上下文

- 视图：`source/Mc.Tuan.MP/Mc.Tuan.MP.WebSite/Views/Tuan/TuanEdit.cshtml`
  - 新增团购：`TuanController.TuanEdit`（`TuanController.cs:320`）在 `id` 无值时返回空模型的新增页。
  - 复制团购：`TuanController.TuanCopy`（`TuanController.cs:405`）读取源团购后将其 `ID` 置 0、`ShelfStatus` 置为下架，并设置 `ViewBag.IsCopyTuan = true`，最终 `return View("TuanEdit")`，与新增共用同一视图与脚本。
  - 退款控件渲染位置：`TuanEdit.cshtml:495-519`，`CanRefundSwitch` / `CanRefund` / `ExpireAutoRefund`；`tuan.ID > 0` 时这些控件均带 `disabled="disabled"`。
- 脚本入口：`TuanEdit.cshtml:2159` 通过 `Tools.CreateJs` 加载 `tuanEdit.js` 后调用 `Edit.init()`，`init` 内调用 `handleEdit()` 绑定校验与事件。

### 4.2 改动前

`#refundswitch` 的 `change` 处理（原 `tuanEdit.js:1611`）：

```js
$("#refundswitch").change(function () {
    var refund = $("#CanRefundSwitch").is(":checked");
    if (refund)
        $("#autoRefund").show();
    else {
        if ($("#CanRefund").is(":checked")) {
            $("#CanRefund").attr('checked', false);
        }
        if ($("#ExpireAutoRefund").is(":checked")) {
            $("#ExpireAutoRefund").attr('checked', false);
        }
        $("#needRefundAudit").attr('checked', '');
        $('#needRefundAudit').bootstrapSwitch('setState', false);
        $("#checkRefundAuditDiv").hide();
        $("#autoRefund").hide();
    }
});
```

打开开关时仅 `$("#autoRefund").show()`，不勾选任何退款方式。

### 4.3 改动后

```js
$("#refundswitch").change(function () {
    var refund = $("#CanRefundSwitch").is(":checked");
    if (refund) {
        //开启支持退款时，默认勾选“随时退”与“过期自动退”
        if (!$("#CanRefund").prop("disabled")) {
            $("#CanRefund").prop('checked', true);
        }
        if (!$("#ExpireAutoRefund").prop("disabled")) {
            $("#ExpireAutoRefund").prop('checked', true);
        }
        //随时退开启，则展示退款审核并默认开启
        if ($("#CanRefund").is(":checked")) {
            $("#needRefundAudit").attr('checked', 'checked');
            $('#needRefundAudit').bootstrapSwitch('setState', true);
            $("#checkRefundAuditDiv").show();
        }
        $("#autoRefund").show();
    }
    else {
        if ($("#CanRefund").is(":checked")) {
            $("#CanRefund").prop('checked', false);
        }
        if ($("#ExpireAutoRefund").is(":checked")) {
            $("#ExpireAutoRefund").prop('checked', false);
        }
        $("#needRefundAudit").attr('checked', '');
        $('#needRefundAudit').bootstrapSwitch('setState', false);
        $("#checkRefundAuditDiv").hide();
        $("#autoRefund").hide();
    }
});
```

要点：

1. 开启开关时：在控件未被禁用的前提下，将“随时退”“过期自动退”设为选中；并复用既有的“随时退开启 → 展示并开启退款审核”联动逻辑。
2. 关闭开关时：沿用原取消选中、隐藏退款审核与退款区域的逻辑，将原 `.attr('checked', false)` 统一为 `.prop('checked', false)` 以避免属性/属性状态不一致。
3. `disabled` 判断保证已存在团购（编辑态，控件被禁用）不受影响。

### 4.4 校验与提交

- 前端校验 `validateRefund`（`tuanEdit.js:2477` 附近）维持不变：开关开启时至少选中一种退款方式。改动后默认两者均选中，校验更易通过。
- **新增提交前拦截校验**（`tuanEdit.js` 的 `postData`，紧随 `validCouponData()` 之后）：
  ```js
  //支持退款开启时，至少选择一种退款方式（随时退 / 过期自动退）
  if ($('#CanRefundSwitch').is(':checked')) {
      if (!$('#CanRefund').is(':checked') && !$("#ExpireAutoRefund").is(":checked")) {
          ShowError("请选择退款方式");
          return false;
      }
  }
  ```
  说明：默认勾选后允许用户手动取消任意一项，但当“支持退款”开关开启且“随时退”“过期自动退”均未勾选时，提交时弹出“请选择退款方式”并阻止保存，与 `validateRefund` 规则口径一致，作为双保险（避免规则未被触发或被绕过时仍可拦截）。
- 提交时字段映射（`tuanEdit.js:113-121`）维持不变：
  - `#autoRefund` 隐藏时 `CanRefund` / `ExpireAutoRefund` / `BuyerMessageRequest` 置 `"false"`；
  - 显示时取 `#CanRefund` / `#ExpireAutoRefund` 的勾选状态。
  - `NeedRefundAudit`（`tuanEdit.js:283`）：`CanRefund` 勾选且 `needRefundAudit` 勾选时为 `"true"`。

## 5. 验证方式

本仓库无自动化测试，按 CLAUDE.md 约定进行手工验证：

1. 构建 MP 解决方案：`dotnet build source/Mc.Tuan.MP.sln`。
2. 运行 `Mc.Tuan.MP.WebSite`（小程序后台），使用具备 `tuan_Edit` 权限的账号登录。
3. 新增团购：
   - 打开“支持退款”开关，确认“随时退”“过期自动退”被自动勾选，“退款审核”区域展示且开关为开启。
   - 手动取消“随时退”“过期自动退”中的一个，确认可单独取消（不强制保留）。
   - 手动将“随时退”“过期自动退”全部取消后点保存，确认弹出“请选择退款方式”并阻止保存。
   - 关闭“支持退款”开关，确认上述勾选被取消、“退款审核”与退款选项区域隐藏。
   - 保存团购，确认 `CanRefund` / `ExpireAutoRefund` / `NeedRefundAudit` 落库符合预期。
4. 复制团购：在团购列表点“复制团购”（`TuanListView.cshtml:111`），进入编辑页后重复步骤 3 的开关切换验证。
5. 编辑已有团购：确认退款相关控件仍为禁用态，开关切换不会改写其值。

## 6. 风险与回滚

- 风险：默认勾选会改变用户新建/复制团购时的退款默认值，业务上需确认该默认值符合预期（需求已明确）。
- 回滚：还原 `tuanEdit.js` 中 `#refundswitch` 的 `change` 处理为改动前版本即可，无后端/数据库变更。
