# 券模板列表逻辑

改、评审或排查券模板列表时必读。

## 审批状态枚举

| 值  | 常量                          | 含义       |
| --- | ----------------------------- | ---------- |
| 1   | `AUDIT_STATUS.PENDING_SUBMIT` | 待提交审核 |
| 2   | `AUDIT_STATUS.IN_REVIEW`      | 审核中     |
| 3   | `AUDIT_STATUS.REJECTED`       | 审核驳回   |
| 4   | `AUDIT_STATUS.APPROVED`       | 审核通过   |

## 操作按钮可见性规则

"删除状态"指 `ruleStatus === RULE_STATUS.DELETED`（值 5）。

| 按钮     | 条件                                                                            | 对应接口                      |
| -------- | ------------------------------------------------------------------------------- | ----------------------------- |
| 提交审核 | 非删除状态 **且** 审批状态为「待提交审核」或「审核驳回」                        | `CardVoucher/V2/submitaudit`  |
| 撤销审核 | 非删除状态 **且** 审批状态为「审核中」                                          | `CardVoucher/V2/revokeaudit`  |
| 审核驳回 | 非删除状态 **且** 审批状态为「审核中」                                          | `CardVoucher/V2/rejectaudit`  |
| 审核通过 | 非删除状态 **且** 审批状态为「审核中」                                          | `CardVoucher/V2/approveaudit` |
| 删除草稿 | 非删除状态 **且** 审批状态为「待提交审核」或「审核驳回」 **且** `hasDraft` 为真 | `CardVoucher/V2/delete`       |

所有操作均需二次确认（`ElMessageBox.confirm`），成功后刷新列表。

「券码导出」按钮由列表接口返回的 `showCouponCodeExportButton` 直接控制是否展示，不再由前端按状态推导。

## 可用库存调整

| 券类型   | 可点击条件               | 弹窗               | 接口                                                                 |
| -------- | ------------------------ | ------------------ | -------------------------------------------------------------------- |
| 非三方券 | `ruleStatus !== DELETED` | 新增 / 减少        | `CardVoucher/V2/adjuststock`（`ruleNo` / `quantity` / `adjustType`） |
| 三方券   | `ruleStatus !== DELETED` | 仅减少（隐藏新增） | `CardVoucher/V2/lessenstorecount`（`ruleNo` / `count`）              |

- 删除状态：可用库存为纯文本，不可点击。
- 减少数量：`min=1`；有可用库存时不得超过 `storeOverCount`。
- 代码：`List.vue` → `handleStockDetail` / `handleAdjustStock`；API：`adjustStock` / `lessenThirdVCodeStoreCount`。

## 优惠内容展示逻辑

根据券类型（`type`）从不同字段取值展示：

| 券类型 | type 值 | 展示逻辑                                                  | 取值字段                       |
| ------ | ------- | --------------------------------------------------------- | ------------------------------ |
| 代金券 | 1       | 减xx元                                                    | `reduceMoney`                  |
| 折扣券 | 2       | xx折                                                      | `discountAmount`               |
| 兑换券 | 3       | 兑换说明                                                  | `exchangeInfo`                 |
| 优惠券 | 4       | 优惠说明                                                  | `youHuiInfo`                   |
| 停车券 | 5       | `insteadMoney > 0` 时抵xx元；`insteadTime > 0` 时抵xx分钟 | `insteadMoney` / `insteadTime` |
| 入场券 | 7       | 入场说明                                                  | `exchangeInfo`                 |

字段均为列表接口 `CardVoucher/V2/list` 直接返回，无需二次请求。

## 代码位置

- 按钮可见性逻辑：`src/views/couponTemplate/List.vue` → `getActions()`
- 优惠内容展示逻辑：`src/views/couponTemplate/List.vue` → `getBenefitText()`
- 接口封装：`src/apis/couponTemplate/index.ts`
- 状态常量：`src/views/couponTemplate/constants.ts` → `AUDIT_STATUS`
- 列表项类型：`src/types/couponTemplate.ts` → `VoucherListItem`
