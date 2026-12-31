# 停车（park）模块 接口调用清单

> 本文档沉淀 `views/park/` 下各页面/组件调用的后端接口，按接口维度组织，便于 Dify 切片检索。字段名保持代码原样，说明用中文。

## 模块概览
停车模块共 13 个子模块：
- `index/` 停车首页：车场选择、车牌输入、查费入口，有接口调用
- `BindCar/` 车辆绑定与无感支付管理：AddBindCar / BindCarManage / BindCarManageV2 / BindCarManageEdit / UserDeductionTypes，有接口调用
- `ParkFee/` 车费详情与扫码缴费：FeeDetails / FeeSnapShot / PayByBarcode，有接口调用
- `Order/` 缴费订单：Details / List / PayResult，有接口调用
- `Invoice/` 发票申请：ApplyInvoice / CsdApply / CsdDetails，有接口调用
- `Park/` 寻车：FindCar，有接口调用
- `Home/FeeDetails/` 缴费说明页：有接口调用
- `CallBack/WXNoSecParking` 微信无感支付回调页：有接口调用
- `Error/` 错误/客服电话页：有接口调用
- `discount/yd/` 移动兑换活动页：有接口调用
- `peaceCode/` 平安码入口：index / applyInvoice，有接口调用
- `parke/` 车场码进出场：enter / exit，有接口调用
- `components/` 通用组件：DiscountModel（优惠核销）、ParkMenu（功能菜单）有接口调用；其余为纯 UI 组件，无接口调用

前 12 个子模块调用后端接口，`components/` 中仅 DiscountModel 与 ParkMenu 调用接口，其余为纯前端辅助文件。

## API 根路径约定
- `util.apiPrefix(url)` → `域名 + api/park + url`，停车业务主接口前缀（定义于 `views/park/utils/util.js:287`）
- `util.createWholeUrl(url)` → `域名 + a/parking + url`，H5 页面路径拼接
- `park_content_api_url + url` → 内容中心接口（推荐位等）
- `${_urlPrifx}` → `域名 + api/discount/`，优惠中心接口（DiscountModel 组件）
- `域名 + api/custom/...` → 定制化接口（车场码进出场等）

---

## /Park/GetUserId
- **调用文件**：`views/park/index/index.js`、`views/park/ParkFee/FeeDetails/FeeDetails.js`
- **调用方法**：`checkUserToken`
- **所属模块**：停车首页 / 车费详情
- **触发时机**：进入页面校验登录态时
- **请求参数**：
  - `MallID`(number, 商场ID)
- **关键字段**：`UID`
- **业务用途**：校验用户是否已登录（返回 UID 判断登录态），决定后续按登录/游客流程处理。

---

## /Park/IndexList
- **调用文件**：`views/park/index/index.js`、`views/park/ParkFee/PayByBarcode/PayByBarcode.js`、`views/park/components/ParkMenu/ParkMenu.js`、`views/park/peaceCode/index.js`
- **调用方法**：`getParkList` / `_getData` / `getMenu` / `getIndexList`
- **所属模块**：停车首页 / 扫码缴费 / 功能菜单 / 平安码
- **触发时机**：页面加载获取车场下拉列表时
- **请求参数**：
  - `mallID`(number, 商场ID)
- **关键字段**：`ID`、`ParkName`、`MallName`、`IsHideVacancy`、`RemainCount`
- **业务用途**：获取商场下车场列表，用于车场切换下拉、默认选中车场及余位展示。

---

## /Park/GetInterfaceStatus
- **调用文件**：`views/park/index/index.js`
- **调用方法**：`interfaceStatus`
- **所属模块**：停车首页
- **触发时机**：选定车场后检测接口可用性
- **请求参数**：
  - `MallID`(number, 商场ID)
  - `parkid`(number, 车场ID)
- **关键字段**：`isNormal`、`parkTel`
- **业务用途**：检测车场对接接口是否正常，异常时弹窗提示并展示客服电话。

---

## /Park/switchPark
- **调用文件**：`views/park/index/index.js`、`views/park/peaceCode/index.js`（`/Park/SwitchPark`）
- **调用方法**：`_switchPark` / `switchPark`
- **所属模块**：停车首页 / 平安码
- **触发时机**：切换车场或选定车场后
- **请求参数**：
  - `MallID`(number, 商场ID)
  - `PID`(number, 车场ID)
  - `UID`(number, 用户ID, 未登录传0)
  - `OpenID`(string, 小程序OpenID)
  - `UUID`(string, 轻用户标识)
- **关键字段**：`ParkIndexLogo`、`ParkIndexLogoHref`
- **业务用途**：切换车场获取该车场展示信息（logo、跳转链接等），刷新首页内容。

---

## /Park/GetCarLocation
- **调用文件**：`views/park/Park/FindCar.js`
- **调用方法**：`getCarLocation`
- **所属模块**：寻车
- **触发时机**：输入车牌搜索及滚动分页时
- **请求参数**：
  - `MallID`(number, 商场ID)
  - `ParkID`(number, 车场ID)
  - `PlateNo`(string, 车牌号)
  - `PageIndex`(number, 页码)
  - `PageSize`(number, 每页条数)
- **关键字段**：`PlateNo`、`FloorID`、`FloorName`、`MapAreaID`、`SpaceNo`、`IsShowPic`
- **业务用途**：按车牌查询车辆停放车位信息，用于反向寻车展示楼层/车位/图片。

---

## /Park/GetCarLocationNotCheck
- **调用文件**：`views/park/index/index.js`、`views/park/Order/PayResult.js`
- **调用方法**：`getCarLocation`
- **所属模块**：停车首页 / 缴费结果
- **触发时机**：缴费成功后展示车位定位时
- **请求参数**：
  - `MallID`(number, 商场ID)
  - `ParkID`(number, 车场ID)
  - `PlateNo`(string, 车牌号)
  - `pageIndex`(number, 页码)
  - `pageSize`(number, 每页条数)
- **关键字段**：`SpaceNo`
- **业务用途**：免校验查询车位号，用于缴费后引导用户找车。

---

