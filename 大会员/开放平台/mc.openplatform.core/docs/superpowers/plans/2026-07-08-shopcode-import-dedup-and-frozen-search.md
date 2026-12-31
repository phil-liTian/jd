# 商户外部ID 导入去重与弹窗冻结商户搜索 实现计划

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** 导入商户外部ID 时按 `[三方ID+外部ID]` 文件内判重并报错；新增/修改弹窗商户下拉含冻结等全部状态商户。

**Architecture:** 两处独立改动。导入侧在 `ImportController.ImportThirdPartyShopCode` 逐行循环内加 `HashSet<string>` seen-set 判重（保留首条、其余报错），并移除旧的 4 字段静默去重。视图侧把两个弹窗下拉的数据源从 `shopList`（仅正常）改为 `shopListAll`（全部状态）并追加状态文本。列表搜索已支持冻结商户，不改。

**Tech Stack:** .NET 6 / ASP.NET Core MVC（`Mc.OpenPlatform.MP.WebSite`）、Razor 视图 (`ShopCodeManage.cshtml`)、MongoDB（`ThirdPartyShopCode` 集合，本计划不涉及 schema 变更）。

## Global Constraints

- 错误文案逐字使用：`三方 id+外部 id 重复，请重新导入`（来自 spec，不得改字面）。
- 判重键 = `item.ThirdPartyCode + "|" + item.ExternalID`（DTO 字段：`ThirdPartyCode`=三方ID，`ExternalID`=外部ID），严格 2 字段，不区分 `Type`（开发者/平台）。
- 重复处理：保留首条，其余报错（不静默丢弃）。
- 弹窗下拉含全部状态商户（正常=1、冻结=0、删除=-1），选项文本形如 `@item.Name (@item.ID-@status)`，`status` 取 `Mc.OpenPlatform.Enum.EnumExt.Description_OP(item.Status)`。
- `Mc.OpenPlatform.MP.WebSite` 无自动化测试项目（现有 xUnit 项目仅覆盖 `ClientApp.WebApi`）。验证方式 = 编译通过 + 页面手工/接口测试，按 spec 第 7 节场景。
- JSON 返回字段保持不变：`Code, Message, data(=repeatList), ocount, rpeatCount, errCount, suCount, addCount, updateCount`。`rpeatCount` 改后恒为 0。
- 字段命名陷阱：实体 `ThirdPartyShopCode.ThirdPartyCode` 存的是外部ID；但本计划的判重用 DTO `ThirdPartyShopCodeImport` 字段（`ThirdPartyCode`=三方ID、`ExternalID`=外部ID）。不要混用。
- 提交信息用中文，结尾附 `Co-Authored-By: Claude <noreply@anthropic.com>`。

---

## 文件结构

- **修改** `Mc.OpenPlatform.MP.WebSite/Controllers/ImportController.cs`
  - 职责：`ImportThirdPartyShopCode` 导入入口；移除 4 字段静默去重，加入 2 字段 seen-set 判重。
- **修改** `Mc.OpenPlatform.MP.WebSite/Views/ThirdParty/ShopCodeManage.cshtml`
  - 职责：列表/弹窗渲染；两个弹窗下拉改用 `shopListAll` + 状态文本。
- **修改（可选）** `Mc.OpenPlatform.MP.WebSite/Controllers/ThirdPartyController.cs`
  - 职责：`ShopCodeManage` action；移除改后未使用的 `ViewBag.ShopList`。

---

### Task 1: 导入 [三方ID+外部ID] 文件内判重

**Files:**
- Modify: `Mc.OpenPlatform.MP.WebSite/Controllers/ImportController.cs:122-147` 与 `:203-209`

**Interfaces:**
- Consumes: `ThirdPartyShopCodeImport`（DTO，已有），字段 `ThirdPartyCode`、`ExternalID`、`ShopID`、`Type`、`ErrorReason`。
- Produces: 无新公开成员；仅改变 `ImportThirdPartyShopCode` 返回的 `repeatList`/`errCount`/`rpeatCount` 语义。

- [ ] **Step 1: 移除旧的 4 字段静默去重，`DRQCount` 置 0**

对 `ImportController.cs`，把以下原文（第 122-131 行）：

