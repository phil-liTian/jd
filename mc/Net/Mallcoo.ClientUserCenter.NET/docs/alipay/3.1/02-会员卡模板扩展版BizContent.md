# 支付宝会员卡 3.1 —— 会员卡模板扩展版 BizContent（子需求）

| 项目 | 内容 |
| --- | --- |
| 文档版本 | v0.1（初版，待评审） |
| 编写日期 | 2026-10-09 |
| 父需求 | [`01-后台配置改造开发需求.md`](01-后台配置改造开发需求.md) §5.2.5 模板创建 / 修改 |
| 需求范围 | 3.1 合并模板调用 `alipay.marketing.card.template.create` / `modify` 时的扩展版 BizContent |
| 明确排除 | 基础版 BizContent、开卡 SPI 实现、开卡 / 改卡 / 删卡 BizContent、`CardFormTemplateSet` 表单模板 |
| 现有组装 | [`AlipayHelper.MemberCardConfigDto`](../../../source/Mc.ClientUser.Service/Mc.ClientUser.ThirdPartAgentOnline/AlipayHelper.cs) |

---

## 1. 结论

3.1 合并模板走支付宝文档的**扩展版**，不走基础版。卡号展示、信息栏、自定义入口、卡行动点都只在扩展版里，与父需求 §5.2.4 保留的卡详情配置一致。按最终业务要求，3.1 创建、修改均不传可选的 `open_card_conf`。

3.0 已经是扩展版组包，但是**一个卡样一份 BizContent**。3.1 改为**一个项目一份**：卡面用统一背景图和统一卡 title，全部有效会员等级写入 `card_level_conf`。

创建与修改必须使用同一场景，字段才能对齐：

| 接口 | 场景 | scene |
| --- | --- | --- |
| `alipay.marketing.card.template.create` | 扩展版 | `1529c3090a7b4db99164667a0b22dcaa` |
| `alipay.marketing.card.template.modify` | 扩展版 | `c76bbe273e3b471bbba690c624b9ed86` |

修改接口若打开 `scene=692a39a5ad9e45d4899177a7ec9cf68e`，看到的是基础版，不能作为 3.1 修改请求的字段依据。

扩展版请求不包含 `access_version`、`template_form_config`。开卡字段继续走现有 `CardFormTemplateSet`。

---

## 2. 调用时机

沿用父需求 §5.2.5：

| 场景 | 接口 | BizContent |
| --- | --- | --- |
| 项目级模板记录不存在 | 创建 | 扩展版创建字段，请求中不带 `template_id` |
| 项目级模板记录已存在 | 修改 | 扩展版修改字段，请求中带已保存的 `template_id` |

创建成功后，响应里的 `template_id` 在同一次保存流程内写入项目级 `MemberCardConfigSNS.RefID`。修改时 `RefID` 不变。

---

## 3. `template_id` 的位置

| 接口 | 所在位置 | 规则 |
| --- | --- | --- |
| 创建 | 响应参数 | 请求 BizContent 不传。支付宝返回后回填 `RefID` |
| 修改 | 请求必填 | 取已保存的 `RefID`，指定要修改的模板。3.0 修改已按此传递 |

---

## 4. 相对 3.0 的字段变化

### 4.1 3.1 新增或改为必填

旧版公开的模板创建文档里，只有下面两项是这次才出现、或从可选改为必填的：

| 字段 | 3.0 | 3.1 扩展版 | 说明 |
| --- | --- | --- | --- |
| `spi_app_id` | 文档无此参数，组包未传 | 创建、修改在接入版本为 3.1（极速版）时必须传。最长 32 | 实现 `spi.alipay.user.opencard.get` 的 app_id。第三方代理可填服务商或商家 appId；直连只能填商家自己的 appId。父需求排除的是开卡 SPI **实现**，模板请求仍须带上该 appId。取值来源见 §7 |
| `template_style_info.brand_name` | 文档为可选，组包未传 | **创建必填**，最长 100；**修改可选** | 品牌商名称，取商场名称，放在 `template_style_info` 内，与最长 10 的 `card_show_name` 分开 |

