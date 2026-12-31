# Mc.Promotion.MP.WebSite 前端 JavaScript 文档

## 概述

**位置:** `wwwroot/assets/scripts/`

**技术栈:**
- **jQuery** - DOM 操作和 AJAX
- **Bootstrap 3.x** - UI 组件（模态框、工具提示、下拉框）
- **Select2** - 增强型下拉选择
- **DateRangePicker** - 日期时间选择
- **DataTables** - 固定列表格
- **jQuery Validation** - 表单验证
- **xheditor** - 富文本编辑器
- **Uploadify/Uploadifive** - 文件上传
- **jsTree** - 分类树视图
- **Swiper** - 图片轮播
- **百度地图 API** - 地图集成

---

## 目录结构

```
wwwroot/assets/scripts/
├── app.js                              # 核心应用模块
├── mptools.js                          # 工具函数库
├── DataDict.js                         # 数据字典
├── baidumapinit.js                     # 百度地图集成
├── activity/
│   ├── activityedit.js                 # 活动/优惠编辑器
│   ├── signlist.js                     # 报名记录列表
│   ├── orderlist.js                    # 订单列表
│   ├── refundorderlist.js              # 退款订单列表
│   ├── merchantList.js                 # 商户活动列表
│   └── loadpage.js                     # 批量导入
├── promotion/
│   ├── mallpromlist.js                 # 优惠列表
│   ├── mallpromedit.js                 # 优惠编辑器
│   ├── promotioncategorylist.js        # 分类管理
│   ├── promotionsignfieldlist.js       # 报名字段管理
│   └── promotionreceivelist.js         # 领取记录
├── preferentialconfig/
│   ├── Index.js                        # 优惠配置列表
│   └── configedit.js                   # 配置编辑
└── goodvideov2/
    └── goodvideo.js                    # 视频上传组件
```

---

## 核心工具文件

### app.js - 核心应用模块

**用途:** 主应用核心，处理主题、布局、UI 组件和工具函数。

#### 主要函数

| 函数 | 说明 |
|------|------|
| `init()` | 初始化核心处理器（响应式、统一样式、侧边栏、模态框、工具提示） |
| `initAjax()` | AJAX 调用后重新初始化组件 |
| `blockUI(el)` | 显示元素加载遮罩 |
| `unblockUI(el)` | 移除加载遮罩 |
| `showTips(msg, time, callback)` | 显示 Toast 风格通知 |
| `uploadifive(...)` | 初始化 HTML5 文件上传组件 |
| `uploadify(...)` | 初始化 Flash 文件上传（降级方案） |
| `getNewImage(path, w, h)` | 处理图片路径用于 CDN 缩放 |
| `compareDateTime(start, end)` | 比较两个日期时间字符串 |
| `validateIdCard(obj)` | 验证中国身份证号 |
| `isPrice(value)` | 验证价格格式 |
| `imgLoad(url, callback)` | 预加载图片并返回尺寸 |

#### 配置属性

```javascript
App.img_folder = "sp_mall";           // 图片存储文件夹
App.UploadBaseURL = "";                // 上传服务 URL
App.ImgBaseURL = "";                   // 图片 CDN 基础 URL
App.PageSize = 10;                     // 默认分页大小
App.FullDefaultSrc = "";               // 默认占位图
App.UpLoadType = { 
    Album: 0, File: 1, Resource: 2, 
    WaterMarkPhoto: 3, Topic: 4, TopicImages: 5 
};
```

---

### mptools.js - 猫酷工具函数库

**用途:** 图片上传、表单操作、UI 操作的工具集合。

#### 主要函数

| 函数 | 说明 |
|------|------|
| `moveUpItem(list, index)` | 数组项上移 |
| `moveDownItem(list, index)` | 数组项下移 |
| `selectRadio(name, val, isTrig)` | 选择单选按钮并应用样式 |
| `getUploadPhotoTips(whType, w, h, mb)` | 生成上传图片要求文本 |
| `myUploadifive(imgName, w, h, whType, errTips, callback)` | 简化图片上传初始化 |
| `uploadifiveCustom(fileID, btnText, w, h, queueID, folder, fileType, fileSize, onComplete)` | 自定义文件上传（带大小限制） |
| `getDict(arr, field, repeatFunc)` | 从数组按字段创建字典 |
| `inputmaskHMS(str)` | 将时间掩码字符替换为零 |