## /Park/ParkBaseInfo
- **调用文件**：`views/park/Home/FeeDetails/FeeDetails.js`
- **调用方法**：`getOrder`
- **所属模块**：缴费说明
- **触发时机**：`onLoad`
- **请求参数**：
  - `ParkID`(number, 车场ID)
- **关键字段**：`PayDesc`
- **业务用途**：获取车场缴费说明文案并展示。

---

## /Park/ParkBaseInfoWithoutDesc
- **调用文件**：`views/park/Park/FindCar.js`、`views/park/Order/PayResult.js`、`views/park/components/ParkMenu/ParkMenu.js`、`views/park/parke/enter/enter.js`、`views/park/parke/exit/exit.js`
- **调用方法**：`parkBase` / `getCarLocation` / `getButtonList` / `getParkInfo`
- **所属模块**：寻车 / 缴费结果 / 功能菜单 / 进出场
- **触发时机**：页面加载获取车场基础信息时
- **请求参数**：
  - `ParkID`(number, 车场ID)
- **关键字段**：`DefaultProvince`、`MallName`、`ParkName`、`IsShowParkLocation`、`CarLocationUrl`、`ParkingButtonList`(`ButtonIcon`、`ButtonUrl`、`SubFunction`、`IsUsed`)
- **业务用途**：获取车场基础信息，用于默认省份填充、功能菜单按钮渲染、车位定位入口展示。

---

## /Park/GetParkTel
- **调用文件**：`views/park/Error/Error.js`
- **调用方法**：`getTel`
- **所属模块**：错误页
- **触发时机**：`onLoad`
- **请求参数**：
  - `MallID`(number, 商场ID)
  - `ParkID`(number, 车场ID)
- **关键字段**：`Tel`
- **业务用途**：获取车场客服电话，供异常页拨打联系。

---

## /Park/GetParkID
- **调用文件**：`views/park/parke/enter/enter.js`、`views/park/parke/exit/exit.js`
- **调用方法**：`getParkID`
- **所属模块**：车场码进出场
- **触发时机**：`onLoad` 解析车场码时
- **请求参数**：
  - `MallID`(number, 商场ID)
  - `parkCode`(string, 车场码)
- **关键字段**：`pid`
- **业务用途**：将扫码得到的车场码转换为内部 ParkID，用于后续车场信息查询。

---

## /ParkFee/GetOnlyFee
- **调用文件**：`views/park/index/index.js`
- **调用方法**：`_fetchPayFee`
- **所属模块**：停车首页
- **触发时机**：输入车牌后拉取车费预览
- **请求参数**：
  - `MallID`(number, 商场ID)
  - `ParkID`(number, 车场ID)
  - `PlateNo`(string, 车牌号)
- **关键字段**：`ParkingTotalFee`、`ParkingMinutes`
- **业务用途**：根据车牌快速查询应缴车费与停车时长，用于首页费用预览。

---

## /ParkFee/GetCommonPlateListV2
- **调用文件**：`views/park/index/index.js`、`views/park/BindCar/AddBindCar.js`
- **调用方法**：`getCommonPlates`
- **所属模块**：停车首页 / 添加车辆
- **触发时机**：进入页面或切换粤港澳区域时
- **请求参数**：
  - `MallID`(number, 商场ID)
  - `OpenId`(string, 小程序OpenID)
  - `UUID`(string, 轻用户标识)
  - `CarInputType`(number, 车牌输入类型)
- **关键字段**：`PlateNoList`、`DefaultProvince`、`DefaultPlateNo`
- **业务用途**：获取用户常用车牌列表与默认省份，用于车牌输入自动填充。

---

## /ParkFee/DelCommonPlates
- **调用文件**：`views/park/index/index.js`、`views/park/BindCar/AddBindCar.js`
- **调用方法**：`delPlate`
- **所属模块**：停车首页 / 添加车辆
- **触发时机**：点击删除常用车牌时
- **请求参数**：
  - `MallID`(number, 商场ID)
  - `ParkID`(number, 车场ID)
  - `UID`(number, 用户ID, 未登录传0)
  - `OpenID`(string, 小程序OpenID)
  - `UUID`(string, 轻用户标识)
  - `CarInputType`(number, 车牌输入类型)
- **关键字段**：无
- **业务用途**：清空用户常用车牌记录。

---

## /ParkFee/GetParkFeeInit
- **调用文件**：`views/park/ParkFee/FeeDetails/FeeDetails.js`
- **调用方法**：`first`
- **所属模块**：车费详情
- **触发时机**：`onLoad`、刷新、弹窗确认时
- **请求参数**：
  - `UID`(number, 用户ID)
  - `MallID`(number, 商场ID)
  - `ParkID`(number, 车场ID)
  - `PlateNo`(string, 车牌号)
  - `Barcode`(string, 小票号)
  - `IsVerifyWaitPay`(bool, 是否校验待支付)
  - `UUID`(string, 轻用户标识)
- **关键字段**：`NeedPayAmount`、`FeeId`、`IsUseRights`、`IsShowParkZeroPay`、`ParkingMinutes`、`WaitPayOrderId`、`PlateNo`、`Barcode`
- **业务用途**：查询车费初始信息与待支付订单，用于车费详情页首屏渲染与待支付判断。

---

## /ParkFee/GetParkFeeV3
- **调用文件**：`views/park/ParkFee/FeeDetails/FeeDetails.js`、`views/park/ParkFee/PayByBarcode/PayByBarcode.js`（`GetParkFee`）
- **调用方法**：`GetParkFeeTask` / `GetParkFee`（轮询任务）
- **所属模块**：车费详情 / 扫码缴费
- **触发时机**：切换优惠后实时重算、扫码/输入小票号后轮询
- **请求参数**：
  - `UID`(number, 用户ID)
  - `MallID`(number, 商场ID)
  - `ParkID`(number, 车场ID)
  - `PlateNo`(string, 车牌号)
  - `Barcode`(string, 小票号)
  - `FreeMinutes`(number, 免费时长)
  - `FreeAmount`(number, 减免金额)
  - `timetip`(string, 时间戳标记)
