# Implementation Summary

## 变更文件

| 文件 | 变更类型 | 说明 |
|------|---------|------|
| `custom/荟聚/views/parkingRental/apis/index.js` | 新增 | `checkMonthCarAuth`、`saveMonthCarAuth` 两个接口 |
| `custom/荟聚/views/parkingRental/index/index.js` | 修改 | 授权查询、竞态防护、保存授权逻辑 |

## 关键设计决策

### 竞态防护
`checkAuth` 是异步调用，用实例变量 `_userInteracted` 标记用户是否已手动操作。任意交互方法（`changeCheckbox` / `confirmPop` / `closePop`）执行时置为 `true`，`checkAuth` 回调中检查该标志，已交互则跳过 `setData`，避免覆盖用户意图。

### 防抖方案
`saveMonthCarAuth` 配置 `isSavePromise: true` + `cache: 300`，复用 `instance.js` 已有的 Promise 缓存机制。300ms 窗口内重复调用返回同一 Promise，不重新发起请求，无需在页面层额外维护 timer。

### 作用范围限制
通过顶层常量 `AUTH_MALL_IDS = [12799, 10232]` 收口判断，所有相关分支都引用该常量，后续扩展 mallId 只需修改一处。
