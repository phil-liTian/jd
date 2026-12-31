# 项目开发记录

## 2026年4月7日

### 任务：在商户编辑页面添加"恢复原色"功能

#### 文件修改：
1. **EditV2.cshtml** (`Mc.Mall.MP/Mc.Mall.MP/Mc.Mall.MP.WebSite/Views/Shop/EditV2.cshtml`)
   - 在角标底色输入框旁边添加了"恢复原色"按钮
   - 按钮ID: `btnResetConerColor`
   - 按钮样式：`class="btn blue"`，高度34px
   - 位置：第747-764行（角标底色区域）
   - 按钮位置调整：将"恢复原色"按钮移至input-group内部，紧靠"选择颜色按钮"右侧（第760-764行）
   - 按钮间距：在外层div添加padding-left:10px，使按钮距离左侧颜色控件10px

2. **editv2.js** (`Mc.Mall.MP/Mc.Mall.MP/Mc.Mall.MP.WebSite/assets/scripts/shop/editv2.js`)
   - 添加了"恢复原色"按钮的点击事件处理逻辑（第457-461行）
   - 功能：清空`ConerColor`输入框的值，重置颜色预览（仅页面修改，不立即提交）

#### 功能说明：
- 点击"恢复原色"按钮后，会清空角标底色字段
- 颜色预览区域会被重置为空
- 仅页面级修改，不立即提交数据，等待统一表单提交时一起保存
- "恢复原色"按钮紧靠颜色预览按钮，并保持10px间距，用户体验更佳

#### 技术细节：
- 使用了jQuery事件绑定
- 保持了与现有代码风格的一致性
- 使用table-cell布局实现按钮对齐和间距控制

## 2026年5月15日

### 任务：在用户协议设置页面自定义协议弹窗中添加"是否为通信短信息协议"开关

#### 文件修改：
1. **UserAgreementEdit.cshtml** (`Mc.Mall.MP/Mc.Mall.MP/Mc.Mall.MP.WebSite/Views/Agreement/UserAgreementEdit.cshtml`)
   - 在自定义协议弹窗中"授权后才可登录"字段上方添加了"是否为通信短信息协议"开关
   - 开关ID: `CustomIsSmsAgreement`，name: `CustomIsSmsAgreement`
   - 使用与其他开关一致的 `make-switch` 样式
   - 提示文案：开启后，该协议将标记为通信短信息协议
   - 在 `customAgreementListArr.push` 数据初始化中添加了 `IsSmsAgreement` 字段

2. **useragreementedit.js** (`Mc.Mall.MP/Mc.Mall.MP/Mc.Mall.MP.WebSite/assets/scripts/agreement/useragreementedit.js`)
   - 保存逻辑：在 `btnConfirm` 点击事件中添加了 `IsSmsAgreement` 字段的处理（将 `CustomIsSmsAgreement` 开关值映射为布尔值）
   - 新增初始化：新增协议时将 `CustomIsSmsAgreement` 开关默认设为关闭
   - 编辑回显：查看/编辑协议时根据 `elem.IsSmsAgreement` 值设置开关状态
   - init函数：添加了 `IsSmsAgreement` 字段的字符串到布尔值转换（"True" -> true）

#### 功能说明：
- 新增自定义协议时，"是否为通信短信息协议"开关默认为关闭状态
- 编辑查看时，会根据数据正确回显开关状态
- 保存时将开关状态作为布尔值存入 `IsSmsAgreement` 字段
- 后端实体类 `CustomAgreement` 需要同步添加 `IsSmsAgreement` 属性以完成数据持久化

### 任务：在实体类和Controller中添加IsSmsAgreement字段的持久化支持

#### 文件修改：
1. **CustomAgreement.cs** (`d:\work\Mallcoo.SharedModel\source\Mc.Entity\Mc.ClientUser.Entity\CustomAgreement.cs`)
   - 在 `IsPrivacy` 属性后添加了 `IsSmsAgreement` 布尔属性（第59-62行）

2. **GroupCustomAgreement.cs** (`d:\work\Mallcoo.SharedModel\source\Mc.Entity\Mc.ClientUser.Entity\GroupCustomAgreement.cs`)
   - 在 `IsPrivacy` 属性后添加了 `IsSmsAgreement` 布尔属性（第59-62行）

3. **AgreementController.cs** (`Mc.Mall.MP/Mc.Mall.MP/Mc.Mall.MP.WebSite/Controllers/AgreementController.cs`)
   - 在 `DoUserAgreementSave` 方法中构造 `CustomAgreement` 对象时，添加了 `IsSmsAgreement=t.IsSmsAgreement` 赋值