- **关键字段**：`NeedPayAmount`、`ParkingFee`、`ParkingTotalFee`、`PaidAmount`、`WaitPayOrderId`
- **业务用途**：优惠变更后实时重算车费，或扫码后多车场轮询查询车费。

---

## /ParkFee/AddCommonPlateNo
- **调用文件**：`views/park/ParkFee/FeeDetails/FeeDetails.js`
- **调用方法**：`addHistorty`
- **所属模块**：车费详情
- **触发时机**：查费成功后
- **请求参数**：
  - `MallID`(number, 商场ID)
  - `ParkID`(number, 车场ID)
  - `PlateNo`(string, 车牌号)
  - `OpenId`(string, 小程序OpenID)
  - `UID`(number, 用户ID)
  - `UUID`(string, 轻用户标识)
  - `CarInputType`(number, 车牌输入类型)
- **关键字段**：无
- **业务用途**：将本次查费车牌加入常用/历史车牌记录。

---

## /ParkFee/PayFeeV31En
- **调用文件**：`views/park/ParkFee/FeeDetails/FeeDetails.js`、`views/park/ParkFee/FeeSnapShot/FeeSnapShot.js`
- **调用方法**：`confirmOrder` / `payOrder`（加密任务）
- **所属模块**：车费详情 / 车费快照
- **触发时机**：点击支付提交下单时
- **请求参数**：
  - `Data`(string, 加密串, 含 MallID、ParkID、UID、OpenId、MCOpenId、PlateNo、Barcode、OrderID、FreeMinutes、FreeAmount、ChargeAmount、OrderPrice、RightsModelList、ReturnUrl、UUID、AuthApplyId、CarInputType)
  - `Channel`(string, 支付渠道)
- **关键字段**：`PayOrderId`、`OrderID`
- **业务用途**：提交缴费下单（参数加密），生成支付订单进入支付流程。

---

## /ParkFee/CancelOrderV3
- **调用文件**：`views/park/ParkFee/FeeDetails/FeeDetails.js`、`views/park/ParkFee/FeeSnapShot/FeeSnapShot.js`
- **调用方法**：`cancelOrder`
- **所属模块**：车费详情 / 车费快照
- **触发时机**：点击取消或订单超时时
- **请求参数**：
  - `MallID`(number, 商场ID)
  - `OrderID`(number, 订单ID)
  - `UID`(number, 用户ID)
- **关键字段**：`m`、`e`
- **业务用途**：取消待支付订单。

---

## /ParkFee/GetFeeSnapShot
- **调用文件**：`views/park/ParkFee/FeeSnapShot/FeeSnapShot.js`
- **调用方法**：`getData`
- **所属模块**：车费快照
- **触发时机**：`onLoad`
- **请求参数**：
  - `MallID`(number, 商场ID)
  - `ParkID`(number, 车场ID)
  - `OrderID`(number, 订单ID)
  - `UID`(number, 用户ID)
- **关键字段**：`ParkingFee`、`OrderPrice`、`PaidAmount`、`ChargeAmount`、`FreeAmount`、`RightsModelList`、`ExpireDate`、`CreateTime`、`PlateNo`、`Barcode`
- **业务用途**：查询订单快照详情，用于展示已锁定的车费与优惠明细。

---

## /ParkFee/GetParkFeeOrderDetailV3
- **调用文件**：`views/park/Order/Details.js`、`views/park/Order/PayResult.js`
- **调用方法**：`getOrder`
- **所属模块**：订单详情 / 缴费结果
- **触发时机**：`onLoad`
- **请求参数**：
  - `MallID`(number, 商场ID)
  - `OrderID`(number, 订单ID)
  - `UUID`(string, 轻用户标识)
- **关键字段**：`ParkingFee`、`OrderPrice`、`PaidAmount`、`ChargeAmount`、`ParkOrderStatus`、`ParkRefundStatus`、`RightsModelList`、`OrderTradeNo`、`PayChannel`、`ExternCallStatus`、`PlateNo`、`DelayTime`
- **业务用途**：查询缴费订单详情，用于订单页与缴费结果页渲染。

---

## /ParkFee/GetParkFeeOrderListNew
- **调用文件**：`views/park/Order/List.js`
- **调用方法**：`getList`
- **所属模块**：缴费记录
- **触发时机**：`onShow` 与上拉加载
- **请求参数**：
  - `MallID`(number, 商场ID)
  - `pageIndex`(number, 页码)
  - `pageSize`(number, 每页条数)
  - `UUID`(string, 轻用户标识)
- **关键字段**：`ParkingFee`、`NeedPayAmount`
- **业务用途**：分页查询用户缴费记录列表。

---

## /ParkFee/GetListICenter
- **调用文件**：`views/park/Invoice/ApplyInvoice.js`
- **调用方法**：`getList`
- **所属模块**：发票申请
- **触发时机**：`onShow` 后与上拉加载
- **请求参数**：
  - `MallID`(number, 商场ID)
  - `IsCheckInvoice`(bool, 是否已开票筛选)
  - `pageIndex`(number, 页码)
  - `pageSize`(number, 每页条数)
  - `UUID`(string, 轻用户标识)
- **关键字段**：`OrderID`、`ParkID`、`ParkingFee`、`NeedPayAmount`、`PayChannel`、`OrderStatus`、`InvoiceStatus`、`PayTime`
- **业务用途**：查询可开票的缴费记录列表（对接发票中心）。

---

## /ParkFee/InvoiceList
- **调用文件**：`views/park/Invoice/CsdApply.js`
- **调用方法**：`getList`
- **所属模块**：发票申请（长沙定制）
- **触发时机**：`onShow`、切换 Tab、上拉加载
- **请求参数**：
  - `MallID`(number, 商场ID)
  - `IsCheckInvoice`(bool, 是否已开票筛选)
  - `pageIndex`(number, 页码)
  - `pageSize`(number, 每页条数)
  - `UUID`(string, 轻用户标识)
- **关键字段**：`NeedPayAmount`、`ParkingMinutes`、`OrderID`
- **业务用途**：查询可开票/已开票列表（长沙定制发票）。

---