### 4.2 旧文档已有、3.0 未传、3.1 必须补上

| 字段 | 旧文档 | 3.1 要求 |
| --- | --- | --- |
| `request_id` | 已是必填，最长 32 | 创建、修改均由现有 OP `CardTemplateCreate` / `CardTemplateModify` 转发时生成，用户中心不重复传。最终发给支付宝的 JSON 中必须仅有一个该字段 |
| `card_level_conf` | 已有，数组本身可选 | 合并模板必须传。一项对应一个有效会员等级。扩展版中只要传入该数组，子字段全部必填，见 §5.2 |

### 4.3 沿用 3.0，只改数据来源

| 字段 | 必填 | 3.1 取值 |
| --- | --- | --- |
| `card_type` | 仅创建必填 | 固定 `OUT_MEMBER_CARD`。修改请求无此字段 |
| `biz_no_suffix_len` | 创建必填，修改可选 | 继续传 `"30"`（长度上限 2，取值合法） |
| `write_off_type` | 创建、修改必填 | `CardNoShowWays`：1 → `qrcode`，2 → `barcode` |
| `template_style_info.card_show_name` | 必填，最长 10 | 商场名称或 `DiyCardTitle`，不再用各等级卡样名。对应父需求 T-2 |
| `template_style_info.logo_id` | 必填 | 继续上传商场 Logo 后取图片 id。1M 以内，bmp/png/jpeg/jpg/gif，不小于 500×500 正方形 |
| `template_style_info.background_id` | 必填 | 上传 `UnifiedBackgroundImage` 后取图片 id，不再用各等级 `MemberCardConfig.Photo`。2M 以内，bmp/png/jpeg/jpg/gif，不小于 1020×643，不得圆角、不得拉伸。对应父需求 T-1 |
| `template_style_info.bg_color` | 必填 | 继续固定 `rgb(55,112,179)` |
| `column_info_list` | 文档标必填 | 有信息栏或自定义入口才传；积分 `POINT`、等级 `LEVEL` 保持静态信息，自定义入口保留 `openWeb`，`more_info.url` 按 §4.4 转为完整的小程序跳转链接 |
| `field_rule_list` | 扩展版创建、修改均必填 | 沿用固定项：`field_name=Balance`，`rule_name=ASSIGN_FROM_REQUEST`，`rule_value=Balance`；修改时保留相同规则，不能因描述“不支持修改该内容”而省略必填字段 |
| `card_action_list` | 可选 | 保留卡行动点配置，`text` 最长 6；3.1 使用 `url_type=miniAppUrl` 与 `mini_app_url`，不再传行动点 `url`，详见 §4.4 |
| `open_card_conf` | 可选 | 3.1 创建、修改均不传整个对象，也不传其 `open_card_source_type`、`source_app_id`、`open_card_url` 子字段 |
| `shop_ids` | 可选 | 3.1 模板保存不传；OP 授权记录的 `AliMallID` 是口碑商圈 mallid，不作为支付宝门店 ID 使用 |

`template_style_info.color` 官方已废弃。3.0 仍传 `rgb(55,112,179)`，3.1 停止传递。

页面上传仍按父需求只收 PNG / JPG，比支付宝允许的 bmp、gif 更严。尺寸与大小上限采用本节官方约束。

### 4.4 3.1 模板链接

3.1 项目级模板创建、修改均转换链接，但卡行动点和自定义栏位使用不同的支付宝字段。3.0 等级模板继续使用原链接。

| 字段 | 3.1 取值 |
| --- | --- |
| `card_action_list[].url_type` | 固定 `miniAppUrl` |
| `card_action_list[].mini_app_url.mini_app_id` | 目标支付宝小程序 AppID，按商场调用现有 OP `GetAppIDAsync`，指定 `PlatForm=Ali`、`AppType=Mini` |
| `card_action_list[].mini_app_url.mini_page_param` | 指定页面，目标为 `v/index/index`；可选，文档长度上限 256，不填跳首页 |
| `card_action_list[].mini_app_url.mini_query_param` | 商户自定义字符串，可选，修改文档长度上限 256；值以 `query` 为参数名提交至页面，并非直接展开为 `url` 参数 |
| `card_action_list[].url` | 不传；不能同时保留旧 URL 跳转参数 |
| `column_info_list[].more_info.url` | `alipays://platformapi/startapp?appId={小程序AppID}&page={URL编码后的小程序页面路径}` |

