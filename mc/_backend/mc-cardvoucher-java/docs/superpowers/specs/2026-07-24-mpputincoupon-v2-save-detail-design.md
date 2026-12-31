# 后台发券 V2 保存 / 详情

## 接口

| 方法 | 路径 | 说明 |
|------|------|------|
| POST | `/mpputincoupon/v2/save` | id≤0 新增；id>0 更新（整表替换券列表 + 投放对象） |
| POST | `/mpputincoupon/v2/getdetail` | 任务详情（含券与投放对象） |

## 规则（方案 B，无 mallID）

- 对齐 V1 `SaveMPPutInCoupon` / `GetMPPutInCouponRule` 主流程
- **无 MallID 查询/过滤**；权限用 `orgIdList` → `SendNodeID`（空则不筛）
- 库存：预占 / 归还 `CardVoucherRuleV2.StoreOverCount`（不写 PutInCouponManage）
- PICMID 语义改为 **CVRID**
- 仅 Ready / Lock 可改；更新时先归还旧预占再按新列表预占
- 返回 `BizResult`

## 入参（save）

title / remark / sendNodeType / sendNodeId / sendNodeName  
coupons: ruleId | ruleNo, issueCount, perUserLimit  
recipients: userId / mobile / memberNo（至少一项）

## 出参（getdetail）

基础字段 + coupons（含可用库存、可核销方）+ recipients + isUpdate
