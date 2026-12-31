# invoicecenter(发票中心) 接口调用清单

> 本文档整理 `views/invoicecenter/` 模块下所有页面调用的后端接口，用于接口维护与知识检索。所有接口均通过 `common.invokeAPI` 调用，请求域名拼接 `api.ApiRootUrl_Invoicecenter` 常量。

## 模块概览
- `list/`：发票订单列表页（有接口调用）
- `apply/`：开票申请页（填写抬头/接收方式并提交开票）（有接口调用）
- `detail/`：发票详情页（含发送邮箱、下载预览）（有接口调用）
- `applysuccess/`：开票申请成功页（含微信卡包授权、邮箱补发）（有接口调用）
- `applyerror/`：开票申请错误页（无后端接口调用，仅展示参数）

## API 根路径约定
- `api.ApiRootUrl_Invoicecenter` → `getApp().globalData.domain + 'api/invoicecenter/'`，所有发票中心接口均拼接此常量
- `getApp().globalData.domain + 'a/invoicecenter/'` → H5 页面路由前缀，用于跳转列表/详情/申请/错误页

---

## api/invoicecenter/InvoiceOrder/QueryInvoiceOrderList
- **调用文件**：`views/invoicecenter/list/index.js`
- **调用方法**：`getList`
- **所属模块**：发票订单列表
- **触发时机**：进入列表页 `onShow` 时调用，上拉加载 `loadMore` 时复用
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `PageIndex`(number, 页码)
  - `PageSize`(number, 每页条数)
  - `UID`(string, 用户ID，来自 `common.getUid()`)
  - `RefId`(string, 轻用户ID，来自 `common.getLigthUID()`)
- **关键字段**：`InvoiceStatus`、`InvoiceOrderNo`
- **业务用途**：分页获取用户发票订单列表，依据 `InvoiceStatus` 拼接每条记录的跳转 URL（2/3/-3 跳详情页、1 跳申请页），单条结果时自动 `redirectTo` 详情或申请页；无数据时显示空态，错误码 `m=320` 跳登录页。

---

## api/invoicecenter/InvoiceOrder/QueryInvoiceConfig
- **调用文件**：`views/invoicecenter/apply/index.js`
- **调用方法**：`acceptInvoiceDataF`
- **所属模块**：开票申请-接收方式配置
- **触发时机**：开票申请页 `getDetail` 成功且 `InvoiceStatus === 1` 时调用
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `Busnumber`(string, 业务编号，来自 detailData)
  - `BusinessType`(string, 业务类型，来自 detailData)
- **关键字段**：`Email`、`SMS`、`WeChat`、`Alipay`
- **业务用途**：查询当前订单支持的发票接收方式（邮件/短信/微信卡包/支付宝），任一为真时显示接收方式区域。

---

## api/invoicecenter/InvoiceOrder/SendInvoiceEmail
- **调用文件**：`views/invoicecenter/apply/index.js`、`views/invoicecenter/applysuccess/index.js`
- **调用方法**：`sendEmail`
- **所属模块**：开票申请-邮件发送、申请成功-邮件补发
- **触发时机**：开票申请页用户点击「提交」并通过校验后调用（成功后继续调开票接口）；申请成功页用户填写邮箱后点击发送时调用
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `InvoiceOrderNo`(string, 发票订单号)
  - `Email`(string, 接收邮箱)
  - `Mobile`(string, 接收手机号，仅 apply 页携带)
- **关键字段**：`m`、`e`
- **业务用途**：向用户指定邮箱发送发票。apply 页成功（`res.m == 1`）后继续调用 `submitDataNew` 提交开票申请，失败时 toast 提示 `res.e`；applysuccess 页成功后仅关闭弹窗。

---

## api/invoicecenter/Weixin/GetWxAuthUrl
- **调用文件**：`views/invoicecenter/apply/index.js`、`views/invoicecenter/applysuccess/index.js`
- **调用方法**：`getWxInvoiceData`（apply 页）、`getWxAuthUrl`（applysuccess 页）
- **所属模块**：开票申请-微信授权、申请成功-微信卡包授权
- **触发时机**：apply 页 `onShow` 时调用；applysuccess 页 `onLoad` 时调用（当前被注释未启用）
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `ReturnUrl`(string, 回调地址，apply 页为 `decodeURIComponent(this.callbackurl)`，applysuccess 页为 `this.pageUrl + '&isback = 1'`)
  - `InvoiceOrderNo`(string, 发票订单号)
  - `Source`(string, 固定值 `'wxa'`)
