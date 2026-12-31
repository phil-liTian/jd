# 商户外部ID 导入去重与弹窗冻结商户搜索 — 设计文档

- 日期：2026-07-08
- 涉及页面：`https://open.mp-t.mallcoo.cn/ThirdParty/ShopCodeManage/?mallID=10008&groupID=4`
- 涉及项目：`Mc.OpenPlatform.MP.WebSite`

## 1. 背景与目标

商户外部ID 管理页（`ThirdParty/ShopCodeManage`）由 `Mc.OpenPlatform.MP.WebSite` 承载。本次需实现两点：

1. **导入去重**：开放平台导入商户外部ID 数据时，按 `【三方ID + 外部ID】` 判断文件内唯一性；重复的不允许导入，报错 `三方 id+外部 id 重复，请重新导入`。
2. **冻结商户搜索**：新增/修改弹窗的商户下拉支持选择冻结商户（含全部状态，含删除）。

## 2. 现状分析

### 2.1 导入逻辑（`Controllers/ImportController.cs` → `ImportThirdPartyShopCode`）

- 第 127 行：文件内按 `ShopID + Type + ThirdPartyCode + ExternalID` 4 字段**静默去重**，重复行被丢弃并计入 `DRQCount`（前端"重复数据"），无报错文案。
- 字段校验（第 147-207 行）：MallID、ShopID 格式与存在性、Type ∈ {开发者, 平台}、ThirdPartyCode 存在性、ExternalID 非空。
- DB 校验：
  - 第 290 行：`existList.Where(ThirdPartyCode == tpsc.ThirdPartyCode && ShopID != tpsc.ShopID)` → 报错 `此开发者的外部ID已关联其他商户。`
  - 第 297 行：同商户 + 同外部ID → `UpdateCount++`（按更新计，更新分支已注释）。
  - 否则：`AddThirdPartyShopCode`。
- 返回 JSON：`{ Code, Message, data=repeatList, ocount, rpeatCount, errCount, suCount, addCount, updateCount }`。

**字段命名陷阱**：导入 DTO `ThirdPartyShopCodeImport` 中
- `ThirdPartyCode` = 三方ID（开发者ID 或 平台ID）
- `ExternalID` = 外部ID
- `Type` = "开发者" / "平台"

而实体 `ThirdPartyShopCode` 中 `ThirdPartyCode` 存的是**外部ID**。本设计涉及文件内 DTO 字段，故判重键 = `item.ThirdPartyCode + item.ExternalID`。

### 2.2 列表搜索与冻结商户

- 搜索下拉 `ddl_Shop` 绑定 `shopListAll = GetShopAll(MallID, false)`（全部商户，含冻结），选项显示状态文本（`ShopCodeManage.cshtml` 第 45-52 行）。
- 搜索查询 `GetList_MP` 仅按 `ThirdPartyShopCode` 文档过滤，不过滤 `Shop.Status`，冻结商户的行会被返回且回显名称。
- **结论：列表搜索已支持冻结商户，本次不改。**

### 2.3 弹窗下拉

- 新增弹窗 `ddl_ShopAdd`（第 185 行）、修改弹窗 `ddl_ShopUpdate`（第 275 行）绑定 `shopList = GetShopAll(MallID, true)`（仅正常状态）。
- 修改弹窗 `ddl_ShopUpdate` 为 `disabled`，值由行数据 `select2('val', ShopID)` 回显。当行商户为冻结时，旧逻辑因选项不存在无法回显。

### 2.4 商户状态枚举

`Mc.Mall.Enum.Status`：`Freezed=0`（禁用/冻结）、`Normal=1`（启用）、`Deleted=-1`（删除）。状态文本经 `Mc.OpenPlatform.Enum.EnumExt.Description_OP(item.Status)` 渲染。

## 3. 方案决策

### 3.1 导入去重（采用方案 A）

- 循环内用 `HashSet<string>` 记录已出现的 `ThirdPartyCode|ExternalID`；命中即报错 `三方 id+外部 id 重复，请重新导入`，进 `repeatList` 跳过；否则记入集合。
- **移除**第 127 行的 4 字段静默去重。理由：4 字段键是 2 字段键的子集，留着会导致"完全相同的重复行被静默丢弃而非报错"，与"保留首条、其余报错"的需求矛盾。
- 判重键严格 2 字段，**不区分 Type**：开发者ID=100 + 外部X 与 平台ID=100 + 外部X 视为重复（用户已确认该取舍）。
- 重复处理：保留首条，其余报错（用户已确认）。

不采用方案 B（保留静默去重 + 2 字段报错，语义不一致）；不采用方案 C（Mongo 唯一索引，`IsInline` 两种键形难覆盖且无法给文件内友好提示）。

