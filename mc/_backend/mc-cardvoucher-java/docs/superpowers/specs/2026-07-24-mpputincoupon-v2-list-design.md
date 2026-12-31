# 后台发券 V2 分页列表

## 接口
`POST /mpputincoupon/v2/list`

## 入参
id / title / remark / putInState / sendNodeType / sendNodeId / putInTimeBegin / putInTimeEnd + 分页

## 规则
- 无 mallID
- orgIdList 非空时 `SendNodeID IN orgIdList`，空则不筛
- 投放时间按 `PutInTimeBegin` 区间
- targetCount = `PutInObject` 字段
- couponCount = picmList.size()
- 返回 BizResult
