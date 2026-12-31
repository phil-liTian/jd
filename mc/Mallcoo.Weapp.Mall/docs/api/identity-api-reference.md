# identity(身份/协议) 接口调用清单

> 本文档整理 `views/identity/` 模块下所有页面调用的后端接口，用于接口维护与知识检索。接口通过 `common.invokeAPI` 调用，根路径常量定义于 `utils/config/api.js`。

## 模块概览
- `agreement/`：用户协议/隐私协议展示页，兼容新旧多版本协议（有接口调用）
- `relatedMemberAgreement/`：金币乐园关联会员协议展示页（有接口调用）

## API 根路径约定
- `api.ApiRootUrl_User` → `getApp().globalData.domain + 'api/user/'`，用户协议/隐私协议相关接口前缀
- `api.GoldMemberGetAgreement` → `ApiRootUrl_GoldParadise + 'Member/GetAgreement'`，金币乐园用户协议接口

---

## api/user/Agreement/GetNewUserAgreementConfig
- **调用文件**：`views/identity/agreement/agreement.js`
- **调用方法**：`getUserAgreementConfig`
- **所属模块**：用户协议
- **触发时机**：无 id 且无 config 参数（老版本无id场景）进入用户协议页时调用
- **请求参数**：
  - `MallID`(string, 商场ID)
- **关键字段**：`IsOpenUserAgreement`、`UserAgreement`、`AgreementShowType`、`Type`、`ID`、`AgreementName`、`PrivacyAgreementName`
- **业务用途**：获取新版本用户协议配置，仅兼容标准显示模式(AgreementShowType=0)，取出协议ID、名称与类型后组装 config 并调用 getUserAgreement 拉取协议内容。

---

## api/user/Agreement/GetUserAgreementContent
- **调用文件**：`views/identity/agreement/agreement.js`
- **调用方法**：`getUserAgreement`
- **所属模块**：用户协议
- **触发时机**：存在 config 参数或经 getUserAgreementConfig 组装 config 后调用
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `ID`(string, 协议ID)
  - `Type`(number, 协议类型，1商场协议/2集团协议)
  - `AgreementShowType`(number, 协议显示模式，0标准/1自定义/2自定义2.0)
- **关键字段**：`AgreementContent`、`PrivacyAgreementContent`
- **业务用途**：获取新版本协议内容，根据页面 type 区分展示用户协议(agre)或隐私协议(private)内容并渲染标题与正文。

---

## api/user/Agreement/GetPrivacyAgreementContent
- **调用文件**：`views/identity/agreement/agreement.js`
- **调用方法**：`getPrivacyAgreement`
- **所属模块**：隐私协议
- **触发时机**：协议名为 privacy 且无 id 时进入页面调用
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `ID`(string, 协议ID)
  - `Type`(number, 协议类型)
  - `AgreementShowType`(number, 协议显示模式)
- **关键字段**：`AgreementContent`
- **业务用途**：获取新版本游客隐私协议内容并渲染标题与正文。

---

## api/user/Agreement/GetUserAgreementConfig
- **调用文件**：`views/identity/agreement/agreement.js`
- **调用方法**：`getOldUserAgreement`
- **所属模块**：用户协议(老版本)
- **触发时机**：存在 id 参数且协议名为 user 时进入页面调用（兼容定制项目过渡）
- **请求参数**：
  - `MallID`(string, 商场ID)
- **关键字段**：`IsOpenUserAgreement`、`UserAgreement`、`AgreementShowType`、`CustomUserAgreementList`、`AgreementName`、`AgreementContent`
- **业务用途**：获取老版本用户协议配置，支持标准(0)与自定义2.0(2)模式，标准模式按 type 取用户/隐私协议名与内容，自定义2.0模式按 id 从 CustomUserAgreementList 匹配对应协议项渲染。

---

## api/user/Agreement/GetPrivacyAgreement
- **调用文件**：`views/identity/agreement/agreement.js`
- **调用方法**：`getOldPrivacyAgreement`
- **所属模块**：隐私协议(老版本)
- **触发时机**：存在 id 参数且协议名为 privacy 时进入页面调用（兼容定制项目过渡）
- **请求参数**：
  - `MallID`(string, 商场ID)
- **关键字段**：`PrivacyAgreementName`、`PrivacyAgreementContent`、`AgreementShowType`、`CustomUserAgreementList`
- **业务用途**：获取老版本游客隐私协议，支持标准(0)与自定义2.0(2)模式，自定义模式按 id 从列表匹配对应协议项渲染标题与正文。

---

## Member/GetAgreement (金币乐园)
- **调用文件**：`views/identity/relatedMemberAgreement/relatedMemberAgreement.js`
- **调用方法**：`getAgreement`
- **所属模块**：关联会员协议
- **触发时机**：进入关联会员协议页 onLoad 时调用
- **请求参数**：
  - `MallID`(string, 商场ID)
- **关键字段**：`Content`、`Title`
- **业务用途**：获取金币乐园关联会员协议的标题与内容并渲染展示。对应接口常量 `api.GoldMemberGetAgreement`。

---

## 接口汇总表
| 序号 | 接口路径 | 模块 | 调用文件 |
| --- | --- | --- | --- |
| 1 | api/user/Agreement/GetNewUserAgreementConfig | 用户协议 | agreement/agreement.js |
| 2 | api/user/Agreement/GetUserAgreementContent | 用户协议 | agreement/agreement.js |
| 3 | api/user/Agreement/GetPrivacyAgreementContent | 隐私协议 | agreement/agreement.js |
| 4 | api/user/Agreement/GetUserAgreementConfig | 用户协议(老版本) | agreement/agreement.js |
| 5 | api/user/Agreement/GetPrivacyAgreement | 隐私协议(老版本) | agreement/agreement.js |
| 6 | Member/GetAgreement(金币乐园) | 关联会员协议 | relatedMemberAgreement/relatedMemberAgreement.js |

---

## 关键业务流程串联
### 协议展示分支流程
1. `agreement.js` onLoad 根据参数 id/config/name 分流
2. 有 id：老版本，user 走 `GetUserAgreementConfig`、privacy 走 `GetPrivacyAgreement`
3. 无 id 且有 config：新标准版本，user 走 `GetUserAgreementContent`、privacy 走 `GetPrivacyAgreementContent`
4. 无 id 且无 config：user 先走 `GetNewUserAgreementConfig` 组装 config 再走 `GetUserAgreementContent`

### 金币乐园关联会员协议
1. `relatedMemberAgreement.js` onLoad 调用 `Member/GetAgreement` 获取协议标题与内容并渲染