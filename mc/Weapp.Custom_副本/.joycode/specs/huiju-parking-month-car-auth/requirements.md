# Requirements Document

## Introduction

荟聚停车套餐页（parkingRental/index）针对指定商场（mallId 12799、10232）新增月租车授权记录功能。进入页面时自动查询授权状态并默认勾选协议；用户勾选/确认协议时保存授权记录。

## Requirements

### Requirement 1 - 自动回显授权状态

**User Story:** 作为已授权的用户，进入停车套餐页时协议勾选框应自动勾选，无需重复操作。

#### Acceptance Criteria

1. 仅对 mallId 为 12799 或 10232 的商场生效，其他商场保持原逻辑不变。
2. 页面 onLoad 时调用 `CheckMonthCarAuth` 接口查询授权记录。
3. 接口返回 `bizCode === 1 && data === true` 时，自动将 `agreePact` 置为 `true`。
4. 若用户在接口返回前已手动操作过勾选框，异步结果不覆盖用户操作（竞态防护）。

### Requirement 2 - 勾选时保存授权记录

**User Story:** 作为用户，勾选协议时系统应记录授权，后续进入页面无需重复勾选。

#### Acceptance Criteria

1. 用户手动勾选复选框（`changeCheckbox`）且结果为勾选时，调用 `SaveMonthCarAuth` 接口。
2. 用户在协议弹窗内点击"我知道了"确认（`confirmPop`）时，同样调用 `SaveMonthCarAuth` 接口。
3. 取消勾选不触发保存接口。
4. 短时间内多次触发（快速连点）只发出一次请求，借助 `instance` 的 `isSavePromise + cache: 300` 机制合并。