## /ParkFee/HandlePayCenterOrderState
- **调用文件**：`views/park/Order/PayResult.js`
- **调用方法**：`handlePayCenter`
- **所属模块**：缴费结果
- **触发时机**：轮询处理支付中心订单状态
- **请求参数**：
  - `OrderTradeNo`(string, 交易单号)
- **关键字段**：`ExternCallStatus`、`ParkOrderStatus`、`PayOrderState`
- **业务用途**：处理支付中心订单状态，推进订单流转。

---

## /ParkFee/GetPayCenterOrderState_New
- **调用文件**：`views/park/Order/PayResult.js`
- **调用方法**：`getPayCenter`
- **所属模块**：缴费结果
- **触发时机**：定时轮询支付结果
- **请求参数**：
  - `OrderTradeNo`(string, 交易单号)
  - `Count`(number, 轮询计数)
- **关键字段**：`ExternCallStatus`、`ParkOrderStatus`、`PayOrderState`
- **业务用途**：轮询查询支付结果状态，用于缴费结果页刷新。

---

## /BindCar/GetParkAuthConfig
- **调用文件**：`views/park/BindCar/AddBindCar.js`、`views/park/BindCar/BindCarManage.js`、`views/park/BindCar/BindCarManageV2.js`、`views/park/ParkFee/FeeDetails/FeeDetails.js`、`views/park/ParkFee/PayByBarcode/PayByBarcode.js`
- **调用方法**：`_getMCOpenid`
- **所属模块**：绑车 / 车费
- **触发时机**：`onLoad`（微信环境）或车场加载后
- **请求参数**：
  - `MallID`(number, 商场ID)
  - `ParkID`(number, 车场ID)
- **关键字段**：`IsSupportNoPwdPay`、`AuthChannels`
- **业务用途**：查询车场免密支付授权配置，判断是否需跳转微信授权获取 MCOpenid。

---

## /BindCar/GetAuthConfig
- **调用文件**：`views/park/BindCar/BindCarManageEdit.js`
- **调用方法**：`getAuthConfig`
- **所属模块**：车辆管理编辑
- **触发时机**：`onLoad`
- **请求参数**：
  - `MallID`(number, 商场ID)
- **关键字段**：`AuthChannels`
- **业务用途**：确定车场支持的无感支付渠道。

---

## /BindCar/GetAuthConfig_min
- **调用文件**：`views/park/BindCar/AddBindCar.js`
- **调用方法**：`getAuthConfig`
- **所属模块**：添加车辆
- **触发时机**：`onShow`
- **请求参数**：
  - `MallID`(number, 商场ID)
- **关键字段**：`AuthChannels`、`AuthInfos`、`IsSupportSpecailRegion`、`IsSupportNoPwdPay`、`IsSupportRightsPay`
- **业务用途**：获取精简授权配置，构建无感支付渠道列表。

---

## /BindCar/GetBindCarInfo_min
- **调用文件**：`views/park/BindCar/BindCarManageV2.js`
- **调用方法**：`getBindCarList`
- **所属模块**：车辆管理V2
- **触发时机**：`onShow`
- **请求参数**：
  - `MallID`(number, 商场ID)
- **关键字段**：`BindCarInfo`、`BindCarSetting`、`AuthInfos`、`IsSupportRightsPay`、`IsSupportNoPwdPay`
- **业务用途**：渲染绑车列表及各渠道授权状态与限额。

---

## /BindCar/GetBindCarManageInfoV3
- **调用文件**：`views/park/BindCar/BindCarManage.js`
- **调用方法**：`getBindCarList`
- **所属模块**：车辆管理
- **触发时机**：`onShow`
- **请求参数**：
  - `MallID`(number, 商场ID)
  - `OpenID`(string, 小程序OpenID)
  - `isWXApp`(bool, 是否微信端)
- **关键字段**：`BindCarInfo`、`BindCarSetting`、`IsSupportNoPwdPay`、`IsSupportRightsPay`、`WeixinPath`
- **业务用途**：渲染绑车列表、可绑数量与剩余绑车次数。

---

## /BindCar/GetBindCarAuthInfo
- **调用文件**：`views/park/BindCar/AddBindCar.js`、`views/park/BindCar/BindCarManageV2.js`
- **调用方法**：`getAuthInfo`
- **所属模块**：绑车
- **触发时机**：`onShow` 或展开车辆时
- **请求参数**：
  - `MallID`(number, 商场ID)
  - `PlateNo`(string, 车牌号)
  - `OpenId`(string, 小程序OpenID)
  - `auth`(number, 授权渠道)
  - `isWXApp`(bool, 是否微信端)
  - `wxappID`(string, 微信AppID)
- **关键字段**：`BindCarInfo`(`PlateNo`、`AuthChannel`)
- **业务用途**：查询各渠道授权状态，标记是否已完成授权。

---

## /BindCar/GetBindCarWeixin
- **调用文件**：`views/park/BindCar/AddBindCar.js`、`views/park/BindCar/BindCarManageV2.js`、`views/park/BindCar/BindCarManageEdit.js`、`views/park/CallBack/WXNoSecParking.js`
- **调用方法**：`gotoWeixin` / `getBindCarWeixin`
- **所属模块**：绑车 / 微信无感回调
- **触发时机**：点击微信渠道授权或回调页 `onShow`
- **请求参数**：
  - `MallID`(number, 商场ID)
  - `OpenId`(string, 小程序OpenID)
  - `PlateNo`(string, 车牌号)
  - `isWXApp`(bool, 是否微信端)
  - `needQueryState`(bool, 是否查询状态)
- **关键字段**：`WeixinPath`
- **业务用途**：获取微信无感支付授权路径/查询绑定状态。

---

## /BindCar/GetBindCarWeixinPoint
- **调用文件**：`views/park/BindCar/AddBindCar.js`、`views/park/BindCar/BindCarManageV2.js`
- **调用方法**：`gotoWeixinPoint`
- **所属模块**：绑车
- **触发时机**：点击微信分/信用付渠道授权
- **请求参数**：
  - `MallID`(number, 商场ID)
  - `OpenId`(string, 小程序OpenID)
  - `PlateNo`(string, 车牌号)
  - `isWXApp`(bool, 是否微信端)
  - `needQueryState`(bool, 是否查询状态)