- **关键字段**：`d`（格式 `appid@authurl`）
- **业务用途**：获取微信卡包授权小程序的 appid 与 path，返回值以 `@` 分隔解析为 `appid` 与 `authurl`，供 `wx.navigateToMiniProgram` 跳转微信卡包授权小程序。

---

## api/invoicecenter/InvoiceOrder/QueryInvoiceOrder
- **调用文件**：`views/invoicecenter/apply/index.js`、`views/invoicecenter/detail/index.js`
- **调用方法**：`getDetail`
- **所属模块**：开票申请-订单详情、发票详情
- **触发时机**：apply 页 `onShow` 时调用；detail 页 `onShow` 时调用
- **请求参数**：
  - `MallID`(string, 商场ID，detail 页支持传入 `InvoiceMallId` 跨商场电商发票场景)
  - `InvoiceOrderNo`(string, 发票订单号，来自页面参数 options.orderno)
- **关键字段**：`InvoiceStatus`、`ProjectList`、`ExpiredHour`、`ExpiredMin`、`InvoicingTypes`、`ReturnUrl`、`InvoiceUrl`、`WxCardStatus`、`EmailStatus`、`Email`、`InvoiceStatus_S`
- **业务用途**：查询发票订单详情。apply 页依据 `InvoiceStatus` 分支：1 可申请（格式化过期时间、判断专票/普票、加载接收方式配置）、2/3 已开票跳详情、-3 跳详情、其他跳错误页；detail 页仅在状态为 2/3/-3 时渲染，并依据 `WxCardStatus`/`EmailStatus` 计算微信卡包与邮箱菜单的文案与显隐，回填邮箱地址。

---

## api/invoicecenter/TaxCompany/QueryTaxCompanyList
- **调用文件**：`views/invoicecenter/apply/index.js`
- **调用方法**：`queryTaxList`
- **所属模块**：开票申请-抬头搜索
- **触发时机**：用户在企业抬头输入框输入内容（非税号字段）并触发防抖回调时调用
- **请求参数**：
  - `TName`(string, 抬头名称关键字)
  - `mallID`(string, 商场ID)
- **关键字段**：`Name`、`TaxPayerNo`、`Address`、`Phone`（搜索结果项字段）
- **业务用途**：根据用户输入的关键字下拉搜索企业抬头列表，用户选中后回填抬头名称、税号、地址、电话等字段，并触发校验。

---

## api/invoicecenter/InvoiceOrder/OpenInvoice
- **调用文件**：`views/invoicecenter/apply/index.js`
- **调用方法**：`submitDataNew`（由 `submitData` 节流函数调用 `sendEmail` 成功后触发）
- **所属模块**：开票申请-提交开票
- **触发时机**：用户点击「提交」按钮，通过校验且 `SendInvoiceEmail` 成功（`res.m == 1`）后调用
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `InvoiceOrderNo`(string, 发票订单号)
  - `invoiceType`(number, 抬头类型，1 企业 2 个人)
  - `InvoicingType`(number, 发票种类，1 普票 2 专票)
  - `Purchaser`(object, 购方信息)
    - `InvoiceTitle`(string, 抬头名称)
    - `Address`(string, 地址)
    - `Phone`(string, 电话)
    - `DepositBank`(string, 开户银行)
    - `BankAccount`(string, 银行账号)
    - `Remark`(string, 备注)
    - `TaxPayerNo`(string, 税号，仅企业抬头时携带)
- **关键字段**：`d`
- **业务用途**：提交开票申请并跳转至申请成功页（携带订单号与回调地址）；失败时按错误码 `m` 跳转错误页：-2 超时、-1 提交失败、-3 提交超时需重新申请，其余读取 `res.e` 提示。

---