---

### DataDict.js - 数据字典

**用途:** 下拉框、城市、区域、时间选项的静态数据字典。

#### 数据结构

| 变量 | 说明 |
|------|------|
| `StatusArray` | 状态值（-1: 已删除, 0: 冻结, 1: 正常） |
| `CityArray` | 中国城市代码和名称 |
| `District` | 区域代码映射到城市代码 |
| `HoursArray` | 小时 00-23 |
| `MinutesArray` | 分钟（5分钟间隔） |
| `ShopTypeArray` | 商户类型（1:普通, 2:餐饮, 3:影院, 4:KTV） |
| `IdentityTypeArray` | 用户类型（内部、单广场、单商户等） |

---

### baidumapinit.js - 百度地图集成

**用途:** 初始化和管理百度地图用于位置选择。

#### 主要函数

| 函数 | 说明 |
|------|------|
| `addMap(divControl, divMapData)` | 带控件初始化地图 |
| `overlaycomplete(e)` | 处理绘制覆盖物完成 |
| `setDefaultCity()` | 设置默认城市中心 |
| `addDefMark(ptx, pty)` | 在坐标处添加标记 |
| `clearOverlay()` | 清除所有地图覆盖物 |

#### 变量

- `map` - 百度地图实例
- `overlay_rect` - 矩形覆盖物
- `overlay_mark` - 标记覆盖物
- `drawingManager` - 绘图工具管理器

---

### goodvideo.js - 视频上传组件

**用途:** 支持 MP4 格式的视频上传组件。

#### 主要函数

| 函数 | 说明 |
|------|------|
| `init(container, imgName, pattern, callback, onRemove, customTips, customErrorTips)` | 初始化视频上传组件 |
| `setVideoValue(container, val)` | 设置视频源用于显示 |
| `getPhotoValue(container)` | 获取已上传视频路径 |
| `organizeTips(pattern)` | 生成上传提示文本 |

#### 配置

```javascript
GoodVideo.fileSizeLimit = '20MB';  // 最大文件大小
// 仅支持 MP4 格式
```

---

## 活动模块

### activity/activityedit.js - 活动/优惠编辑器

**用途:** 创建和编辑活动的主编辑器，支持多场次、支付集成、退款管理。

#### 模块结构

```javascript
var Edit = function() {
    // 私有变量
    var form = $('#form');
    var isPromotion = false;      // true: 优惠, false: 活动
    var isInitUpdate = false;
    var cycleSessionItems = [];   // 循环场次列表
    var selShopIdList = [];       // 选中的商户ID
    var CategoryList = {};        // 分类数据
    var GraphicDescList = [];     // 图文描述
    // ...
};
```

#### 主要函数

| 函数 | 说明 |
|------|------|
| `handleEdit(model)` | 编辑页面主初始化 |
| `initImages()` | 初始化所有图片上传控件 |
| `initVideo()` | 初始化视频上传 |
| `LoadCategory()` | 通过 AJAX 加载活动分类 |
| `LoadMemberCard(isAsync)` | 加载会员卡类型 |
| `ShowOrHideMemberCard(t)` | 切换会员卡选择 UI |
| `initValidate()` | 设置表单验证规则 |
| `validateExt()` | 验证基本信息 |
| `validateRegist()` | 验证报名设置 |
| `validateCoupon()` | 验证优惠券/奖励设置 |
| `postData()` | 提交表单数据到服务器 |
| `initUpdate()` | 加载现有活动用于编辑 |

#### 事件处理

- 标签页导航（3个标签：基本信息、报名设置、汇总）
- 各种设置的开关切换
- 日期范围选择器初始化
- 图片/视频上传处理
- 多场次管理
- 退款策略设置

#### AJAX 端点

