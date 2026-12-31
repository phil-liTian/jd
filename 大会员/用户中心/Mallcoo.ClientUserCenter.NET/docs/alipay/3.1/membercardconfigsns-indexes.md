# MemberCardConfigSNS 3.1 索引

2026-11-02 当前索引以 [11-数据库索引完整清单.md](11-数据库索引完整清单.md) 第 7 表为准，配套定义见 [scripts/alipay31-indexes.js](scripts/alipay31-indexes.js)。应用启动不会自动创建索引。

本次仅补齐项目模板部分唯一索引：

- 键：`{MallID:1, SNSType:1, CardVersion:1, MemberCardConfigID:1}`
- `unique:true`
- 过滤：`{SNSType:6, CardVersion:31, MemberCardConfigID:0, IsDeleted:false}`
- 名称：`ux_mall_alipay_project_template`

它保证每商场只有一个未删除的支付宝 3.1 项目模板，同时支持项目模板精确读取。创建前核对过滤范围内的重复键；已有正常 31 模板不需要清空，软删除记录也不纳入上述约束。

其他等级模板、按模板 ID 读取及跨版本列表，复用既有商场/平台查询索引，在商场范围内过滤。本次不再默认新增版本、软删除或列表组合索引；已有可复用索引保留。