```csharp
            //原始数据数量
            int OriginalCount = SCodeList.Count;
            //记录重复数据的数量
            int DRQCount = SCodeList.Count;
            //去重
            SCodeList = SCodeList.Where((x, i) => SCodeList.FindIndex(z => z.ShopID == x.ShopID && z.Type == x.Type && z.ThirdPartyCode == x.ThirdPartyCode && z.ExternalID.Trim() == x.ExternalID.Trim()) == i).ToList();
            //取得重复数据的数量
            DRQCount = DRQCount - SCodeList.Count;
            //更新数据数量 
            int UpdateCount = 0;
```

替换为：

```csharp
            //原始数据数量
            int OriginalCount = SCodeList.Count;
            //文件内【三方ID+外部ID】重复改为报错（计入 errCount），不再静默去重
            int DRQCount = 0;
            //更新数据数量 
            int UpdateCount = 0;
```

- [ ] **Step 2: 在循环前声明 seen-set**

对同一文件，把以下原文（第 136-147 行）：

```csharp
            //存储错误数据的集合
            List<ThirdPartyShopCodeImport> repeatList = new List<ThirdPartyShopCodeImport>();
            ThirdPartyShopCode tpsc;
            DateTime InsertTime = DateTime.Now;
```

> 注意：该文件后续还有同名局部变量 `var shopList = await spService.GetShopAll(mallID);`（第 161 行，循环内），不要误改。本步只匹配上面这段。

在其后追加 `seenKeys` 声明，最终为：

```csharp
            //存储错误数据的集合
            List<ThirdPartyShopCodeImport> repeatList = new List<ThirdPartyShopCodeImport>();
            ThirdPartyShopCode tpsc;
            DateTime InsertTime = DateTime.Now;

            //文件内【三方ID+外部ID】判重集合：保留首条，其余报错
            var seenKeys = new HashSet<string>(StringComparer.Ordinal);
```

> `HashSet<string>` 位于 `System.Collections.Generic`；该文件已用 `List<>`，using 通常已存在。若编译报缺失 using，补 `using System.Collections.Generic;`。

- [ ] **Step 3: 在字段校验通过后、`try` 前插入判重**

把以下原文（第 203-209 行附近）：

```csharp
                if (item.ErrorReason.Length > 0)
                {
                    repeatList.Add(item);
                    continue;
                }

                try
                {
```

替换为：

```csharp
                if (item.ErrorReason.Length > 0)
                {
                    repeatList.Add(item);
                    continue;
                }

                //文件内【三方ID+外部ID】判重：保留首条，其余报错
                var dedupKey = item.ThirdPartyCode + "|" + item.ExternalID;
                if (seenKeys.Contains(dedupKey))
                {
                    item.ErrorReason = "三方 id+外部 id 重复，请重新导入";
                    repeatList.Add(item);
                    continue;
                }
                seenKeys.Add(dedupKey);

                try
                {
```

- [ ] **Step 4: 编译验证**

Run: `dotnet build Mc.OpenPlatform.MP.WebSite/Mc.OpenPlatform.MP.WebSite.csproj`
Expected: 成功，0 error。若提示 `HashSet` 未找到，按 Step 2 注释补 using。

- [ ] **Step 5: 手工测试（按 spec 第 7 节）**

部署到 `open.mp-t` 测试环境后，访问 `https://open.mp-t.mallcoo.cn/ThirdParty/ShopCodeManage/?mallID=10008&groupID=4`，点"Excel导入"，分别上传以下 Excel（列：商户ID、第三方类型、第三方ID、外部ID、商户名称、第三方名称）并核对结果：

(a) 跨商户重复：
```
200,开发者,100,X,商户A,开发者A
300,开发者,100,X,商户B,开发者A
```
预期：首条(200)导入成功；第二条进错误表，失败原因=`三方 id+外部 id 重复，请重新导入`；`errCount=1`、`suCount=1`、`rpeatCount=0`。

(b) 完全相同行：
```
200,开发者,100,X,商户A,开发者A
200,开发者,100,X,商户A,开发者A
```
预期：首条导入；第二条失败原因=`三方 id+外部 id 重复，请重新导入`（验证不再静默丢弃）；`rpeatCount=0`、`errCount=1`、`suCount=1`。

(c) 不同类型同 [三方ID+外部ID]：
```
200,开发者,100,X,商户A,开发者A
300,平台,100,X,商户B,平台A
```
预期：第二条失败原因=`三方 id+外部 id 重复，请重新导入`（严格 2 字段，不区分类型）。