- **关键字段**：`WeixinPath`
- **业务用途**：获取微信分/信用付无感授权路径。

---

## /BindCar/GetJDNetPayment
- **调用文件**：`views/park/BindCar/AddBindCar.js`、`views/park/BindCar/BindCarManageV2.js`
- **调用方法**：`gotoJD`
- **所属模块**：绑车
- **触发时机**：点击京东网付授权
- **请求参数**：
  - `MallID`(number, 商场ID)
  - `ReturnUrl`(string, 返回地址)
  - `NoticeUrl`(string, 通知地址)
- **关键字段**：`url`
- **业务用途**：获取京东网付跳转地址，引导开通京东免密支付。

---

## /BindCar/GetJDPayCancelPayment
- **调用文件**：`views/park/BindCar/BindCarManageV2.js`
- **调用方法**：`confirm_JD`
- **所属模块**：车辆管理V2
- **触发时机**：京东免密解绑确认
- **请求参数**：
  - `MallID`(number, 商场ID)
- **关键字段**：`Msg`
- **业务用途**：取消京东免密支付授权。

---

## /BindCar/BindCarV3
- **调用文件**：`views/park/BindCar/AddBindCar.js`
- **调用方法**：`handleBindCar`
- **所属模块**：添加车辆
- **触发时机**：点击确认绑定
- **请求参数**：
  - `MallID`(number, 商场ID)
  - `OpenId`(string, 小程序OpenID)
  - `CarInputType`(number, 车牌输入类型)
  - `PlateNo`(string, 车牌号)
  - `AuthApplyId`(string, 授权申请ID)
- **关键字段**：`Mobile`、`Tel`、`LimitType`、`DayCountLimited`
- **业务用途**：绑定车辆并处理次数上限/已绑手机等提示。

---

## /BindCar/GetBindCarCondition
- **调用文件**：`views/park/Order/PayResult.js`
- **调用方法**：`bindCarContent`
- **所属模块**：缴费结果
- **触发时机**：订单缴费成功后
- **请求参数**：
  - `MallID`(number, 商场ID)
  - `UID`(number, 用户ID)
- **关键字段**：`BindCarInfo`、`AuthChannels`、`IsSupportNoPwdPay`、`IsSupportRightsPay`
- **业务用途**：查询绑车条件与支付渠道，用于缴费成功后引导绑车。

---

## /BindCar/UnBindCar
- **调用文件**：`views/park/BindCar/BindCarManageV2.js`、`views/park/BindCar/BindCarManageEdit.js`
- **调用方法**：`unBindCar`
- **所属模块**：车辆管理
- **触发时机**：确认解绑
- **请求参数**：
  - `MallID`(number, 商场ID)
  - `PlateNo`(string, 车牌号)
  - `CarInputType`(number, 车牌输入类型, 可选)
- **关键字段**：`m`（1168 为特定错误码）
- **业务用途**：解绑车辆并取消相关授权。

---

## /BindCar/UnBindCarCMB
- **调用文件**：`views/park/BindCar/BindCarManageV2.js`
- **调用方法**：`unbindCMB`
- **所属模块**：车辆管理V2
- **触发时机**：取消招商银行授权
- **请求参数**：
  - `MallID`(number, 商场ID)
  - `PlateNo`(string, 车牌号)
- **关键字段**：`m`
- **业务用途**：解绑招商银行无感支付授权。

---

## /BindCar/GetOfflineOrderRecordV3
- **调用文件**：`views/park/BindCar/AddBindCar.js`、`views/park/BindCar/BindCarManageV2.js`
- **调用方法**：`getOfflineOrderRecord` / `getOfflineDeductionTypes`
- **所属模块**：绑车 / 权益
- **触发时机**：加载权益抵扣列表时
- **请求参数**：
  - `MallID`(number, 商场ID)
- **关键字段**：`OfflineOrderRecord`、`OrderRecordName`、`DeduContent`
- **业务用途**：获取车场线下权益抵扣列表，生成可选权益。

---

## /BindCar/GetOfflineOrderRecord
- **调用文件**：`views/park/BindCar/UserDeductionTypes.js`
- **调用方法**：`getOfflineDeductionTypes`
- **所属模块**：使用优惠
- **触发时机**：`onShow`
- **请求参数**：
  - `MallID`(number, 商场ID)
- **关键字段**：`OfflineOrderRecord`、`OrderRecordName`、`DeduContent`
- **业务用途**：获取车场权益抵扣列表。

---

## /BindCar/GetUserDeductionTypes
- **调用文件**：`views/park/BindCar/AddBindCar.js`、`views/park/BindCar/BindCarManageV2.js`、`views/park/BindCar/UserDeductionTypes.js`
- **调用方法**：`getUserDeductionTypes`
- **所属模块**：绑车 / 使用优惠
- **触发时机**：权益列表加载后
- **请求参数**：
  - `MallID`(number, 商场ID)
- **关键字段**：`AllowOrderRecord`
- **业务用途**：查询用户已选权益类型，标记默认勾选项。

---

## /BindCar/BindUserDeductionTypesV3
- **调用文件**：`views/park/BindCar/AddBindCar.js`、`views/park/BindCar/BindCarManageV2.js`、`views/park/BindCar/UserDeductionTypes.js`
- **调用方法**：`bindUserDeductionTypes`
- **所属模块**：绑车 / 使用优惠
- **触发时机**：保存权益设置或绑车成功后
- **请求参数**：
  - `MallID`(number, 商场ID)
  - `AllowDeductionTypes`(array, 允许的权益抵扣类型)
- **关键字段**：`m`
- **业务用途**：保存用户权益抵扣停车设置。

---

