# 公共组件包（views/commonPackage）接口调用清单

> 本文档沉淀 `views/commonPackage` 目录下各组件调用的后端接口清单。每个接口独立成段，便于 Dify 切片检索。

## 模块概览
公共组件包共 3 个组件：
- `components/mc-jdcode/` 验证码组件：兼容京东云验证码（v2）与自研图形验证码（v1），支持获取版本、获取 sessionId、获取图形验证码、校验图形验证码
- `components/mc-quan/` 券组件：券列表、券详情、券码弹窗、口令核销、定位核销范围校验，支持长按查看详情与自定义文案
- `components/mc-quanToast/` 券弹窗组件：与 `mc-quan` 接口调用基本一致，通过 `toastData` 属性接收数据后展示券详情或券码弹窗

3 个组件均调用后端接口。辅助文件 `mc-quan/utils/rpx2px.js` 为单位换算工具，无接口调用。

## API 根路径约定
- `ApiRootUrl_User` → `{domain}api/user/`，用户域名，用于图形验证码相关接口（获取版本、sessionId、图形验证码、校验）
- `apiDomain`（`mc-quan`、`mc-quanToast` 内部定义） → `{domain}a/coupon/API`，券域名，用于券列表、券详情、券码、口令核销、定位核销校验
- `home_mDomain`（`mc-quan`、`mc-quanToast` 内部定义） → `{domain}a/home`，用于拼接二维码/条码图片 URL（非接口调用）

---

## GraphicVcode/GetCaptchaVersion
- **调用文件**：`views/commonPackage/components/mc-jdcode/mc-jdcode.js`
- **调用方法**：`getCaptchaVersion`
- **所属模块**：验证码组件
- **触发时机**：`initJdcaptcha` 初始化插件时调用，最多重试 3 次获取 sessionId，每次调用 `getSessionId` 之前先调用；3 次失败后最后再调用一次确定使用版本
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `Scene`(string, 业务场景：register、passwordreset、changemobile、login)
- **关键字段**：`m`、`d`
- **业务用途**：获取验证码版本。返回 `d=1` 表示自研图形验证码，调用 `getGraphicVcode` 直接获取图形验证码；`d=2` 表示京东云验证码，继续调用 `getSessionId` 获取 sessionId 后初始化京东插件。失败时根据重试逻辑回退到自研版本。

---

## GraphicVcode/GetSlideSessionId
- **调用文件**：`views/commonPackage/components/mc-jdcode/mc-jdcode.js`
- **调用方法**：`getSessionId`
- **所属模块**：验证码组件
- **触发时机**：`initJdcaptcha` 中获取到 `getCaptchaVersion` 返回 `version=2`（京东版本）后调用
- **请求参数**：
  - `ClientType`(string, 固定 'wxapp')
  - `IP`(string, 本地 IP 地址，通过 `wx.getLocalIPAddress` 获取)
  - `UserAgent`(string, 拼接的 UA 字符串，通过 `wx.getSystemInfoSync` 拼接)
- **关键字段**：`m`、`d`、`d.SessionId`、`d.AppId`、`d.SceneId`
- **业务用途**：获取京东云验证码的 sessionId。成功后暂存 `AppId`、`SceneId`、`SessionId`，并调用 `myJcapPlugin.init()` 初始化京东验证码插件。失败时 toast 提示错误信息并进入重试逻辑。

---

## GraphicVcode/Get
- **调用文件**：`views/commonPackage/components/mc-jdcode/mc-jdcode.js`
- **调用方法**：`getGraphicVcode`
- **所属模块**：验证码组件
- **触发时机**：`initJdcaptcha` 中获取到 `getCaptchaVersion` 返回 `version=1`（自研版本）时调用；或获取京东插件失败（`requirePlugin.async('jcapPlugin')` 异常）时直接调用；或 3 次重试均失败且最终版本为 1 时调用
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `Scene`(int, 老版业务场景：注册1、重置密码2、修改手机3、登录4)
  - `Type`(int, 固定 2)
  - `Width`(int, 固定 60)
  - `Height`(int, 固定 30)
- **关键字段**：`d.Image`、`d.Keyword`
- **业务用途**：获取自研图形验证码图片。返回图片 URL（`Image`）与关键字（`Keyword`），写入 `graphicVcodeImg` 与 `graphicVcodeKeyword`，用于后续校验。

