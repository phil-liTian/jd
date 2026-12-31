# 文档平台需求备案

> 项目：Mc.OpenPlatform.MP.WebSite  
> 创建时间：2026-06-02  
> 状态：已实现

---

## 一、需求背景

在 MP 后台站点（`Mc.OpenPlatform.MP.WebSite`）中内嵌一套独立的**开发者文档平台**，面向外部开发者提供 API 文档查阅、实名认证等服务。该文档平台与现有 MP 后台鉴权体系完全隔离，拥有独立的用户账号与认证状态管理。

---

## 二、功能模块说明

### 2.1 用户登录与授权

- **不走 MP 后台原有鉴权**，所有 `/Doc/` 路由均不挂 `CheckLogin` / `CheckPermission` 过滤器。
- 支持账号密码登录，登录态通过 **Session（服务端 Cookie）** 保持，有效期 2 小时。
- 登录前必须勾选同意协议，否则无法提交。

| 功能点 | 说明 |
|--------|------|
| 账号密码登录 | 用户名 + 密码（MD5存储）验证 |
| 协议勾选 | 勾选《开发者用户协议》和《隐私协议》后才能登录 |
| 协议查看 | 点击协议名称弹出全文弹窗（遮罩层，支持点击遮罩关闭） |
| 退出登录 | 清除 Session，跳转登录页 |

**账号来源**：无注册入口，由管理员在 MP 后台（`/DocUserManage/Index`，需原有鉴权）预先创建。

---

### 2.2 文档主页

- **无需登录即可访问**（`/Doc/Index`）。
- 风格参考微信开放平台，主色调淡蓝（`#1a73e8`）+ 白色，独立 Layout（不依赖 `_Layout.cshtml`）。

| 功能点 | 说明 |
|--------|------|
| 顶部导航 | Logo + 快捷导航（产品更新 / 使用说明 / API文档） + 全局搜索框 |
| 全局搜索 | 输入关键词后高亮左侧目录匹配项 |
| 左侧目录树 | 固定侧边栏，树状分组导航（内部发布公告 / OB观星台 / 使用说明 / API文档）|
| 右侧内容区 | 静态富文本内容，通过 URL 参数 `?doc=xxx` 切换显示 |
| 个人中心入口 | 右上角头像（已登录）/ 登录按钮（未登录）|

**文档目录结构（基于网信办备案接口说明文档）：**

```
内部发布公告
  ├── 平台介绍
  └── 版本更新公告
使用说明
  ├── 接入概述
  ├── 请求规范
  └── 响应规范
API文档
  ├── 对话接口（非流式）
  ├── 对话接口（流式）
  └── API Key 说明
```

**接口信息：**
- 接口地址：`https://mp-t.mallcoo.cn/api/aigc/v1/chat/completions`
- 模型：`Qwen3-235B-A22B`
- 认证：Bearer Token（固定 API Key）

---

### 2.3 个人中心与状态管理

- 仅登录后可见，位于页面右上角头像区域。
- **防误触设计**：鼠标悬停（mouseenter）展开下拉菜单，鼠标离开后延迟 300ms 关闭，悬停在菜单本身时不关闭。

| 功能点 | 说明 |
|--------|------|
| 头像展示 | 取昵称首字母大写，蓝色圆形头像 |
| 认证状态徽标 | 未实名：橙色标签"未实名"；已实名：绿色标签"已实名" |
| 菜单入口（未实名） | "立即实名认证" → 跳转 `/Doc/Auth` |
| 菜单入口（已实名） | "认证详情" → 跳转 `/Doc/AuthDetail` |
| 退出登录 | 清除 Session，跳转登录页 |

---

### 2.4 实名认证体系

路由：`/Doc/Auth`，**需要文档平台登录**。

#### 个人实名认证

| 字段 | 类型 | 必填 | 说明 |
|------|------|------|------|
| 真实姓名 | string | 是 | 最长30字符 |
| 证件类型 | enum | 是 | 1-中国大陆二代居民身份证；2-港澳居民居住证；3-台湾居民居住证 |
| 证件号码 | string | 是 | 最长30字符 |

提交后直接写库，认证状态（`AuthStatus`）置为 1（已认证）。

#### 企业实名认证（两步流程）

**Step 1：填写企业基本信息**

| 字段 | 类型 | 必填 | 说明 |
|------|------|------|------|
| 企业名称 | string | 是 | 营业执照全称 |
| 统一社会信用代码 | string | 是 | 固定18位 |
| 法定代表人 | string | 是 | - |
| 开户银行 | select | 是 | 18家主要银行下拉选择 |
| 银行账号 | string | 是 | 企业对公账号 |

**Step 2：验证金额确认**