## /Invoice/ApplyIC
- **调用文件**：`views/park/Invoice/ApplyInvoice.js`、`views/park/Order/Details.js`、`views/park/Order/PayResult.js`、`views/park/peaceCode/applyInvoice.js`
- **调用方法**：`confirmApply` / `gotoInvoiceCenter`
- **所属模块**：发票申请
- **触发时机**：点击确认开票/跳转开票中心
- **请求参数**：
  - `UID`(number, 用户ID)
  - `MallID`(number, 商场ID)
  - `OrderIDs`(string, 订单ID集合)
  - `ReturnUrl`(string, 返回地址)
  - `IsPark`(bool, 是否停车)
  - `PkIds`(string, 停车订单ID集合)
  - `UUID`(string, 轻用户标识)
- **关键字段**：`ReturnUrl`、`InvoiceOrderNo`
- **业务用途**：提交电子发票开票申请并跳转发票中心。

---

## /Invoice/Apply
- **调用文件**：`views/park/Order/PayResult.js`、`views/park/Invoice/CsdApply.js`
- **调用方法**：`gotoInvoice` / `handleApplyInvoice`
- **所属模块**：发票申请
- **触发时机**：点击普通开票/定制申请开票
- **请求参数**：
  - `MallID`(number, 商场ID)
  - `OrderIDs`(string, 订单ID集合)
  - `ReturnUrl`(string, 返回地址, 可选)
  - `UUID`(string, 轻用户标识)
- **关键字段**：`ID`、`m`、`e`
- **业务用途**：提交普通发票开票申请（含长沙定制）。

---

## /Invoice/InvoiceSet
- **调用文件**：`views/park/Invoice/ApplyInvoice.js`、`views/park/Order/List.js`、`views/park/Order/PayResult.js`
- **调用方法**：`getInvocieSet`
- **所属模块**：发票申请
- **触发时机**：`onShow` / `onLoad`
- **请求参数**：
  - `MallID`(number, 商场ID)
- **关键字段**：`IsParkInvoice`、`InvoiceType`
- **业务用途**：获取开票设置（是否分车场、开票类型），决定开票入口展示。

---

## /Invoice/InvoiceSetDZ
- **调用文件**：`views/park/utils/customized.js`
- **调用方法**：`invoice.init`
- **所属模块**：发票模块初始化
- **触发时机**：发票组件初始化时
- **请求参数**：
  - `MallID`(number, 商场ID)
  - `OrderTradeNo`(string, 交易单号)
- **关键字段**：`IsSupportInvioce`、`InvioceUrl`
- **业务用途**：查询电子发票支持情况及开票地址。

---

## /Invoice/Detail
- **调用文件**：`views/park/Invoice/CsdDetails.js`
- **调用方法**：`getData`
- **所属模块**：发票详情（长沙定制）
- **触发时机**：`onLoad`
- **请求参数**：
  - `MallID`(number, 商场ID)
  - `InvoiceID`(number, 发票ID, 可选)
  - `InvoiceOrderNo`(string, 发票单号, 可选)
- **关键字段**：`Price`、`VCode`、`Tel`
- **业务用途**：查询发票详情信息。

---

## /UUIDInfo/AddUuidInfo
- **调用文件**：`views/park/index/index.js`、`views/park/ParkFee/FeeDetails/FeeDetails.js`、`views/park/ParkFee/PayByBarcode/PayByBarcode.js`
- **调用方法**：`addUuidInfo`
- **所属模块**：通用
- **触发时机**：获取 UUID 后上报
- **请求参数**：
  - `MallID`(number, 商场ID)
  - `UUID`(string, 轻用户标识)
- **关键字段**：无
- **业务用途**：上报轻用户 UUID 信息，用于游客态用户标识。

---

## DiscountCore/QueryEn
- **调用文件**：`views/park/components/DiscountModel/DiscountModel.js`
- **调用方法**：`getDiscount`
- **所属模块**：优惠核销组件（根路径 `api/discount/`）
- **触发时机**：extraData 变更时
- **请求参数**：
  - `Data`(string, 加密串)
  - `Channel`(string, 渠道)
- **关键字段**：`RightsRuleModelList`、`DiscountLimit`(`MutexList`、`UpperList`)
- **业务用途**：查询可用优惠规则（加密），用于展示可选权益及互斥/上限限制。

---

## DiscountCore/Deduct
- **调用文件**：`views/park/components/DiscountModel/DiscountModel.js`
- **调用方法**：`deductDiscount`
- **所属模块**：优惠核销组件（根路径 `api/discount/`）
- **触发时机**：选择权益核销时（mType=1）
- **请求参数**：
  - `MallID`(number, 商场ID)
  - `BusiType`(number, 业务类型)
  - `BusiID`(string, 业务ID)
  - `BusinessID`(string, 商户ID)
  - `rightsList`(array, 权益列表)
- **关键字段**：核销结果
- **业务用途**：核销选中的权益优惠。

---

## DiscountCore/RollBack
- **调用文件**：`views/park/components/DiscountModel/DiscountModel.js`
- **调用方法**：`rollBackDiscount`
- **所属模块**：优惠核销组件（根路径 `api/discount/`）
- **触发时机**：取消权益时（mType=2）
- **请求参数**：
  - `MallID`(number, 商场ID)
  - `BusiID`(string, 业务ID)
  - `BusiType`(number, 业务类型)
  - `BusinessID`(string, 商户ID)
- **关键字段**：回滚结果
- **业务用途**：回滚已核销的权益优惠。

---

## /YDBonus/GetConfigInfo
- **调用文件**：`views/park/discount/yd/yd.js`
- **调用方法**：`getConfigInfo`
- **所属模块**：移动兑换活动
- **触发时机**：`onLoad`
- **请求参数**：
  - `MallID`(number, 商场ID)
- **关键字段**：`PartnerId`、`ChannelSource`、`Logo`
- **业务用途**：获取移动兑换活动配置信息。

---

## /YDBonus/GetResult
- **调用文件**：`views/park/discount/yd/yd.js`
- **调用方法**：`getResult`
- **所属模块**：移动兑换活动
- **触发时机**：兑换回调后轮询
- **请求参数**：
  - `MallID`(number, 商场ID)
  - `ReqUnix`(number, 请求时间戳)
- **关键字段**：`Status`、`Bonus`、`Amount`
- **业务用途**：轮询查询兑换结果状态。