```javascript
POST /Promotion/GetPromotionCategoryList/   // 获取分类
POST /Promotion/GetMemberCard/              // 获取会员卡
POST /Promotion/GetById/                    // 获取活动
POST /Promotion/DoMallPromEdit/             // 保存活动
```

#### 数据模型

```javascript
{
    ID, Name, SubTitle, CategoryID, SubCategoryID,
    StartTime, EndTime, SignStartTime, SignEndTime,
    Photo, PhotoForList, MidPhotoForList, VideoUrl,
    Article, Pact, NotShowInList, IsSupportShare,
    IsNeedSign, IsAudit, IsNeedFee, IsSupportRefund,
    MallCardTypeIDList, SessionType, MultiSessionType,
    WeixinRelay: { Photo, Title, Content },
    AppletRelay: { Photo, Title, Content }
}
```

---

### activity/signlist.js - 报名记录列表

**用途:** 显示和管理活动报名记录，含审批/拒绝工作流。

#### 主要函数

| 函数 | 说明 |
|------|------|
| `getList(pageIndex, auditStatus)` | 获取分页报名列表 |
| `Export()` | 导出报名记录 |
| `changeEnabledStatus(ids)` | 批量通过报名 |
| `changeDisabledStatus(ids)` | 批量拒绝报名 |
| `showPhotos(photos, tips, signID, isShow)` | 在模态框中显示上传图片 |
| `showSignModel(photos, videos, tips, signID, isShow)` | 显示报名详情含媒体 |
| `toggleSort(elem, name)` | 处理列排序 |

#### AJAX 端点

```javascript
POST /Activity/SignListView                  // 获取列表
POST /Activity/ExportSign                    // 导出记录
POST /Activity/ChangeEnabledStatus_MAR       // 批量通过
POST /Activity/ChangeDisabledStatus_MAR      // 批量拒绝
```

---

### activity/orderlist.js - 订单列表

**用途:** 管理活动订单，支持搜索、导出、优惠券操作。

#### 主要函数

| 函数 | 说明 |
|------|------|
| `getList(pageIndex)` | 获取分页订单列表 |
| `showOrderLog(orderNo)` | 显示订单变更日志 |
| `exportOrder()` | 导出订单列表 |
| `replenishCoupon(id, mid)` | 补发优惠券 |
| `cancelOrder(id, mid)` | 取消订单 |

#### 搜索参数

```javascript
{
    mallID, startTime, endTime, orderNo, mobile,
    promotionPayChanel, promotionOrderStatus, promotionSignStatus,
    promotionID, promotionName, promotionCouponStatus,
    promotionRefundStatus, organizer, organizerName
}
```

#### AJAX 端点

```javascript
POST /Activity/OrderListView                 // 获取列表
POST /Activity/OrderLogListView              // 获取日志
POST /Activity/ExportOrderList               // 导出
POST /Activity/ReplenishOrRetreatCoupon      // 优惠券操作
```

---

### activity/refundorderlist.js - 退款订单列表

**用途:** 管理退款订单，支持手动退款操作和审核工作流。

#### 主要函数

| 函数 | 说明 |
|------|------|
| `getRefundOrderList(pageIndex)` | 获取退款订单列表 |
| `showRefundOrderLog(refundOrderNo)` | 显示退款日志 |
| `exportRefundOrder()` | 导出退款订单 |
| `retreatMoney(id, mid)` | 手动退金额 |
| `retreatBonus(id, mid)` | 手动退积分 |
| `agreeOrder(id, orderId, activityId)` | 通过退款审核 |
| `rejectOrder(id, orderId, activityId)` | 拒绝退款审核 |
| `repeatOrder(id, orderId, activityId)` | 重试失败退款 |

#### AJAX 端点

```javascript
POST /Activity/RefundOrderListView           // 获取列表
POST /Activity/RefundOrderLogListView        // 获取日志
POST /Activity/ExportRefundOrder             // 导出
POST /Activity/RetreatGoods                  // 手动退款
POST /Activity/RefundAuditPass               // 通过审核
POST /Activity/RefundAuditReject             // 拒绝审核
POST /Activity/RepeatOrder                   // 重试
```

---