原地址来自现有 Mall SDK `GetSysfunctionUrlList`。沿用 `//` 地址补 `http:` 的规则。原 H5 URL 作为内层 `url` 参数时需 URL 编码，避免 `&` 被拆为其他参数、原有 `%2F` 提前解码或片段丢失。

页面与自定义传参是独立字段。例如双方约定 `mini_query_param` 使用 `url={URL编码后的原H5 URL}` 时，字段拆分如下。此值会作为页面的 `query` 参数传入，承接页需要解析 `options.query`，再取内层 `url`；接口没有承诺自动将它展开成 `options.url`。

```json
{
  "code": "停车缴费",
  "text": "停车缴费",
  "url_type": "miniAppUrl",
  "mini_app_url": {
    "mini_app_id": "2021001234567890",
    "mini_page_param": "v/index/index",
    "mini_query_param": "url=https%3A%2F%2Fm.mallcoo.cn%2F10001%2Fparking%3Fa%3D1%26b%3D2"
  }
}
```

当前 `AliPayProjectTemplateSaver` 仍将 `v/index/index?url={编码后的H5 URL}` 整体放入 `mini_page_param`，没有传 `mini_query_param`。官方字段说明只将前者描述为指定页面，未明确保证该字段携带查询串的行为；此组包方式尚未完成支付宝跳转验证，不能据本地 URL 解析测试认定平台支持。当前仓库不包含小程序承接页源码；需确认承接页是否支持 `options.query`，再决定服务端拆分与小程序的同步调整，避免只读取 `options.url` 的页面丢失目标地址。

自定义栏位的 `more_info` 没有 `url_type` / `mini_app_url` 字段，因此保留 `operate_type=openWeb`，在 `url` 中使用完整的支付宝小程序 scheme。作为 scheme 的 `page` 参数时，再对整个 `v/index/index?url=...` 做一次 URL 编码；还原外层 `page` 后，再解析内层 `url` 得到原 H5 地址。积分、等级等 `staticinfo` 栏位不新增链接。

目标小程序 AppID 单独查询，不复用会员卡 `spi_app_id`，两者可能来自不同应用。没有自定义入口和行动点时不查询小程序；配置了链接但查不到小程序 AppID 或 OP 查询失败时，不继续推送模板。此转换只发生在 `AliPayProjectTemplateSaver` 的 3.1 推送组包中，不回写功能链接，不改变配置的生效版本。