### 3.2 弹窗含冻结商户

- 视图中两个弹窗下拉数据源由 `shopList` 改为 `shopListAll`，选项追加状态文本 `(@item.ID-@status)`，与搜索下拉一致。
- 控制器无需改 `GetShopAll` 调用。`ViewBag.ShopList`（行 79）改完后未使用，可选移除。
- 含全部状态（含删除）商户（用户已确认）。

## 4. 改动点

### 4.1 `Mc.OpenPlatform.MP.WebSite/Controllers/ImportController.cs`

1. 删除第 127-129 行的 4 字段静默去重与 `DRQCount` 减法逻辑。`DRQCount`（`rpeatCount`）恒为 0。
2. 在 `foreach` 之前声明：
   ```csharp
   var seenKeys = new HashSet<string>(StringComparer.Ordinal);
   ```
3. 在字段校验通过块（第 203-207 行 `continue` 之后）、`try`（第 209 行）之前插入：
   ```csharp
   var dedupKey = item.ThirdPartyCode + "|" + item.ExternalID;
   if (seenKeys.Contains(dedupKey))
   {
       item.ErrorReason = "三方 id+外部 id 重复，请重新导入";
       repeatList.Add(item);
       continue;
   }
   seenKeys.Add(dedupKey);
   ```
4. DB 侧现有校验（第 290、297 行）保持不变。
5. 返回 JSON 字段不变；`rpeatCount` 现恒为 0，重复行计入 `errCount` 并在错误表展示。

### 4.2 `Mc.OpenPlatform.MP.WebSite/Views/ThirdParty/ShopCodeManage.cshtml`

1. `ddl_ShopAdd`（第 185-191 行）：数据源 `shopList` → `shopListAll`，选项追加状态文本：
   ```cshtml
   @if (shopListAll.Code == Mc.OpenPlatform.MP.Code.MPCode.Success && shopListAll.Data != null && shopListAll.Data.Count > 0)
   {
       foreach (var item in shopListAll.Data)
       {
           string status = Mc.OpenPlatform.Enum.EnumExt.Description_OP(item.Status);
           <option value="@item.ID">@item.Name (@item.ID-@status)</option>
       }
   }
   ```
2. `ddl_ShopUpdate`（第 275-281 行）：同上改为 `shopListAll` + 状态文本。
3. （可选）移除 `Controllers/ThirdPartyController.cs` 第 79 行 `ViewBag.ShopList = await spService.GetShopAll(MallID,true);`，及视图中 `shopList` 变量声明（第 11 行）。

## 5. 数据流

- **导入**：Excel → DataTable → `SCodeList` → 逐行：字段校验 → **`[三方ID+外部ID]` seen-set 判重** → DB 存在性/关联校验 → 新增 / 计更新 / 报错。重复行进 `repeatList`，随 JSON 返回并在导入页错误表展示。
- **弹窗**：`ShopCodeManage` action 已备 `shopListAll`（全量）→ 视图渲染含状态文本选项 → 新增可选冻结商户、修改可回显冻结商户。

## 6. 错误处理

- 文件内 `[三方ID+外部ID]` 重复 → `三方 id+外部 id 重复，请重新导入`（新增）。
- 外部ID 已关联其他商户 → `此开发者的外部ID已关联其他商户。`（保留）。
- 字段不合法 → 现有各 `ErrorReason` 文案（保留）。
- 无新增异常路径，沿用现有 `try/catch` 与 `repeatList` 机制。

## 7. 测试

现有 xUnit 项目（`Mc.OpenPlatform.ClientApp.WebApi.Tests`）不覆盖 `MP.WebSite` 控制器，本次以手动/接口测试为主：

- **导入**：构造 Excel 覆盖
  - (a) `[三方ID+外部ID]` 跨商户重复 → 仅首条导入，其余报错；
  - (b) 完全相同行 → 首条导入，其余报错（验证不再静默丢弃）；
  - (c) 不同 Type、同 `[三方ID+外部ID]` → 报错；
  - (d) DB 已存同外部ID 关联其他商户 → 报错 `此开发者的外部ID已关联其他商户。`；
  - (e) 全部合法 → `errCount=0`，`addCount/updateCount` 正确。
  断言 `errCount`、错误表文案、`suCount`。
- **弹窗**：冻结商户与删除商户出现在新增/修改下拉；修改弹窗对冻结商户行可回显。

## 8. 不在范围内

- 列表搜索逻辑（已支持冻结，不改）。
- Service 域伙伴 OAuth API（`Third/v1`）的去重逻辑不改。
- Mongo 唯一索引兜底（本次不做）。