### activity/merchantList.js - 商户活动列表

**用途:** 管理商户提交的活动，含审批工作流。

#### 主要函数

| 函数 | 说明 |
|------|------|
| `getList(pageIndex)` | 获取商户活动列表 |
| `changePass(actid)` | 通过商户活动 |
| `changeRefund(actid)` | 拒绝商户活动 |
| `showRefundRemark(actid, remark)` | 显示/编辑拒绝原因 |

#### AJAX 端点

```javascript
POST /Activity/MerchantListView              // 获取列表
POST /Activity/ChangeMerchant                // 通过/拒绝
POST /Activity/ChangeRemarkt                 // 更新备注
POST /Promotion/GetPromotionCategoryBySubID  // 获取分类
```

---

## 优惠模块

### promotion/mallpromlist.js - 优惠列表

**用途:** 列出优惠，支持搜索、状态切换、排序、导出。

#### 主要函数

| 函数 | 说明 |
|------|------|
| `getPromotionList(pageIndex)` | 获取分页优惠列表 |
| `updateStatus(t, id, status, name)` | 切换优惠状态 |
| `changeEnabledStatus(name, id)` | 启用优惠 |
| `changeDisabledStatus(name, id)` | 禁用优惠 |
| `deletePromotion(name, id)` | 删除优惠 |
| `showChangeRank(promotionid, rank)` | 显示排序编辑模态框 |
| `doChangeRank(promotionid)` | 更新优惠排序 |
| `showBonusScaler()` | 显示积分换算配置 |
| `activityListExport()` | 导出活动列表 |
| `toggleSort(elem, name)` | 处理排序 |

#### AJAX 端点

```javascript
POST /Promotion/MallPromListView             // 获取列表
POST /Promotion/ChangeEnabledStatus          // 启用
POST /Promotion/ChangeDisabledStatus         // 禁用
POST /Promotion/DeletePromotion              // 删除
POST /Promotion/ChangeRank                   // 更新排序
POST /Activity/BonusScalerEdit               // 保存积分换算
POST /Activity/ExportActivityList            // 导出
```

---

### promotion/mallpromedit.js - 优惠编辑器

**用途:** 优惠编辑器，支持优惠券管理和会员限制。

#### 主要函数

| 函数 | 说明 |
|------|------|
| `handleEdit(model)` | 初始化编辑页面 |
| `LoadCategory()` | 加载优惠分类 |
| `LoadMemberCard(isAsync)` | 加载会员卡类型 |
| `initImages()` | 初始化图片上传 |
| `initValidate()` | 设置验证 |
| `validateExt()` | 验证基本信息 |
| `validateCoupon()` | 验证优惠券设置 |
| `initUpdate()` | 加载现有优惠 |
| `postData()` | 提交优惠数据 |
| `addContent()` | 打开优惠券选择模态框 |
| `doAddContent()` | 保存优惠券到优惠 |

#### 优惠券管理

```javascript
// 优惠券类型
RewardType: 1 (积分) 或 2 (卡券)

// 优惠券属性
{
    ID, CardVoucherID, CardVoucherNo, RewardTitle,
    CoverImage, Inventory, Available, UseNumber,
    PerDayLimite, PerLimit, EPEDMaxGet
}
```

---

### promotion/promotioncategorylist.js - 分类管理

**用途:** 以树结构管理优惠分类，支持拖拽。

#### 主要函数

| 函数 | 说明 |
|------|------|
| `showJSTree()` | 加载分类树数据 |
| `tree_create(data)` | 初始化 jsTree 组件 |
| `tree_createnode()` | 创建新分类节点 |
| `getDetail(id)` | 获取分类详情 |
| `doDelete(selID)` | 删除分类 |
| `selectModule(id)` | 选择显示样式 |
| `initImages()` | 初始化图片上传 |

#### AJAX 端点

```javascript
POST /Promotion/GetPromotionCategoryList_JSTree  // 获取树
POST /Promotion/GetPromotionCategory             // 获取详情
POST /Promotion/DoPromotionCategoryEdit          // 保存
POST /Promotion/PromotionCategoryDelete          // 删除
POST /Promotion/PromotionCategoryUpdateParent    // 更新父级
POST /Promotion/GetPromotionListByCategory       // 检查使用情况
```