2026-10-29 重新核对支付宝官方[创建接口扩展版](https://opendocs.alipay.com/open/03sx80?scene=1529c3090a7b4db99164667a0b22dcaa)和[修改接口扩展版](https://opendocs.alipay.com/open/e3227c82_alipay.marketing.card.template.modify?scene=c76bbe273e3b471bbba690c624b9ed86)：两者均列出 `mini_app_id`、`mini_page_param`，修改文档另列 `mini_query_param` 并明确以 `query` 为参数名提交。当前创建扩展版文档未列出 `mini_query_param`，支付宝[官方 Java SDK 的 TemplateActionMiniAppUrlDTO](https://github.com/alipay/alipay-sdk-java-all/blob/master/v2/src/main/java/com/alipay/api/domain/TemplateActionMiniAppUrlDTO.java) 则包含该字段及同样的传参说明；创建接口是否接受该字段仍需 OP 或支付宝联调确认，不能仅因文档未列出就判定不支持。实际卡包跳转和承接页参数读取均待联调。

---

## 5. `card_level_conf` 子字段

扩展版传入 `card_level_conf` 时，每一项的下列字段都必填。这些子字段在旧文档里已经是必填，不是 3.1 新参数。

| 字段 | 长度 | 规则 |
| --- | --- | --- |
| `level` | 64 | 会员级别。必须与开卡接口 `card_ext_info.level` 使用同一值 |
| `level_show_name` | 64 | 会员级别显示名称 |
| `level_icon` | 64 | 等级图标的图片 id。文档说明暂不在用户端展示，扩展版仍必填。当前复用已上传的商场 Logo，不再上传各卡样的 `Photo` |
| `level_desc` | 4000 | 会员级别描述 |

3.0 开卡把 `mallcard.CardTitle` 写入 `card_ext_info.level`。3.1 的 `card_level_conf.level` 必须与该值一致。当前 `level`、`level_show_name`、`level_desc` 均取有效卡样的 `Title`，`level_icon` 复用商场 Logo。卡面由项目统一的 `background_id` 决定，等级图标不用于切换卡面，也不为每名会员上传图片。

---

## 6. 组装规则

1. 一次卡详情保存只组一份扩展版 BizContent，覆盖该商场全部有效会员等级。
2. 项目级记录不存在时调用创建；已存在时调用修改，并带上 `template_id`。
3. 创建请求不传 `template_id`。创建成功后用响应中的 `template_id` 回填 `RefID`。
4. 模板创建或修改失败时，整次保存失败，不写入、不软删 `MemberCardConfigSNS`。与父需求 §5.2.5 一致。
5. 扩展版不传 `access_version`、`template_form_config`。
6. 创建请求不传顶层 `brand_name`；品牌名称在 `template_style_info.brand_name`。`biz_no_suffix_len` 仍是字符串 `"30"`，与官方 SDK 的字段类型一致。
7. 创建、修改的用户中心 BizContent 均不传 `request_id`，由 OP 在转发时统一补入，避免同名 JSON 属性。
8. 扩展版创建与修改均携带 `field_rule_list`，修改时沿用同一 Balance 规则。
9. OP 应用查询沿用正常、已激活且 `AuthAppId` 非空的会员卡应用优先、集团会员卡应用兜底的选择规则；本项目由 ISV 承接 SPI，`spi_app_id` 取所选授权记录的 `ISVAppID`。所选记录缺少服务商 AppID 时停止推送，不使用商户 `AuthAppId` 或其他授权记录的服务商 AppID。3.1 创建、修改均省略 `open_card_conf`，不读取领卡 H5 链接；该可选对象与必填的 `spi_app_id` 分别处理。
10. 3.1 模板保存不传 `shop_ids`，也不再为门店字段重复查询 OP 授权记录。
11. 3.1 创建、修改的模板组包统一使用与 3.0 相同的 `Newtonsoft.Json.JsonConvert.SerializeObject`。中文与链接中的 `&` 直接输出，双引号、反斜杠、换行仍保留必要的 JSON 转义。
12. 3.1 创建、修改的卡行动点使用 `url_type=miniAppUrl` 与 `mini_app_url`；自定义栏位 `more_info.url` 使用指向同一 `v/index/index?url=...` 承接页的完整小程序 scheme，详见 §4.4。3.0 等级模板保持原组包。

2026-10-23 参数修复依据：商场 10276 的 OP 实际发送日志显示 OP 在创建请求前插入了 `request_id`；用户中心重复传入该字段会产生同名 JSON 属性。品牌字段位置及图标用途核对了支付宝官方 SDK 的 [TemplateStyleInfoDTO](https://github.com/alipay/alipay-sdk-net-all/blob/master/v2/AlipaySDKNet/Domain/TemplateStyleInfoDTO.cs)、[TemplateCardLevelConfDTO](https://github.com/alipay/alipay-sdk-net-all/blob/master/v2/AlipaySDKNet/Domain/TemplateCardLevelConfDTO.cs) 和 [AlipayMarketingCardTemplateCreateModel](https://github.com/alipay/alipay-sdk-net-all/blob/master/v2/AlipaySDKNet/Domain/AlipayMarketingCardTemplateCreateModel.cs)。此处已修正初版将品牌字段放在顶层、认为创建请求 ID 未传的描述。

同日补充的 `//ALI/Card/CardTemplateModify` 日志（商场 10276，TraceID `6adb29dbf9c1d89000100001`）确认修改接口也在 BizContent 前插入 `request_id`：OP 生成的 `10,276_10,000,033` 与用户中心生成的 GUID 同时出现在最终请求中，支付宝返回 `40004_SYSTEM_ERROR`。修改路径现与创建一致，用户中心停止生成请求 ID。回归用例按照该日志模拟 OP 前置字段，逐项枚举 JSON 属性，验证创建和修改的最终请求均只有一个 ID；测试使用本地模拟，不证明重复字段是支付宝系统错误的唯一原因，仍须在 OP 环境复测。

2026-10-26 在线文档复核：商场 10276 的更新日志（TraceID `6adee849b6399ac000100001`）只有一个 `request_id`，仍返回 `40004_SYSTEM_ERROR`。用户提供的[修改接口页面](https://opendocs.alipay.com/open/e3227c82_alipay.marketing.card.template.modify?scene=692a39a5ad9e45d4899177a7ec9cf68e&pathHash=ef92c1a3)默认打开基础版；切换至 `scene=c76bbe273e3b471bbba690c624b9ed86` 扩展版后，`field_rule_list` 明确标为必选，修改示例也发送相同的 Balance 规则。SDK 的“不支持修改该内容”描述不能推出该字段可以省略，上一轮据此删除字段的改动已撤回。创建与修改均继续传递规则，并以回归测试固定该契约；`40004_SYSTEM_ERROR` 的具体原因仍未确认。

同日核对[创建模板接口的扩展版文档](https://opendocs.alipay.com/open/03sx80?scene=1529c3090a7b4db99164667a0b22dcaa)：`open_card_conf` 本身可选，用于门店等渠道的领卡 H5 入口；只有传入该对象时，`open_card_source_type`、`source_app_id`、`open_card_url` 才必填。按用户最终确认，3.1 创建、修改均不传整个对象，移除其开卡链接组装。3.1 保存也不传可选的 `shop_ids`，不再将口碑商圈 `AliMallID` 当作门店 ID。回归测试覆盖创建、修改请求中省略开卡配置和未提供的门店字段，并保留 `spi_app_id` 与固定 Balance 规则；实际 `40004_SYSTEM_ERROR` 是否消除仍须在 OP 环境复测。

2026-10-29 修正 SPI 应用来源：官方创建、修改文档要求 `spi_app_id` 为实现 `spi.alipay.user.opencard.get` 的应用 AppID，第三方代理可用服务商或商户应用，直连只能用商户应用。本项目的 SPI 由 ISV 在 OP 承接，因此取所选授权记录的 `ISVAppID`；OP SDK 对 `ISVAppID` 的定义是服务商 APPID，对 `AuthAppId` 的定义是授权商户 APPID。原先将 `AuthAppId` 直接用作 SPI 应用的取值已修正。`open_card_conf` 省略不影响 SPI 应用校验。开卡组件 `templateAppId` 则仍使用创建模板所属商户应用的 `AuthAppId`，不能跟随 SPI 字段改成服务商 AppID。回归测试使用不同的商户与服务商 AppID 验证创建、修改请求，并验证所选记录缺少服务商 AppID 时不替换为其他应用。

---

## 7. 待确认

| 编号 | 事项 | 影响 |
| --- | --- | --- |
| B-1 | 已落实：本项目 ISV 承接 SPI，从所选 OP 授权记录取 `ISVAppID` 作为 `spi_app_id`；商户应用按会员卡优先、集团会员卡兜底选择 | 3.1 创建、修改的 SPI 应用来源；组件 `templateAppId` 仍取商户 `AuthAppId` |
| B-2 | 已落实：`template_style_info.brand_name` 取商场名称，与卡面 title 分开 | 创建接口必填 |
| B-3 | 已落实：`level` 与 `level_show_name` 均取有效卡样 `Title`，与开卡等级同值 | `card_level_conf` 与后续开卡 |
| B-4 | 已落实：`level_icon` 复用已上传商场 Logo，`level_desc` 取卡样 `Title`，不再依赖各等级卡面图片 | 满足等级配置，模板保存只上传统一背景和商场 Logo |
