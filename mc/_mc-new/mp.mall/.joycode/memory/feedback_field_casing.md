---
name: cshtml 转 njk 页面字段大小写约定
description: 前后端分离改造中，njk 模板与 mock 数据的字段命名必须与原 cshtml/实体属性保持一致（PascalCase），不得自行转为 camelCase
type: feedback
---

njk 模板变量与 mock 数据字段必须与参考 cshtml 中使用的实体属性名完全一致（如 {{ item.UserID }}、{{ item.AgreementVersionName }}、PascalCase 大写开头），不要转成 camelCase。

**Why:** 用户明确纠正过一次（GroupPrivacyAgreementAuthList 页面）：接口真实返回的是 .NET 实体 JSON（PascalCase），模板修正后需与真实后端数据结构对齐，避免前后端联调时字段对不上。

**How to apply:** 在 mp.mall 项目做 cshtml → njk 转换或新建/修正 mock 接口时，mock 返回字段与 njk 模板字段一律沿用 cshtml 中引用的实体属性原名（含大小写），仅扩展字段（如枚举描述 DataSourceDesc）沿用 PascalCase 风格命名。