---

### promotion/promotionsignfieldlist.js - 报名字段管理

**用途:** 管理可自定义的报名表单字段。

#### 字段类型

| 类型 | 说明 |
|------|------|
| 1 | 单行文本 |
| 2 | 多行文本 |
| 4 | 单选按钮 |
| 5 | 复选框 |
| 6 | 日期选择器 |
| 7 | 下拉选择 |
| 8 | 省市区 |
| 9 | 数字 |
| 10 | 图片上传 |
| 14 | 复选框组 |
| 17 | 自定义类型 |

#### 主要函数

| 函数 | 说明 |
|------|------|
| `getList(pageIndex)` | 获取字段列表 |
| `edit(id)` | 打开字段编辑器 |
| `save()` | 保存字段配置 |
| `changeStatus(id, status, desc)` | 启用/禁用字段 |
| `typeChangeDisplay(sid)` | 按类型显示/隐藏字段 |
| `showWriteRIIInfo()` | 显示预设字段模板 |
| `chooseWriteRIIInfo()` | 添加预设字段 |

#### AJAX 端点

```javascript
POST /Promotion/PromotionSignFieldListView       // 获取列表
POST /Promotion/PromotionSignFieldGetData        // 获取详情
POST /Promotion/PromotionSignFieldDoEdit         // 保存
POST /Promotion/PromotionSignFieldChangeStatus   // 切换状态
POST /Promotion/GetWriteRIIInfoPreset            // 获取预设
POST /Promotion/AddWriteRIIInfoPreset            // 添加预设
```

---

### promotion/promotionreceivelist.js - 领取记录

**用途:** 显示优惠领取/核销记录。

#### 主要函数

| 函数 | 说明 |
|------|------|
| `getList(pageIndex)` | 获取领取记录 |
| `exportReceiveList()` | 导出记录 |
| `loadDateRange(obj)` | 初始化日期选择器 |

#### 搜索参数

```javascript
{
    MallID, PromotionID, UserMobile, UserName,
    ReceiveStatus, StartTime, EndTime
}
```

---

## 优惠配置模块

### preferentialconfig/Index.js - 配置列表

**用途:** 列出和管理优惠配置规则。

#### 主要函数

| 函数 | 说明 |
|------|------|
| `getList()` | 获取配置列表 |
| `updateStatus(mallid, orderRecord, status, name)` | 切换配置状态 |
| `changeEnabledStatus()` | 启用配置 |
| `changeDisabledStatus()` | 禁用配置 |

#### AJAX 端点

```javascript
POST /PpreferentialConfig/IndexView         // 获取列表
POST /PpreferentialConfig/SetDiscountSet    // 更新状态
```

---

### preferentialconfig/configedit.js - 配置编辑

**用途:** 编辑优惠券使用配置。

#### 主要函数

| 函数 | 说明 |
|------|------|
| `getConfigSet()` | 加载当前配置 |
| `showConfig(data)` | 显示配置值 |
| `couponLimitTypeChange()` | 处理限制类型变更 |
| `saveCouponConfig()` | 保存配置 |

#### 配置模型

```javascript
{
    ID, CouponType, CouponLimitType,    // 0:无限制, 1:每日, 2:每单
    CouponUseNumber,                    // 每日限制
    CouponUseNumberEverytime,           // 每单限制
    IsIntellegent                       // 智能模式标志
}
```

---

## API 端点汇总

### 活动相关端点