(d) DB 已存同外部ID 关联其他商户：先在 DB 存在 `DevID=100, ThirdPartyCode=X, ShopID=400`，再上传 `200,开发者,100,X`。
预期：失败原因=`此开发者的外部ID已关联其他商户。`（保留的 DB 校验）。

(e) 全部合法且无重复：
预期：`errCount=0`、`addCount=全部`、`rpeatCount=0`。

- [ ] **Step 6: 提交**

```bash
git add Mc.OpenPlatform.MP.WebSite/Controllers/ImportController.cs
git commit -m "feat: 导入商户外部ID按[三方ID+外部ID]判重并报错

Co-Authored-By: Claude <noreply@anthropic.com>"
```

---

### Task 2: 弹窗商户下拉含冻结等全部状态商户

**Files:**
- Modify: `Mc.OpenPlatform.MP.WebSite/Views/ThirdParty/ShopCodeManage.cshtml:183-192`（ddl_ShopAdd）与 `:273-282`（ddl_ShopUpdate）

**Interfaces:**
- Consumes: `ViewBag.ShopListAll`（`MPResponse<List<Mc.Mall.Entity.Shop>>`，已由 `ThirdPartyController.ShopCodeManage` 第 80 行 `GetShopAll(MallID, false)` 提供）；`Mc.OpenPlatform.Enum.EnumExt.Description_OP(Status)`。
- Produces: 无。

- [ ] **Step 1: 修改新增弹窗 `ddl_ShopAdd` 数据源与选项文本**

把以下原文（第 183-192 行）：

```cshtml
                                        <select id="ddl_ShopAdd" class="form-control select2me">
                                            <option value="">请选择商户</option>
                                            @if (shopList.Code == Mc.OpenPlatform.MP.Code.MPCode.Success && shopList.Data != null && shopList.Data.Count > 0)
                                            {
                                                foreach (var item in shopList.Data)
                                                {
                                                    <option value="@item.ID">@item.Name (@item.ID)</option>
                                                }
                                            }
                                        </select>
```

替换为：

```cshtml
                                        <select id="ddl_ShopAdd" class="form-control select2me">
                                            <option value="">请选择商户</option>
                                            @if (shopListAll.Code == Mc.OpenPlatform.MP.Code.MPCode.Success && shopListAll.Data != null && shopListAll.Data.Count > 0)
                                            {
                                                foreach (var item in shopListAll.Data)
                                                {
                                                    string status = Mc.OpenPlatform.Enum.EnumExt.Description_OP(item.Status);
                                                    <option value="@item.ID">@item.Name (@item.ID-@status)</option>
                                                }
                                            }
                                        </select>
```

- [ ] **Step 2: 修改修改弹窗 `ddl_ShopUpdate` 数据源与选项文本**

把以下原文（第 273-282 行）：

```cshtml
                                        <select id="ddl_ShopUpdate" class="form-control select2me" disabled="disabled">
                                            <option value="">请选择商户</option>
                                            @if (shopList.Code == Mc.OpenPlatform.MP.Code.MPCode.Success && shopList.Data != null && shopList.Data.Count > 0)
                                            {
                                                foreach (var item in shopList.Data)
                                                {
                                                    <option value="@item.ID">@item.Name (@item.ID)</option>
                                                }
                                            }
                                        </select>
```

替换为：

```cshtml
                                        <select id="ddl_ShopUpdate" class="form-control select2me" disabled="disabled">
                                            <option value="">请选择商户</option>
                                            @if (shopListAll.Code == Mc.OpenPlatform.MP.Code.MPCode.Success && shopListAll.Data != null && shopListAll.Data.Count > 0)
                                            {
                                                foreach (var item in shopListAll.Data)
                                                {
                                                    string status = Mc.OpenPlatform.Enum.EnumExt.Description_OP(item.Status);
                                                    <option value="@item.ID">@item.Name (@item.ID-@status)</option>
                                                }
                                            }
                                        </select>
```

> 两个 `<select>` 因 `id` 与 `disabled` 属性不同，old_string 各自唯一，可分别精确匹配。内层 `@if` 块两者文本相同，不要单独对 `@if` 块做 replace_all——必须连同外层 `<select ...>` 一起替换。

- [ ] **Step 3: 编译验证**

