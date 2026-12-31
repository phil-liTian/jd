# 选券组件分页接口（CardVoucher/V2/selectlist）

## 决策

- 强制 `ruleStatus = RuleStatus.Active`
- 券码有效期返回 `indateDesc`
- 精简 Request/Response DTO，复用现有 `getPageListWithJoin`
- 不加 `@CheckPermission`

## 接口

`POST CardVoucher/V2/selectlist`