4. **GroupAgreementController.cs** (`Mc.Mall.MP/Mc.Mall.MP/Mc.Mall.MP.WebSite/Controllers/GroupAgreementController.cs`)
   - 在 `DoUserAgreementSave` 方法中构造 `GroupCustomAgreement` 对象时，添加了 `IsSmsAgreement=t.IsSmsAgreement` 赋值

#### 技术细节：
- MongoDB存储，使用 `[BsonIgnoreExtraElements]` 特性，新增字段向后兼容
- JSON反序列化时自动映射前端传递的 `IsSmsAgreement` 值到实体对象
- 集团层的视图和JS如有需要可后续同步修改

## 2026年6月9日

### 任务：商户新增/编辑页面新增 AI 消费助手卡片配置模块

#### 文件修改：
1. **Shop.cs** (`d:\work\Mallcoo.SharedModel\source\Mc.Entity\Mc.Mall.Entity\Mall\Shop.cs`)
   - Shop 类新增属性 `AiAssistantConfig AiAssistantConfig`（L228-L231）
   - 文件末尾新增 `AiAssistantConfig` 类，包含：`ChannelType`（渠道类型，1=大众点评）、`AppID`（选填）、`Url`（选填）
   - 使用 `[BsonIgnoreExtraElements]`，MongoDB 向后兼容

2. **EditV2.cshtml** (`Mc.Mall.MP/Mc.Mall.MP/Mc.Mall.MP.WebSite/Views/Shop/EditV2.cshtml`)
   - 在核销口令区块之后、form-body 结束之前（第 854 行）新增 AI 消费助手 UI 区块
   - 包含大众点评渠道标题、AppID 输入框（id: `AiDianPingAppID`）、调用URL 输入框（id: `AiDianPingUrl`）、辅助说明文字
   - 回显逻辑：`shop.AiAssistantConfig != null ? shop.AiAssistantConfig.AppID : ""`

3. **EditV2WithService.cshtml** (`Mc.Mall.MP/Mc.Mall.MP/Mc.Mall.MP.WebSite/Views/Shop/EditV2WithService.cshtml`)
   - 同 EditV2.cshtml，在对应位置新增相同 AI 消费助手 UI 区块

4. **editv2.js** (`Mc.Mall.MP/Mc.Mall.MP/Mc.Mall.MP.WebSite/assets/scripts/shop/editv2.js`)
   - 在 postData 函数中，`rqData` 构建之前（第 61-65 行）手动组装 `formData.AiAssistantConfig` 嵌套对象
   - `ChannelType` 固定为 1（大众点评），AppID/Url 从对应 input 读取

#### 功能说明：
- 本期仅支持大众点评一个渠道，ChannelType=1 标识渠道类型，后续扩展时不需要改实体结构
- AppID 和调用 URL 均为选填
- Controller（DoEdit）无需改动，JSON 反序列化自动映射嵌套对象
- editv2.js 的 serializeObject() 无法自动处理嵌套对象，因此手动组装

## 2026年6月9日（续）

### 任务：商户列表 Excel 导入/导出增加 AiAssistantConfig 三个字段

#### 文件修改：
1. **ShopController.cs** - `GetShopExcelDataTable` 导出方法
   - 新增 3 列定义：`AiChannelType`、`AiAppID`、`AiUrl`（ShelfOff 列之后）
   - 新增 3 列标题：AI消费助手渠道类型、AI消费助手AppID、AI消费助手调用URL
   - 新增 3 列数据填充：从 `shop.AiAssistantConfig` 读取（null 安全）

2. **ShopController.cs** - `UploadExcelUpdateShop` 批量更新导入
   - 在 ServiceAreaName 解析之后、`sb.Length == 0` 检查之前，新增 AiChannelType、AiAppID、AiUrl 三列的解析逻辑
   - ChannelType 为整型解析，AppID/Url 为字符串直接赋值
   - 使用 `CheckNotNull` 判断列是否存在，兼容旧模板

3. **ServiceController.cs** - `UploadExcelShop` 新增导入
   - 在 MainID 解析之后，新增 AiChannelType、AiAppID、AiUrl 三列的解析逻辑
   - 在更新已有商户的赋值段中新增 `nShop.AiAssistantConfig = item.AiAssistantConfig`

#### 说明：
- List.cshtml 页面本身无需修改，导入导出功能入口及 JS 不变
- Excel 模板文件（`/Templet/商户数据导入模板1.xls`、`/Templet/商户数据更新导入模板.xls`）需手动更新，增加 3 列
- 使用 `CheckNotNull`/`!string.IsNullOrEmpty` 兼容旧模板（无这三列时不会报错）