---

## GraphicVcode/CheckWeb
- **调用文件**：`views/commonPackage/components/mc-jdcode/mc-jdcode.js`
- **调用方法**：`checkGraphicVcode`
- **所属模块**：验证码组件
- **触发时机**：`handleConfirm` 用户输入图形验证码后点击确认时调用（`common.throttle` 节流 500ms）
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `Scene`(int, 老版业务场景)
  - `Type`(int, 固定 2)
  - `Keyword`(string, 图形验证码关键字，由 `getGraphicVcode` 返回)
  - `VCode`(string, 用户输入的图形验证码)
- **关键字段**：`m`、`e`
- **业务用途**：校验自研图形验证码。`m=1` 校验通过，触发 `callbackOptions.success` 回调返回 `version=1`、`graphicVcode`、`graphicVcodeKeyword`、`loadPlugin`，并关闭弹窗；校验失败 toast 提示错误信息。`loadPlugin=false` 时表示使用自研版本，无需加载京东插件。

---

## /mycoupon/CheckMobileAuth
- **调用文件**：`views/commonPackage/components/mc-quan/mc-quan.js`、`views/commonPackage/components/mc-quan/mc-quanToast.js`
- **调用方法**：`CheckMobileAuth`、`closeBindMobile`
- **所属模块**：券组件、券弹窗组件
- **触发时机**：`mc-quan` 在 `customQuanData` 属性变化时（`BusinessIDList` 非空或 `quanCode` 存在）调用；`mc-quanToast` 在 `toastData` 属性变化时调用；`closeBindMobile` 关闭绑定手机号弹框后重新调用
- **请求参数**：
  - `MallID`(string, 商场ID)
- **关键字段**：`m`、`d`
- **业务用途**：检查手机号码是否通过验证。`m=1` 且 `d=true` 时标记 `isLogin=true`，避免重复调用；无论结果如何均执行回调函数，继续后续业务（拉取券列表或打开券码弹窗）。失败时也执行回调以保证业务流程不中断。

---

## /CouponRule/GetRuleByPutIDs
- **调用文件**：`views/commonPackage/components/mc-quan/mc-quan.js`、`views/commonPackage/components/mc-quan/mc-quanToast.js`
- **调用方法**：`GetRuleByPutIDs`、`GetRuleInfo`
- **所属模块**：券组件、券弹窗组件
- **触发时机**：`mc-quan` 在 `customQuanData` 属性变化且 `quanList` 非空、`longTouch` 为 false 时调用；`GetRuleInfo` 在 `GetInfoGroup` 成功后且 `longTouch=true` 时调用补充规则信息
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `PICMIDList`(array, 券投放ID列表，从外部传入的 `quanList` 提取 `ID`)
- **关键字段**：`d`、`d.PICMID`、`d.CouponRuleID`、`d.Type`、`d.Verification`、`d.JoinShopList`、`d.MallLogo`、`d.PlatformType`、`d.ReduceMoney`、`d.DiscountAmount`、`d.InsteadMoney`、`d.InsteadTime`
- **业务用途**：根据投放ID列表批量查询券规则。返回数据按 `PICMIDList` 顺序排序，处理商户 logo（默认图、72x72 缩略图、多商户排序）、券类型图标（`getIconName`）、右侧描述（金额/折扣/时长）。`mc-quan` 额外合并外部 `quanText`、`title`、`disabled`、`Status`、`UserGetCount`、`CID`、`quanExtData`、`IsShowLeftCouponCount` 等字段，并计算券卡片高度通过 `getquanHeight` 事件回传。多商户时通过 `createSelectorQuery` 计算首行可展示商户数，超出的截断为「···」。`GetRuleInfo` 仅将规则信息合并到已存在的 `quanListData` 中。

---

## /CouponRule/GetRuleTemplate
- **调用文件**：`views/commonPackage/components/mc-quan/mc-quan.js`、`views/commonPackage/components/mc-quan/mc-quanToast.js`
- **调用方法**：`GetRuleTemplate`、`getDetail`、`showDetails`
- **所属模块**：券组件、券弹窗组件
- **触发时机**：`mc-quan` 在 `longTouch=true` 时长按券触发 `getDetail` 调用，或点击「查看详情」触发 `showDetails` 调用；`mc-quanToast` 在 `toastData.toastType=1` 时调用
- **请求参数**：
  - `RuleID`(string, 券规则ID)
  - `GroupID`(string, 分组ID，存在且大于 0 时传，否则传 `MallID`)
  - `MallID`(string, 商场ID，`GroupID` 不存在时传)