平台（原型阶段模拟）向对公账户打入验证金额，用户填入金额（元，精确到分后转存为整数分）完成验证。

#### 认证详情页（`/Doc/AuthDetail`）

- 已认证后展示完整认证信息卡片（关键信息脱敏）。
- 脱敏规则：姓名保留首字，身份证/信用代码/银行账号保留前4后4位，中间替换为 `*`。

---

## 三、数据库设计

数据库：**MongoDB / OpenPlatform 库**（复用现有连接）

### 集合：DocUser（文档平台用户）

| 字段 | 类型 | 说明 |
|------|------|------|
| _id (ID) | long | 自增主键 |
| UserName | string | 用户名（登录名，唯一） |
| Password | string | MD5密码 |
| NickName | string | 昵称（可选） |
| Email | string | 邮箱（可选） |
| State | int | 状态：1正常 0禁用 |
| CreateTime | datetime | 创建时间 |
| CreateName | string | 创建人（管理员） |

### 集合：DocRealName（实名认证）

| 字段 | 类型 | 说明 |
|------|------|------|
| _id (ID) | long | 自增主键 |
| DocUserID | long | 关联 DocUser.ID |
| AuthType | int | 认证类型：1个人 2企业 |
| AuthStatus | int | 认证状态：0未认证 1已认证 |
| RealName | string | 个人：真实姓名 |
| IdCardType | int | 个人：证件类型 1/2/3 |
| IdCardNo | string | 个人：证件号码 |
| CompanyName | string | 企业：企业名称 |
| CreditCode | string | 企业：统一社会信用代码 |
| LegalPerson | string | 企业：法定代表人 |
| BankName | string | 企业：开户银行 |
| BankAccount | string | 企业：银行账号 |
| VerifyAmount | int | 企业：验证金额（分） |
| AuthTime | datetime | 认证时间 |
| CreateTime | datetime | 创建时间 |

---

## 四、页面路由清单

| 路由 | 控制器/Action | 是否需要登录 | 说明 |
|------|--------------|-------------|------|
| `/Doc/Login` | DocController.Login | 否 | 登录页 |
| `/Doc/Index` | DocController.Index | 否 | 文档主页 |
| `/Doc/Logout` | DocController.Logout | 否 | 退出登录 |
| `/Doc/Auth` | DocController.Auth | 需文档平台登录 | 实名认证页 |
| `/Doc/AuthDetail` | DocController.AuthDetail | 需文档平台登录 | 认证详情页 |
| `/Doc/SubmitPersonAuth` | DocController.SubmitPersonAuth | 需文档平台登录 | 提交个人认证（POST） |
| `/Doc/SubmitCompanyAuth` | DocController.SubmitCompanyAuth | 需文档平台登录 | 提交企业认证（POST） |
| `/Doc/GetAuthInfo` | DocController.GetAuthInfo | 需文档平台登录 | 获取认证状态（Ajax） |
| `/DocUserManage/Index` | DocUserManageController.Index | 需MP后台鉴权 | 管理员账号管理页 |
| `/DocUserManage/CreateAccount` | DocUserManageController.CreateAccount | 需MP后台鉴权 | 创建账号（POST） |

---

## 五、技术实现说明

| 项目 | 内容 |
|------|------|
| Session存储 | AddDistributedMemoryCache（内存），Session 有效期 2 小时 |
| 密码存储 | MD5（UTF-8），32位小写十六进制 |
| 前端框架 | 原生 HTML + CSS + Fetch API，无外部依赖，独立 Layout |
| 主色调 | `#1a73e8`（蓝）+ `#fff`（白）|
| 字体 | -apple-system / PingFang SC / Microsoft YaHei |

---

## 六、测试账号（MongoDB 初始化脚本）

数据库：`OpenPlatform`，集合：`DocUser`

```javascript
db.DocUser.insertOne({
  _id: NumberLong(1),
  UserName: "admin",
  Password: "0e7517141fb53f21ee439b355b5a1d0a",
  NickName: "管理员",
  Email: "",
  State: 1,
  CreateTime: new Date(),
  CreateName: "系统初始化"
})
```

| 字段 | 值 |
|------|----|
| 用户名 | admin |
| 密码 | Admin@123 |
| 登录地址 | http://localhost:5235/Doc/Login |

---

## 七、遗留说明

1. 文档内容目前为**静态内容**，后续如需动态维护可扩展文档管理模块。
2. 实名认证未对接第三方验证接口（身份证核验/银行打款），原型阶段直接写库，后续对接时扩展 Service 层即可。
3. `DocUserManageController.CreateAccount` 中 `createName` 使用 `loginUser.ToString()`，后续可替换为 `CMSUserSModel` 的真实用户名字段。