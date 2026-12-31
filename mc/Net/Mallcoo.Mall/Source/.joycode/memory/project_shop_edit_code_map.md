---
name: 商户编辑页面功能与代码对应关系
description: EditV2.cshtml 各页面字段与 Shop 实体字段、视图行号、JS 逻辑的映射，用于商户编辑相关需求开发时参考
type: project
---

商户新增/编辑页面核心信息：

**入口**：ShopController.EditV2(L524) / EditV2WithService(L606)，保存：DoEdit(L704) POST

**数据流**：ViewBag.Shop(Mc.Mall.Entity.Shop) → editv2.js form.serializeObject() + 手动补充复杂字段 → JSON.stringify → DoEdit 反序列化

**实体文件**：d:\work\Mallcoo.SharedModel\source\Mc.Entity\Mc.Mall.Entity\Mall\Shop.cs（外部 SharedModel 项目，MongoDB，BsonIgnoreExtraElements）

**ShopConfig 字段**（来自 ShopConfig 实体）：PasswordForVerify(核销口令 L833)、IsComment

**JS 特殊处理**（editv2.js）：
- TagList: split(",") 转数组
- Desc: XSS过滤+单独POST参数（从formData删除）
- ShopFloorString / isMallMap: 单独POST参数（从formData删除）
- TelphoneList: 从DOM手动组装对象数组
- IsSupportCarousel / IsComment: checkbox → boolean
- Photos: 从DOM .shopphoto .imgPhoto 手动收集
- 嵌套对象（如AiAssistantConfig）：serializeObject无法自动处理，须手动组装后赋给formData

**Why:** 多次商户编辑需求开发，需要快速定位字段与代码的对应位置
**How to apply:** 开发商户编辑相关需求时，直接查此映射，避免重复阅读大文件