---

## /YDBonus/GetUseList
- **调用文件**：`views/park/discount/yd/yd.js`
- **调用方法**：`getUseList`
- **所属模块**：移动兑换活动
- **触发时机**：打开兑换记录/返回时
- **请求参数**：
  - `MallID`(number, 商场ID)
- **关键字段**：`Amount`、`Status`
- **业务用途**：获取用户兑换记录列表。

---

## Recommend/GetRecommend
- **调用文件**：`views/park/Order/PayResult.js`
- **调用方法**：`getAdv`
- **所属模块**：缴费结果（根路径 `park_content_api_url`）
- **触发时机**：`onLoad`
- **请求参数**：
  - `RefID`(string, 引用ID)
  - `MallID`(number, 商场ID)
  - `AppId`(string, 应用ID)
  - `ModuleID`(number, 模块ID=2)
  - `SubModuleID`(number, 子模块ID=21)
- **关键字段**：`ResUrl`、`Photo`
- **业务用途**：获取缴费结果页推荐广告位。

---

## api/custom/XCWY/NoCarNotify
- **调用文件**：`views/park/parke/enter/enter.js`、`views/park/parke/exit/exit.js`
- **调用方法**：`getEnter` / `getExit` / `getExitCustom`
- **所属模块**：车场码进出场（定制 `api/custom`）
- **触发时机**：`onLoad`
- **请求参数**：
  - `Type`(number, 类型: 1入场/2出场)
  - `MallID`(number, 商场ID)
  - `OpenID`(string, 小程序OpenID)
  - `ParkCode`(string, 车场码)
  - `DeviceId`(string, 设备ID)
  - `Supplier`(string, 供应商)
  - `Building`(string, 楼宇)
- **关键字段**：`IsFree`、`Plate`、`ParkID`、`NeedLogin`、`UseBarCode`
- **业务用途**：无牌车进出场通知（新超未来定制），查询待通行车辆信息。

---

## api/custom/MallExtentionConfig/GetMallExtentionConfig
- **调用文件**：`views/park/parke/enter/enter.js`
- **调用方法**：`getMallExtentionConfig`
- **所属模块**：车场码进场（定制 `api/custom`）
- **触发时机**：`onLoad` 未登录时
- **请求参数**：
  - `MallID`(number, 商场ID)
  - `ConfigKey`(string, 配置键=NoPlateNeedLogin)
- **关键字段**：`ConfigValue`
- **业务用途**：查询无牌车进场是否需要登录的商场扩展配置。

---

## 辅助文件说明
- **`views/park/utils/util.js`**：网络请求封装（`invokeAPI_Util`/`invokeAPI`/`invokeAPI_Task`）与 `apiPrefix`、`createWholeUrl` 路径拼接，无后端接口调用。关键导出：`invokeAPI_Util`、`invokeAPI`、`invokeAPI_Task`、`apiPrefix`、`createWholeUrl`、`isHasData`、`newGoToPage`、`getCustomized`
- **`views/park/utils/customized.js`**：发票/优惠定制初始化（`invoice.init` 调 `/Invoice/InvoiceSetDZ`，`discount.init` 纯前端互斥规则），关键导出：`invoice.init`、`discount.init`
- **`views/park/components/ModalPark/ModalPark.js`**：车场选择弹窗 UI 组件，无后端接口调用
- **`views/park/components/LXModalPark/LXModalPark.js`**：轮询查费弹窗 UI 组件，无后端接口调用
- **`views/park/components/ModalWX/ModalWX.js`**：微信无感授权引导弹窗 UI 组件，无后端接口调用
- **`views/park/components/ORModal/ORModal.js`**：通用弹窗 UI 组件，无后端接口调用
- **`views/park/components/PhoneModal/PhoneModal.js`**：客服电话弹窗 UI 组件，无后端接口调用
- **`views/park/components/PickView/pickView.js`**：车场选择器 UI 组件，无后端接口调用
- **`views/park/components/PlateKeyBoard/PlateKeyBoard.js`**：车牌键盘 UI 组件，无后端接口调用
- **`views/park/components/WXPlateBtn/WXPlateBtn.js`**：微信车牌按钮 UI 组件，无后端接口调用
- **`views/park/components/invoice/invoice.js`**：发票引导弹窗 UI 组件，无后端接口调用
- **`views/park/outer/outer.js`**：外部跳转中转页，无后端接口调用

---

