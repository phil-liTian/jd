# 金币乐园过渡页 (views/goldtransition) 接口调用清单

> 文档说明：本清单覆盖小程序 `views/goldtransition` 目录下所有业务页面的后端接口调用情况。该模块仅 1 个页面，用于判断用户会员卡同步状态并跳转金币乐园小程序。每条接口信息自包含完整，便于 Dify 切片检索。
> 数据来源：扫描 `views/goldtransition/**/*.js`，依据 `common.invokeAPI` 调用模式提取。

## 模块概览
- `goldtransition`（金币乐园过渡页）：1 个接口

## API 根路径约定
- 内联拼接：`${getApp().globalData.domain}api/user/user/GetUserAndMallCard`，直接使用 `globalData.domain` 拼接路径，未走 `utils/config/api.js` 常量。

---

## api/user/user/GetUserAndMallCard
- **调用文件**：`views/goldtransition/index.js`
- **调用方法**：`getUserAndMallCard()`
- **所属模块**：金币乐园过渡页
- **触发时机**：`onLoad` 生命周期内调用；进入页面后立即拉取用户与会员卡信息，根据同步状态决定跳转目标
- **请求参数**：
  - `MallId`(String, 商场 ID，`globalData.mallId`)
- **关键字段**：`d`、`d.SyncState`
- **业务用途**：判断当前用户会员卡的同步状态 `SyncState`。当 `SyncState != 2` 时，说明会员卡未完成同步，跳转 `obc`（开卡/补全资料）流程并携带 `redirectUrl` 回跳当前页；当 `SyncState == 2` 时设置 `showBt = true` 显示「进入金币乐园」按钮，等待用户点击后通过 `gotoGold` 跳转金币乐园小程序（appid 根据域名是否包含 `m-t.` 切换为正式/测试小程序）。
- **跳转目标**：金币乐园小程序 appId `wx665a3c2f392569f0`（正式）或 `wxc228ff8641d0b392`（测试环境，`globalData.domain` 含 `m-t.`），跳转路径 `/views/home/index/index?_needLogin=1`。

---

## 接口汇总表
| 序号 | 接口路径 | 模块 | 调用文件 |
| --- | --- | --- | --- |
| 1 | `api/user/user/GetUserAndMallCard` | 金币乐园过渡页 | `goldtransition/index.js` |

---

## 关键业务流程串联

### 流程1：金币乐园过渡页判断与跳转
1. 用户进入 `goldtransition` 页面，`onLoad` 根据 `globalData.domain` 是否包含 `m-t.` 设置目标小程序 appId
2. 调用 `getUserAndMallCard` → `api/user/user/GetUserAndMallCard`
3. 若 `SyncState != 2` 跳转 `obc` 开卡流程并携带 `redirectUrl` 回跳当前页
4. 若 `SyncState == 2` 设置 `showBt = true` 显示「进入金币乐园」按钮
5. 用户点击按钮触发 `gotoGold`，跳转 `a/liteapp/{mallId}/navigateToMiniProgram?appId={appid}&path=/views/home/index/index?_needLogin=1` 进入金币乐园小程序
