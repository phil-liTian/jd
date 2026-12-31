---
name: 商户列表页面说明
description: List.cshtml 是商户列表页，包含查询、导入导出功能的入口及对应代码位置
type: project
---

商户列表页：`Views/Shop/List.cshtml`，Controller：`ShopController`

**页面功能与代码对应：**
- Excel导入商户：链接到 `ShopController.Excel()` → 视图 `Views/Shop/Excel.cshtml` → JS调用 `ServiceController.UploadExcelShop()`（L1150）
- 批量更新商户：链接到 `ShopController.ExcelUpdate()` → 视图 `Views/Shop/ExcelUpdate.cshtml` → JS调用 `ShopController.UploadExcelUpdateShop()`（L1756）
- Excel导出商户：`ShopController.DownSearchExcel()`（L1230）→ `GetShopExcelDataTable()`（L1300）生成 DataTable
- 下载导入模板：静态文件 `/Templet/商户数据导入模板1.xls`
- 下载批量更新模板：静态文件 `/Templet/商户数据更新导入模板.xls`

**导出列定义位置（ShopController.cs）：**
- 列定义：L1302-L1332
- 列标题行：L1334-L1365
- 列数据填充：L1388-L1529

**UploadExcelShop（新增导入，ServiceController.cs）末尾赋值段：** L1820-L1853，`nShop.XxxField = item.XxxField` 逐字段赋值

**Why:** 商户列表页 Excel 导入/导出多次涉及新字段同步，需要快速定位三处代码
**How to apply:** 新增字段时，同步修改 GetShopExcelDataTable（导出）、UploadExcelUpdateShop（批量更新导入）、UploadExcelShop（新增导入）三处