- **关键字段**：`d`、`d.Desc`、`d.JoinShopList`、`d.JoinMallList`、`d.PartTimeList`、`d.DPTList`、`d.Type`、`d.Verification`、`d.Remark1`~`Remark10`
- **业务用途**：获取券详情模板。处理详情描述（包裹 div 与 white-space 样式）、商户 logo、使用时间段（`GetUseTimeObj` 将星期与时间段合并展示）、可用商户列表（按商场分组，再按商户类型分类）。多商户时通过 `createSelectorQuery` 计算是否展示「展开更多」按钮。`mc-quan` 额外将外部 `promotion` 规则信息附加到详情；`isnewToast=true` 时通过 `showQuanToast` 事件外抛，否则直接展示详情弹窗并初始化滚动高度。

---

## /CouponInfo/GetInfoGroup
- **调用文件**：`views/commonPackage/components/mc-quan/mc-quan.js`、`views/commonPackage/components/mc-quan/mc-quanToast.js`
- **调用方法**：`GetInfoGroup`、`GetPopInfo`、`showCodePop`
- **所属模块**：券组件、券弹窗组件
- **触发时机**：`mc-quan` 在 `customQuanData` 属性变化且 `BusinessIDList` 非空时（`CheckMobileAuth` 通过后）调用 `GetInfoGroup`；点击券码入口触发 `showCodePop` 调用 `GetPopInfo`；`isOnlyQuanToast && list.length==1` 时调用 `GetPopInfo`。`mc-quanToast` 同样在初始化时调用
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `BusinessIDList`(array, 业务ID列表，`GetInfoGroup` 必传；`GetPopInfo` 也传)
  - `RuleNo`(string, 券规则编号，仅 `GetPopInfo` 传)
- **关键字段**：`d`、`d.RuleNo`、`d.Type`、`d.ShowType`、`d.IsPwdForVerify`、`d.IsPartTimeUse`、`d.IsUseDist`、`d.GetInfoGroupCouponList`、`d.GetInfoGroupCouponList[].VCode`、`d.GetInfoGroupCouponList[].State`、`d.GetInfoGroupCouponList[].UseState`、`d.GetInfoGroupCouponList[].CouponID`、`d.GetInfoGroupCouponList[].EnableTime`、`d.GetInfoGroupCouponList[].OverdueTime`、`d.GetInfoGroupCouponList[].ServerTime`、`d.GetInfoGroupCouponList[].PartTimeList`、`d.GetInfoGroupCouponList[].DPTList`
- **业务用途**：查询券码分组信息。`GetInfoGroup` 用于初始化券列表，处理商户 logo、券码日期格式化（`yyyy-MM-dd HH:mm`）、商户排序、券类型图标、右侧描述。`GetPopInfo` 用于打开券码弹窗前获取最新券码信息，返回 `list[0]` 后调用 `openCodePop` 展示。`openCodePop` 根据 `ShowType` 生成二维码（`CreateQrCode`，372rpx 宽高）或条码（`CreateBarCode`，长度 >29 用 540x178，否则 460x152）URL，格式化券码（每 4 位加空格），并根据 `State`/`UseState` 计算展示状态（暂未生效=6、不在可用时段=3、已核销=2、已过期=5、已使用=4、入场券未生效=9）。`IsUseDist=true` 时触发 `limitUseByLocation` 进行定位核销范围校验。

---

## /CouponCheck/CheckUseDist
- **调用文件**：`views/commonPackage/components/mc-quan/mc-quan.js`、`views/commonPackage/components/mc-quan/mc-quanToast.js`
- **调用方法**：`limitUseByLocationCheck`
- **所属模块**：券组件、券弹窗组件
- **触发时机**：`openCodePop` 中检测到 `IsUseDist=true` 时触发 `limitUseByLocation`，获取定位成功后调用 `limitUseByLocationCheck`
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `Loc`(object, 定位信息)
    - `Longitude`(number, 经度)
    - `Latitude`(number, 纬度)
  - `CouponIDList`(array, 券ID列表，从 `quanCodeData.GetInfoGroupCouponList` 提取 `CouponID`)