## 接口汇总表
| 序号 | 接口路径 | 模块 | 调用文件 |
| --- | --- | --- | --- |
| 1 | /Park/GetUserId | 登录校验 | index、FeeDetails |
| 2 | /Park/IndexList | 车场列表 | index、PayByBarcode、ParkMenu、peaceCode |
| 3 | /Park/GetInterfaceStatus | 接口检测 | index |
| 4 | /Park/switchPark(SwitchPark) | 切换车场 | index、peaceCode |
| 5 | /Park/GetCarLocation | 寻车 | FindCar |
| 6 | /Park/GetCarLocationNotCheck | 车位定位 | index、PayResult |
| 7 | /Park/ParkBaseInfo | 缴费说明 | Home/FeeDetails |
| 8 | /Park/ParkBaseInfoWithoutDesc | 车场信息 | FindCar、PayResult、ParkMenu、parke |
| 9 | /Park/GetParkTel | 客服电话 | Error |
| 10 | /Park/GetParkID | 车场码转ID | parke |
| 11 | /ParkFee/GetOnlyFee | 车费预览 | index |
| 12 | /ParkFee/GetCommonPlateListV2 | 常用车牌 | index、AddBindCar |
| 13 | /ParkFee/DelCommonPlates | 删除车牌 | index、AddBindCar |
| 14 | /ParkFee/GetParkFeeInit | 车费初始化 | FeeDetails |
| 15 | /ParkFee/GetParkFeeV3 | 车费重算/轮询 | FeeDetails、PayByBarcode |
| 16 | /ParkFee/AddCommonPlateNo | 添加车牌 | FeeDetails |
| 17 | /ParkFee/PayFeeV31En | 缴费下单(加密) | FeeDetails、FeeSnapShot |
| 18 | /ParkFee/CancelOrderV3 | 取消订单 | FeeDetails、FeeSnapShot |
| 19 | /ParkFee/GetFeeSnapShot | 订单快照 | FeeSnapShot |
| 20 | /ParkFee/GetParkFeeOrderDetailV3 | 订单详情 | Details、PayResult |
| 21 | /ParkFee/GetParkFeeOrderListNew | 缴费记录 | List |
| 22 | /ParkFee/GetListICenter | 可开票记录 | ApplyInvoice |
| 23 | /ParkFee/InvoiceList | 开票列表(定制) | CsdApply |
| 24 | /ParkFee/HandlePayCenterOrderState | 处理支付状态 | PayResult |
| 25 | /ParkFee/GetPayCenterOrderState_New | 轮询支付结果 | PayResult |
| 26 | /BindCar/GetParkAuthConfig | 免密授权配置 | 绑车、车费 |
| 27 | /BindCar/GetAuthConfig | 授权渠道 | BindCarManageEdit |
| 28 | /BindCar/GetAuthConfig_min | 精简授权配置 | AddBindCar |
| 29 | /BindCar/GetBindCarInfo_min | 绑车列表V2 | BindCarManageV2 |
| 30 | /BindCar/GetBindCarManageInfoV3 | 绑车列表 | BindCarManage |
| 31 | /BindCar/GetBindCarAuthInfo | 授权状态 | AddBindCar、BindCarManageV2 |
| 32 | /BindCar/GetBindCarWeixin | 微信授权 | AddBindCar、BindCarManageV2、Edit、WXNoSecParking |
| 33 | /BindCar/GetBindCarWeixinPoint | 微信分授权 | AddBindCar、BindCarManageV2 |
| 34 | /BindCar/GetJDNetPayment | 京东网付 | AddBindCar、BindCarManageV2 |
| 35 | /BindCar/GetJDPayCancelPayment | 取消京东免密 | BindCarManageV2 |
| 36 | /BindCar/BindCarV3 | 绑定车辆 | AddBindCar |
| 37 | /BindCar/GetBindCarCondition | 绑车条件 | PayResult |
| 38 | /BindCar/UnBindCar | 解绑车辆 | BindCarManageV2、Edit |
| 39 | /BindCar/UnBindCarCMB | 招行解绑 | BindCarManageV2 |
| 40 | /BindCar/GetOfflineOrderRecordV3 | 权益列表V3 | AddBindCar、BindCarManageV2 |
| 41 | /BindCar/GetOfflineOrderRecord | 权益列表 | UserDeductionTypes |
| 42 | /BindCar/GetUserDeductionTypes | 用户权益 | AddBindCar、BindCarManageV2、UserDeductionTypes |
| 43 | /BindCar/BindUserDeductionTypesV3 | 保存权益 | AddBindCar、BindCarManageV2、UserDeductionTypes |
| 44 | /Invoice/ApplyIC | 电子开票 | ApplyInvoice、Details、PayResult、peaceCode |
| 45 | /Invoice/Apply | 普通开票 | PayResult、CsdApply |
| 46 | /Invoice/InvoiceSet | 开票设置 | ApplyInvoice、List、PayResult |
| 47 | /Invoice/InvoiceSetDZ | 电票配置 | customized |
| 48 | /Invoice/Detail | 发票详情 | CsdDetails |
| 49 | /UUIDInfo/AddUuidInfo | 上报UUID | index、FeeDetails、PayByBarcode |
| 50 | DiscountCore/QueryEn | 查优惠规则 | DiscountModel |
| 51 | DiscountCore/Deduct | 核销权益 | DiscountModel |
| 52 | DiscountCore/RollBack | 回滚权益 | DiscountModel |
| 53 | /YDBonus/GetConfigInfo | 兑换配置 | yd |
| 54 | /YDBonus/GetResult | 兑换结果 | yd |
| 55 | /YDBonus/GetUseList | 兑换记录 | yd |
| 56 | Recommend/GetRecommend | 推荐广告 | PayResult |
| 57 | api/custom/XCWY/NoCarNotify | 无车进出场 | parke |
| 58 | api/custom/MallExtentionConfig/GetMallExtentionConfig | 进场登录配置 | parke/enter |

---

## 关键业务流程串联
### 停车缴费主流程
1. 首页 `index` 调 `/Park/IndexList` 获取车场并 `/Park/switchPark` 切换车场
2. 输入车牌调 `/ParkFee/GetOnlyFee` 预览车费，进入车费详情 `FeeDetails`
3. `FeeDetails` 调 `/ParkFee/GetParkFeeInit` 初始化，切换优惠后 `/ParkFee/GetParkFeeV3` 重算
4. 点击支付调 `/ParkFee/PayFeeV31En`（加密）下单
5. 跳转 `PayResult` 调 `/ParkFee/GetPayCenterOrderState_New` 轮询支付结果，成功后 `/Park/GetCarLocationNotCheck` 展示车位

### 无感支付绑车流程
1. `AddBindCar` 调 `/BindCar/GetAuthConfig_min` 获取渠道，`/BindCar/GetBindCarAuthInfo` 查授权状态
2. 选择渠道调 `/BindCar/GetBindCarWeixin`(Point) 或 `/BindCar/GetJDNetPayment` 跳转授权
3. 调 `/BindCar/BindCarV3` 完成绑车，`/BindCar/BindUserDeductionTypesV3` 保存权益设置
4. 管理页 `BindCarManageV2` 调 `/BindCar/GetBindCarInfo_min` 展示，`/BindCar/UnBindCar` 解绑

### 发票开具流程
1. `ApplyInvoice` 调 `/Invoice/InvoiceSet` 判断开票类型，`/ParkFee/GetListICenter` 拉取可开票记录
2. 选择订单调 `/Invoice/ApplyIC`（或 `/Invoice/Apply`）提交申请并跳转开票中心
3. 定制场景（长沙）走 `CsdApply` → `/ParkFee/InvoiceList` + `/Invoice/Apply`，详情 `/Invoice/Detail`