| 方法 | 端点 | 用途 |
|------|------|------|
| POST | `/Activity/SignListView` | 获取报名列表 |
| POST | `/Activity/ExportSign` | 导出报名 |
| POST | `/Activity/ChangeEnabledStatus_MAR` | 批量通过报名 |
| POST | `/Activity/ChangeDisabledStatus_MAR` | 批量拒绝报名 |
| POST | `/Activity/OrderListView` | 获取订单列表 |
| POST | `/Activity/OrderLogListView` | 获取订单日志 |
| POST | `/Activity/ExportOrderList` | 导出订单 |
| POST | `/Activity/ReplenishOrRetreatCoupon` | 优惠券操作 |
| POST | `/Activity/RefundOrderListView` | 获取退款列表 |
| POST | `/Activity/RefundOrderLogListView` | 获取退款日志 |
| POST | `/Activity/ExportRefundOrder` | 导出退款 |
| POST | `/Activity/RetreatGoods` | 手动退款 |
| POST | `/Activity/RefundAuditPass` | 通过退款审核 |
| POST | `/Activity/RefundAuditReject` | 拒绝退款审核 |
| POST | `/Activity/RepeatOrder` | 重试退款 |
| POST | `/Activity/MerchantListView` | 获取商户活动 |
| POST | `/Activity/ChangeMerchant` | 通过/拒绝商户 |
| POST | `/Activity/ChangeRemarkt` | 更新备注 |
| POST | `/Activity/BonusScalerEdit` | 保存积分换算 |
| POST | `/Activity/ExportActivityList` | 导出活动 |
| POST | `/Activity/ActivityUserReplace` | 批量导入用户 |

### 优惠相关端点

| 方法 | 端点 | 用途 |
|------|------|------|
| POST | `/Promotion/GetPromotionCategoryList/` | 获取分类 |
| POST | `/Promotion/GetPromotionCategoryList_JSTree` | 获取分类树 |
| POST | `/Promotion/GetPromotionCategory` | 获取分类详情 |
| POST | `/Promotion/DoPromotionCategoryEdit` | 保存分类 |
| POST | `/Promotion/PromotionCategoryDelete` | 删除分类 |
| POST | `/Promotion/PromotionCategoryUpdateParent` | 移动分类 |
| POST | `/Promotion/GetPromotionListByCategory` | 检查分类使用 |
| POST | `/Promotion/GetPromotionCategoryBySubID` | 获取子分类 |
| POST | `/Promotion/GetMemberCard/` | 获取会员卡 |
| POST | `/Promotion/GetById/` | 获取优惠/活动 |
| POST | `/Promotion/DoMallPromEdit/` | 保存优惠 |
| POST | `/Promotion/MallPromListView` | 获取优惠列表 |
| POST | `/Promotion/ChangeEnabledStatus` | 启用优惠 |
| POST | `/Promotion/ChangeDisabledStatus` | 禁用优惠 |
| POST | `/Promotion/DeletePromotion` | 删除优惠 |
| POST | `/Promotion/ChangeRank` | 更新排序 |
| POST | `/Promotion/PromotionSignFieldListView` | 获取报名字段 |
| POST | `/Promotion/PromotionSignFieldGetData` | 获取字段详情 |
| POST | `/Promotion/PromotionSignFieldDoEdit` | 保存字段 |
| POST | `/Promotion/PromotionSignFieldChangeStatus` | 切换字段状态 |
| POST | `/Promotion/GetWriteRIIInfoPreset` | 获取字段预设 |
| POST | `/Promotion/AddWriteRIIInfoPreset` | 添加预设字段 |
| POST | `/promotion/ReceiveListView` | 获取领取记录 |
| POST | `/promotion/ExportReceiveList` | 导出领取记录 |

### 配置相关端点

| 方法 | 端点 | 用途 |
|------|------|------|
| POST | `/PpreferentialConfig/IndexView` | 获取配置列表 |
| POST | `/PpreferentialConfig/SetDiscountSet` | 更新状态 |
| POST | `/PpreferentialConfig/GetCouponConfig` | 获取配置 |
| POST | `/PpreferentialConfig/EditCouponRightsSet` | 保存配置 |

---

## 通用代码模式

### 模块模式

所有模块使用揭示模块模式：

```javascript
var ModuleName = function() {
    // 私有变量和函数
    var privateVar = "value";
    
    var privateFunction = function() { };
    
    // 公共 API
    return {
        init: function() { },
        publicFunction: privateFunction
    };
}();
```

### 表单验证模式