- **关键字段**：`d`、`d.CheckUseDistList`、`d.CheckUseDistList[].CouponID`、`d.CheckUseDistList[].CheckOK`
- **业务用途**：根据定位校验券核销范围。成功后设置 `showTypeLimit=2`（已授权定位），遍历 `CheckUseDistList` 将 `CheckOK` 写入对应券的 `checkPass` 字段，控制券码是否可核销。定位失败或频繁调用时设置 `showTypeLimit=1`（未授权定位），toast 提示「请开启定位，并于一分钟后重试」，并尝试从缓存读取历史定位。

---

## /mycoupon/PasswordVerification
- **调用文件**：`views/commonPackage/components/mc-quan/mc-quan.js`、`views/commonPackage/components/mc-quan/mc-quanToast.js`
- **调用方法**：`PwdForVerify`、`cfCode`
- **所属模块**：券组件、券弹窗组件
- **触发时机**：用户在券码弹窗中输入口令并点击核销按钮（`cfCode`）时调用，防重复点击（`isClick` 标志）
- **请求参数**：
  - `vcode`(string, 券码)
  - `pwd`(string, 用户输入的口令)
  - `mallID`(string, 商场ID)
  - `ChangeChannel`(int, 核销渠道，固定 `_type=3`)
- **关键字段**：`m`、`e`
- **业务用途**：口令核销券码。调用前先展示「核销中」状态（`showStatus=8`），成功后展示「核销成功」状态（`showStatus=1`）并 toast 提示。失败时根据 `m` 状态码处理：`m=29` 跳转登录页，`m=634` 提示「口令核销功能已关闭」，其他展示 `res.e` 错误信息，统一展示「核销失败」状态（`showStatus=7`）并启动 3 秒倒计时关闭弹窗。

---

## 辅助文件说明
- **`components/mc-quan/utils/rpx2px.js`**：rpx 转 px 单位换算工具，用于计算券二维码宽高（372rpx），无后端接口调用。
- **`components/mc-jdcode/mc-jdcode.js` 中的 `getIP`、`getUserAgent`、`getVerifyParms`、`getInstance`**：分别为获取本地 IP（`wx.getLocalIPAddress`）、获取 UA（`wx.getSystemInfoSync`）、拼接验证参数、获取京东插件实例，无后端接口调用。
- **`components/mc-quan/mc-quan.js` 与 `mc-quanToast.js` 中的 `GetLogo`、`GetRightDesc`、`GetRemarkList`、`GetUseTimeObj`、`GetWeekInfo`、`GetTime`、`getIconName`、`isTimeInRange`、`formatVCode`、`initHeight`**：分别为商户 logo 处理、右侧描述计算、备用字段解析、使用时间段格式化、星期转换、时间格式化、券类型图标、时间范围判断、券码格式化、滚动高度初始化，无后端接口调用。

---

## 接口汇总表
| 序号 | 接口路径 | 模块 | 调用文件 |
|------|---------|------|---------|
| 1 | GraphicVcode/GetCaptchaVersion | 验证码 | mc-jdcode/mc-jdcode.js |
| 2 | GraphicVcode/GetSlideSessionId | 验证码 | mc-jdcode/mc-jdcode.js |
| 3 | GraphicVcode/Get | 验证码 | mc-jdcode/mc-jdcode.js |
| 4 | GraphicVcode/CheckWeb | 验证码 | mc-jdcode/mc-jdcode.js |
| 5 | /mycoupon/CheckMobileAuth | 券、券弹窗 | mc-quan/mc-quan.js、mc-quan/mc-quanToast.js |
| 6 | /CouponRule/GetRuleByPutIDs | 券、券弹窗 | mc-quan/mc-quan.js、mc-quan/mc-quanToast.js |
| 7 | /CouponRule/GetRuleTemplate | 券、券弹窗 | mc-quan/mc-quan.js、mc-quan/mc-quanToast.js |
| 8 | /CouponInfo/GetInfoGroup | 券、券弹窗 | mc-quan/mc-quan.js、mc-quan/mc-quanToast.js |
| 9 | /CouponCheck/CheckUseDist | 券、券弹窗 | mc-quan/mc-quan.js、mc-quan/mc-quanToast.js |
| 10 | /mycoupon/PasswordVerification | 券、券弹窗 | mc-quan/mc-quan.js、mc-quan/mc-quanToast.js |

