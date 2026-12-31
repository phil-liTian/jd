# Implementation Tasks

## Task Overview
- 总任务数: 3
- 任务类别: 开发

## Development Tasks

- [x] 1. 新增接口定义
  - 在 `custom/荟聚/views/parkingRental/apis/index.js` 添加 `checkMonthCarAuth`
  - 在同文件添加 `saveMonthCarAuth`，配置 `isSavePromise: true, apiName: 'HJCar_SaveMonthCarAuth', cache: 300` 实现防抖
  - 接口地址：`api/customv3/HJCar/CheckMonthCarAuth`、`api/customv3/HJCar/SaveMonthCarAuth`
  - 入参：`{ MallID }` 出参：`{ d: { data: boolean, bizCode: 1 } }`
  - _Requirements: 1.2, 2.4_

- [x] 2. 实现授权查询与竞态防护
  - 在 `index/index.js` 顶部定义 `AUTH_MALL_IDS = [12799, 10232]`
  - 引入两个新接口
  - `onLoad` 中新增 `this.checkAuth()` 调用
  - 实现 `checkAuth` 方法：非目标 mallId 直接返回；检查 `_userInteracted` 标志，已交互则跳过异步回调
  - _Requirements: 1.1, 1.2, 1.3, 1.4_

- [x] 3. 实现授权保存与用户交互标记
  - `changeCheckbox`：置 `_userInteracted = true`，勾选为 true 时调用 `saveMonthCarAuth`
  - `confirmPop`：置 `_userInteracted = true`，调用 `saveMonthCarAuth`
  - `closePop`：置 `_userInteracted = true`（取消勾选，不保存）
  - _Requirements: 2.1, 2.2, 2.3_