Run: `dotnet build Mc.OpenPlatform.MP.WebSite/Mc.OpenPlatform.MP.WebSite.csproj`
Expected: 成功，0 error（Razor 视图编译随项目一起进行）。

- [ ] **Step 4: 手工测试**

访问 `https://open.mp-t.mallcoo.cn/ThirdParty/ShopCodeManage/?mallID=10008&groupID=4`：

(a) 新增弹窗：点"新增"，商户下拉应包含冻结(状态文本"禁用")与删除(状态文本"删除")商户，选项形如 `某商户 (10008-禁用)`。
(b) 修改弹窗回显：在列表中选一条其商户为冻结的记录点"编辑"，`ddl_ShopUpdate` 应能回显该冻结商户（旧逻辑因选项不存在无法回显）。
(c) 搜索下拉（回归）：`ddl_Shop` 仍为全部商户，含状态文本，行为不变。

- [ ] **Step 5: 提交**

```bash
git add Mc.OpenPlatform.MP.WebSite/Views/ThirdParty/ShopCodeManage.cshtml
git commit -m "feat: 新增/修改弹窗商户下拉含冻结等全部状态商户

Co-Authored-By: Claude <noreply@anthropic.com>"
```

---

### Task 3（可选）: 移除改后未使用的 ShopList

> 仅在 Task 2 完成后执行；可跳过。Task 2 把两个弹窗改为 `shopListAll` 后，`ViewBag.ShopList` 与视图变量 `shopList` 不再被引用。移除可避免一次多余的 `GetShopAll(MallID, true)` DB 查询。

**Files:**
- Modify: `Mc.OpenPlatform.MP.WebSite/Controllers/ThirdPartyController.cs:79`
- Modify: `Mc.OpenPlatform.MP.WebSite/Views/ThirdParty/ShopCodeManage.cshtml:11`

**Interfaces:** 无。

- [ ] **Step 1: 确认 `shopList` 已无引用**

在 `ShopCodeManage.cshtml` 全文搜索 `shopList.`（注意不含 `shopListAll`）。预期：除第 11 行声明外，无其它引用（Task 2 已把两处改为 `shopListAll`）。若有残留引用，停止本任务并修正。

- [ ] **Step 2: 移除控制器中的 `ViewBag.ShopList` 赋值**

对 `ThirdPartyController.cs`，删除第 79 行：

```csharp
            ViewBag.ShopList = await spService.GetShopAll(MallID,true);//仅正常状态
```

保留第 80 行 `ViewBag.ShopListAll`。

- [ ] **Step 3: 移除视图中的 `shopList` 变量声明**

对 `ShopCodeManage.cshtml`，删除第 11 行：

```csharp
    var shopList = (MPResponse<List<Mc.Mall.Entity.Shop>>)ViewBag.ShopList;
```

保留第 12 行 `shopListAll` 声明。

- [ ] **Step 4: 编译验证**

Run: `dotnet build Mc.OpenPlatform.MP.WebSite/Mc.OpenPlatform.MP.WebSite.csproj`
Expected: 成功，0 error。若报 `shopList` 未定义，说明仍有残留引用，回到 Step 1 排查。

- [ ] **Step 5: 手工回归**

访问 ShopCodeManage 页面，确认页面正常加载、搜索与两个弹窗下拉正常。

- [ ] **Step 6: 提交**

```bash
git add Mc.OpenPlatform.MP.WebSite/Controllers/ThirdPartyController.cs Mc.OpenPlatform.MP.WebSite/Views/ThirdParty/ShopCodeManage.cshtml
git commit -m "chore: 移除未使用的 ViewBag.ShopList

Co-Authored-By: Claude <noreply@anthropic.com>"
```

---

## 自检

- **Spec 覆盖**：spec 4.1（ImportController 三处改动）→ Task 1 Step 1-3；spec 4.2（两弹窗 + 可选移除）→ Task 2 + Task 3；spec 第 7 节测试场景 → Task 1 Step 5 / Task 2 Step 4。无遗漏。
- **占位符**：无 TBD/TODO；所有代码块为可直接套用的完整原文。
- **类型/命名一致性**：判重键统一为 `item.ThirdPartyCode + "|" + item.ExternalID`；`seenKeys` 声明与使用一致；视图统一用 `shopListAll` + `Description_OP(item.Status)`。