---

## 关键业务流程串联
### 流程1：验证码初始化与校验
1. 业务页面调用 `mc-jdcode` 的 `init` 方法，传入 `mobileScene`、`versionScene` 与回调配置
2. 组件显示弹窗，尝试 `requirePlugin.async('jcapPlugin')` 加载京东插件
3. 加载成功后调用 `initJdcaptcha`：先 `getCaptchaVersion` 获取版本，最多重试 3 次
4. `version=1`（自研）：调用 `getGraphicVcode`（`GraphicVcode/Get`）获取图形验证码图片与关键字
5. `version=2`（京东）：调用 `getSessionId`（`GraphicVcode/GetSlideSessionId`）获取 sessionId，成功后初始化京东插件
6. 3 次失败后最后调用一次 `getCaptchaVersion` 确定版本，回退到自研图形验证码
7. 自研版本下用户输入图形验证码，点击确认触发 `checkGraphicVcode`（`GraphicVcode/CheckWeb`）校验
8. 校验通过后通过 `callbackOptions.success` 回调返回 `version=1`、`graphicVcode`、`graphicVcodeKeyword`、`loadPlugin`
9. 京东版本下用户完成滑动验证，触发 `onSuccess` 回调，返回 `version=2`、`VerifyToken` 与验证参数

### 流程2：券列表展示
1. 业务页面通过 `customQuanData` 属性传入券数据（`quanList` 或 `BusinessIDList`）
2. `mc-quan` 监听属性变化：`quanList` 非空且非长按时调用 `GetRuleByPutIDs`（`/CouponRule/GetRuleByPutIDs`）拉取券规则
3. `BusinessIDList` 非空时先调用 `CheckMobileAuth`（`/mycoupon/CheckMobileAuth`）校验手机号，通过后调用 `GetInfoGroup`（`/CouponInfo/GetInfoGroup`）
4. 接口返回后处理商户 logo、券类型图标、右侧描述、商户排序、多商户截断
5. `longTouch=true` 时额外调用 `GetRuleInfo`（`/CouponRule/GetRuleByPutIDs`）补充规则信息到已存在的 `quanListData`

### 流程3：券详情查看
1. 用户点击券卡片或长按（`longTouch=true`）触发 `showDetails` 或 `getDetail`
2. 调用 `GetRuleTemplate`（`/CouponRule/GetRuleTemplate`）拉取券详情
3. 接口返回后处理详情描述、使用时间段、可用商户列表（按商场与商户类型分组）
4. `isnewToast=true` 时通过 `showQuanToast` 事件外抛给父组件展示；否则直接展示详情弹窗并初始化滚动高度

### 流程4：券码弹窗展示
1. 用户点击券码入口触发 `showCodePop`，先 `wx.showLoading`，调用 `GetPopInfo`（`/CouponInfo/GetInfoGroup`）获取最新券码信息
2. 接口返回后调用 `openCodePop` 处理券码：根据 `ShowType` 生成二维码或条码 URL，格式化券码展示
3. 根据 `State`、`UseState` 计算券码展示状态（暂未生效、不在可用时段、已核销、已过期等）
4. `IsUseDist=true` 时触发 `limitUseByLocation`：调用 `wx.getLocation` 获取定位
5. 定位成功后调用 `limitUseByLocationCheck`（`/CouponCheck/CheckUseDist`）校验核销范围，将 `CheckOK` 写入券的 `checkPass` 字段
6. 定位失败时设置 `showTypeLimit=1` 提示用户开启定位，并尝试从缓存读取历史定位

### 流程5：口令核销
1. 用户在券码弹窗中输入口令，触发 `commandInput` 更新 `commandVal` 与 `active` 状态
2. 用户点击核销按钮触发 `cfCode`，校验口令非空后调用 `PwdForVerify`（`/mycoupon/PasswordVerification`）
3. 调用前展示「核销中」状态（`showStatus=8`），设置 `isClick=true` 防重复点击
4. 成功后展示「核销成功」状态（`showStatus=1`）并 toast 提示
5. 失败时根据 `m` 状态码处理：`m=29` 跳转登录页，`m=634` 提示「口令核销功能已关闭」，其他展示错误信息
6. 失败统一展示「核销失败」状态（`showStatus=7`）并启动 3 秒倒计时关闭弹窗