```javascript
form.validate({
    errorElement: 'span',
    errorClass: 'help-block',
    rules: {
        fieldName: { required: true, maxlength: 50 }
    },
    messages: {
        fieldName: { required: "请输入字段名称", maxlength: "50个字以内" }
    },
    highlight: function(element) {
        $(element).closest('.form-group').addClass('has-error');
    },
    unhighlight: function(element) {
        $(element).closest('.form-group').removeClass('has-error');
    }
});
```

### AJAX 模式

```javascript
$.ajax({
    type: "POST",
    data: postData,
    url: Menu.$Domain_Port_Url + "/Endpoint/Action",
    success: function(res) {
        if (res.success) {
            // 处理成功
        } else {
            App.showTips(res.err);
        }
    },
    error: function(res) {
        App.showTips("网络异常");
    }
});
```

### 开关切换模式

```javascript
var doToggle = function(obj, flag) {
    if (flag == true) {
        $("#" + obj).parent().attr("class", "switch-on switch-animate");
        $("#" + obj).attr("checked", true);
    } else {
        $("#" + obj).parent().attr("class", "switch-off switch-animate");
        $("#" + obj).attr("checked", false);
    }
};
```

### 日期范围选择器模式

```javascript
$(selector).daterangepicker({
    "timePicker": true,
    "timePicker24Hour": true,
    "autoUpdateInput": false,
    "locale": {
        "separator": "~",
        "applyLabel": "确认",
        "cancelLabel": "删除",
        "format": "YYYY-MM-DD HH:mm:ss"
    }
});
```

### 图片裁剪上传模式

```javascript
$('.uploadClass').cropper({
    message: {
        'iframeUrl': `${Menu.$SiteDomain_MP}a/publicpage/cropper`
    },
    option: {
        'uploadType': 'original',
        'fixed': true,
        'maxSize': 4,
        'fixedNumber': [width, height],
        'autoCropWidth': width,
        'autoCropHeight': height
    },
    callback: function(data) {
        if (data.resJSON) {
            // 处理上传成功
        }
    }
});
```

---

## 文件依赖关系

```
依赖层次结构:

app.js (核心)
    ↑
    ├── mptools.js (工具函数)
    ├── DataDict.js (静态数据)
    ├── baidumapinit.js (地图)
    └── goodvideo.js (视频)
         ↑
         └── goodvideo_template.html

模块文件（依赖核心）:
    ├── activity/activityedit.js
    │       ↓
    │   ├── activity/signlist.js
    │   ├── activity/orderlist.js
    │   ├── activity/refundorderlist.js
    │   └── activity/merchantList.js
    │
    ├── promotion/mallpromedit.js
    │       ↓
    │   ├── promotion/mallpromlist.js
    │   ├── promotion/promotioncategorylist.js
    │   ├── promotion/promotionsignfieldlist.js
    │   └── promotion/promotionreceivelist.js
    │
    └── preferentialconfig/
            ├── Index.js
            └── configedit.js
```

### 全局依赖

所有文件依赖:
- **jQuery** (DOM, AJAX)
- **Bootstrap** (模态框, 工具提示)
- **Menu** 对象 (包含 URLs: `$Domain_Port_Url`, `$SiteDomain_MP`)
- **Tools** 对象 (URL 参数, 格式化)
- **App** 对象 (核心工具)

### 共享状态

- `Edit.selShopIdList` - 选中的商户 ID
- `Edit.arryRewardPlan` - 优惠券/奖励计划数组
- `CategoryList` - 分类数据缓存

---

## 总结

此前端 JavaScript 代码库实现了购物广场平台的活动优惠管理系统。主要特点：

1. **模块化架构** - 每个功能区域封装在独立模块
2. **jQuery 核心** - 大量使用 jQuery 进行 DOM 和 AJAX 操作
3. **表单密集** - 复杂表单含验证、图片上传、富文本编辑
4. **中文本地化** - 所有 UI 文本和消息为中文
5. **企业模式** - 审批工作流、多场次活动、退款管理
6. **集成点** - 百度地图、微信/小程序分享、卡券系统

代码遵循一致的验证、AJAX 调用和 UI 交互模式，便于维护和扩展。
