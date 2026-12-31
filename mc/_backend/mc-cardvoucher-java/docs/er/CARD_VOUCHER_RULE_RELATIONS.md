# 卡券模板相关表关联关系

> 仅记录跨表关联字段，不含各表非关联字段。

## 关联关系总表

| 父表 | 子表 | 外键字段（子表） | 关联目标（父表字段） | 基数 | 说明 |
|---|---|---|---|---|---|
| CardVoucherRuleV2 | CardVoucherRuleOrg | ruleID | id | 1:N | 券模板对应多条组织架构记录 |
| CardVoucherRuleV2 | CardVoucherRuleDraft | ruleID | id | 1:N | 券模板对应多份草稿（含历史） |
| CardVoucherRuleV2 | CardVoucherInfoV2 | cardVoucherRuleID | id | 1:N | 券模板下发多张券明细 |
| CardVoucherRuleV2 | ThirdPartyVCode | cardVoucherRuleID | id | 1:N | 券模板导入多条三方码 |
| VerificationRule | CardVoucherRuleV2 | verifiRuleVersionID | id | 1:N | 一个核销版本可被多个模板引用 |
| VerificationRule | CardVoucherRuleV2 | platformID | id | N:1 | 核销规则反向归属模板（双向关联） |
| VerificationRule | CardVoucherRuleOrg | vrID | id | 1:N | 核销版本关联多条组织架构记录 |
| VerificationRule | CardVoucherInfoV2 | verifiRuleVersionID | id | 1:N | 券明细冗余核销版本 |
| CardVoucherInfoV2 | ThirdPartyVCode | cardVoucherInfoID | id | 1:1 | 一张券对应一条三方码 |
| CardVoucherInfoV2 | CouponAffiliateV2 | couponID | id | 1:1 | 一张券对应一条附属模板 |
| CardVoucherRuleV2 | CouponDonationInfo | CVRID | id | 1:N | 券模板对应多条转赠记录 |
| CardVoucherInfoV2 | CouponDonationInfo | CVIID | id | 1:N | 券明细对应多条转赠记录 |
| PutInCouponManage | CardVoucherInfoV2 | PICMID | ID | 1:N | 一条投放记录发放多张券明细 |
| CardVoucherRuleV2 | PutInCouponManage | CVRID | id | 1:N | 券模板对应多条投放记录 |

## 关联字段明细

### CardVoucherRuleV2（券模板 V2）

| 字段 | 类型 | 关联表 | 关联字段 | 说明 |
|---|---|---|---|---|
| id | long | — | — | 主键，被多表引用 |
| verifiRuleVersionID | long | VerificationRule | id | 当前生效的核销规则版本 |

### CardVoucherRuleOrg（券模板组织架构）

| 字段 | 类型 | 关联表 | 关联字段 | 说明 |
|---|---|---|---|---|
| ruleID | long | CardVoucherRuleV2 | id | 所属券模板 |
| vrID | long | VerificationRule | id | 所属核销版本（仅可核销方有值） |

### CardVoucherRuleDraft（券模板草稿）

| 字段 | 类型 | 关联表 | 关联字段 | 说明 |
|---|---|---|---|---|
| ruleID | long | CardVoucherRuleV2 | id | 所属券模板 |

### VerificationRule（核销规则）

| 字段 | 类型 | 关联表 | 关联字段 | 说明 |
|---|---|---|---|---|
| id | long | — | — | 主键，被多表引用 |
| platformID | long | CardVoucherRuleV2 | id | 归属的券模板 |

> **双向关联说明**：`VerificationRule.platformID` 指向模板，`CardVoucherRuleV2.verifiRuleVersionID` 指向当前核销版本。一个模板可有多个历史核销版本，但同一时刻只有一个生效。

### CardVoucherInfoV2（券明细）

| 字段 | 类型 | 关联表 | 关联字段 | 说明 |
|---|---|---|---|---|
| id | long | — | — | 主键，被多表引用 |
| cardVoucherRuleID | long | CardVoucherRuleV2 | id | 所属券模板 |
| verifiRuleVersionID | long | VerificationRule | id | 核销规则版本（冗余自模板） |

### ThirdPartyVCode（三方券码）

| 字段 | 类型 | 关联表 | 关联字段 | 说明 |
|---|---|---|---|---|
| cardVoucherRuleID | long | CardVoucherRuleV2 | id | 所属券模板 |
| cardVoucherInfoID | long | CardVoucherInfoV2 | id | 所属券明细（1:1） |

### CouponAffiliateV2（券附属模板）

| 字段 | 类型 | 关联表 | 关联字段 | 说明 |
|---|---|---|---|---|
| couponID | long | CardVoucherInfoV2 | id | 所属券明细（1:1） |

### CouponDonationInfo（券转赠记录信息）

| 字段 | 类型 | 关联表 | 关联字段 | 说明 |
|---|---|---|---|---|
| CVRID | long | CardVoucherRuleV2 | id | 所属券模板 |
| CVIID | long | CardVoucherInfoV2 | id | 所属券明细 |

### PutInCouponManage（券投放记录）

| 字段 | 类型 | 关联表 | 关联字段 | 说明 |
|---|---|---|---|---|
| ID | long | CardVoucherInfoV2 | PICMID | 主键（投放ID），被券明细引用 |
| CVRID | long | CardVoucherRuleV2 | id | 所属券模板 |

## 关联关系图（Mermaid）

```mermaid
erDiagram
    CardVoucherRuleV2 ||--o{ CardVoucherRuleOrg : "ruleID"
    CardVoucherRuleV2 ||--o{ CardVoucherRuleDraft : "ruleID"
    CardVoucherRuleV2 ||--o{ CardVoucherInfoV2 : "cardVoucherRuleID"
    CardVoucherRuleV2 ||--o{ ThirdPartyVCode : "cardVoucherRuleID"

    VerificationRule ||--o{ CardVoucherRuleV2 : "verifiRuleVersionID"
    VerificationRule }o--|| CardVoucherRuleV2 : "platformID"
    VerificationRule ||--o{ CardVoucherRuleOrg : "vrID"
    VerificationRule ||--o{ CardVoucherInfoV2 : "verifiRuleVersionID"

    CardVoucherInfoV2 ||--|| ThirdPartyVCode : "cardVoucherInfoID"
    CardVoucherInfoV2 ||--|| CouponAffiliateV2 : "couponID"

    CardVoucherRuleV2 ||--o{ CouponDonationInfo : "CVRID"
    CardVoucherInfoV2 ||--o{ CouponDonationInfo : "CVIID"

    PutInCouponManage ||--o{ CardVoucherInfoV2 : "PICMID"
    CardVoucherRuleV2 ||--o{ PutInCouponManage : "CVRID"
```
