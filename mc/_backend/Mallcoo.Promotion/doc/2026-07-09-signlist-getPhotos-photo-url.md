# signlist.js getPhotos 方法图片地址判断调整

## 修改原因
`getPhotos` 方法在处理图片数组时，原逻辑仅对 `jsonPhotos[k] == ""` 的空字符串做了兜底处理，未覆盖 `undefined` 与 `null` 的情况；同时部分图片地址为完整外链（包含 `//i1`），原逻辑统一走 `App.getNewImage` 拼接，会导致外链地址被错误截断拼接，无法正确显示。

## 修改内容
文件：`source-net6/Mc.Promotion.MP/Mc.Promotion.MP.WebSite/wwwroot/assets/scripts/activity/signlist.js`
位置：`getPhotos` 方法内 `for (var k in jsonPhotos)` 循环（约 478 行起）

1. 空值兜底条件由 `jsonPhotos[k] == ""` 扩展为 `jsonPhotos[k] == "" || jsonPhotos[k] == undefined || jsonPhotos[k] == null`，统一替换为默认占位图。
2. 新增外链判断：当 `jsonPhotos[k]` 中包含 `//i1` 时，`src` 直接等于 `jsonPhotos[k]`，跳过 `App.getNewImage` 的截断拼接逻辑；否则维持原有 `App.getNewImage` 处理流程。

## 涉及文件
- `source-net6/Mc.Promotion.MP/Mc.Promotion.MP.WebSite/wwwroot/assets/scripts/activity/signlist.js`（约 478-490 行）

## 测试建议
- 构造 `photos` JSON 数据，分别包含：空字符串、`null`、`undefined`（缺失字段）、`//i1` 开头的外链地址、正常相对路径地址，验证：
  - 空值/null/undefined 均回退到默认占位图 `sp_mall/82de37a0-db14-4c23-aca9-58900758c2e7.jpg`。
  - 包含 `//i1` 的地址直接作为 `src` 原样展示。
  - 正常相对路径仍按 `App.ImgBaseURL + App.img_folder + "/" + newImg` 拼接展示。