## api/invoicecenter//InvoiceEmail/SendEmail
- **调用文件**：`views/invoicecenter/detail/index.js`
- **调用方法**：`sendEmail`
- **所属模块**：发票详情-邮件发送
- **触发时机**：用户在详情页点击「发送至邮箱」按钮并填写合法邮箱后调用
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `InvoiceOrderNo`(string, 发票订单号)
  - `Email`(string, 接收邮箱)
- **关键字段**：无（仅依据 success/errorCallback 提示）
- **业务用途**：将已开票的发票 PDF 发送至用户邮箱，成功时 toast「发票发送成功，请查收」并关闭弹窗，失败时 toast「发票发送失败，请重试」。

> 注：调用处路径拼接为 `api.ApiRootUrl_Invoicecenter + '/InvoiceEmail/SendEmail'`，因 `ApiRootUrl_Invoicecenter` 已以 `/` 结尾，实际产生双斜杠 `api/invoicecenter//InvoiceEmail/SendEmail`，后端兼容此路径。文档按代码原样记录。

---

## 辅助文件说明
- **`views/invoicecenter/applyerror/index.js`**：开票错误页，仅展示 `options.title`/`options.msg`/`options.callbackurl` 参数与「完成」按钮跳回 callbackurl 或 `navigateBack`。无后端接口调用。

---

## 接口汇总表
| 序号 | 接口路径 | 模块 | 调用文件 |
| --- | --- | --- | --- |
| 1 | InvoiceOrder/QueryInvoiceOrderList | 发票订单列表 | list/index.js |
| 2 | InvoiceOrder/QueryInvoiceConfig | 开票申请-接收方式 | apply/index.js |
| 3 | InvoiceOrder/SendInvoiceEmail | 开票申请/申请成功-邮件发送 | apply/index.js、applysuccess/index.js |
| 4 | Weixin/GetWxAuthUrl | 开票申请/申请成功-微信授权 | apply/index.js、applysuccess/index.js |
| 5 | InvoiceOrder/QueryInvoiceOrder | 开票申请/发票详情-订单详情 | apply/index.js、detail/index.js |
| 6 | TaxCompany/QueryTaxCompanyList | 开票申请-抬头搜索 | apply/index.js |
| 7 | InvoiceOrder/OpenInvoice | 开票申请-提交开票 | apply/index.js |
| 8 | /InvoiceEmail/SendEmail | 发票详情-邮件发送 | detail/index.js |

---

## 关键业务流程串联
### 流程1：完整开票申请链路
1. 用户进入发票列表页 `list/` → 调用 `InvoiceOrder/QueryInvoiceOrderList` 加载订单列表
2. 用户点击状态为 1 的订单进入开票申请页 `apply/` → 调用 `Weixin/GetWxAuthUrl` 获取微信卡包授权信息，调用 `InvoiceOrder/QueryInvoiceOrder` 加载订单详情
3. 订单详情加载成功后调用 `InvoiceOrder/QueryInvoiceConfig` 获取接收方式配置
4. 用户填写抬头（可调用 `TaxCompany/QueryTaxCompanyList` 搜索企业抬头）与接收邮箱
5. 用户点击「提交」→ 调用 `InvoiceOrder/SendInvoiceEmail` 发送邮件（成功后继续）
6. 邮件发送成功后调用 `InvoiceOrder/OpenInvoice` 提交开票申请 → 跳转申请成功页 `applysuccess/`

### 流程2：发票详情与补发链路
1. 用户从列表点击已开票订单进入详情页 `detail/` → 调用 `InvoiceOrder/QueryInvoiceOrder` 加载详情
2. 详情页依据 `InvoiceStatus`/`WxCardStatus`/`EmailStatus` 渲染微信卡包与邮箱菜单
3. 用户点击「发送至邮箱」→ 调用 `/InvoiceEmail/SendEmail` 发送发票 PDF 至指定邮箱
4. 用户点击「放入微信卡包」→ 通过 `wx.navigateToMiniProgram` 跳转微信卡包授权小程序（appid/authurl 来自申请页或申请成功页的 `Weixin/GetWxAuthUrl`）
