# 营销模块对比：老项目领先 / 新项目缺失 总索引

对比对象：老项目（微信原生）`Mallcoo.Weapp.Mall/views/*` vs 新项目（uni-app 重构版）`uni-mall-cli/src/v/marketing/*`。
方向：**仅统计老项目有、新项目缺失或实现不完整的地方**（迁移遗漏），新项目额外新增/优化的点已忽略。

## 模块文档

| 模块 | 文档 | 领先条目 | 最需优先补齐 |
|------|------|---------|-------------|
| activity 活动 | [diff-activity.md](./diff-activity.md) | 15+ 大项 | polymerize 整页缺失、detail 会员价/验证码/订阅消息/视频/提醒、join 报名限制与优惠券 |
| gift 礼品 | [diff-gift.md](./diff-gift.md) | 14 大项 | index/detail 倒计时整套、confirm 验证码/优惠券、物流默认地址、address 删除错删第一项 bug |
| giftbag 礼包 | [diff-giftbag.md](./diff-giftbag.md) | 9 条 | 新人专享整套缺失、购后订阅消息(1500)、自定义计价积分少乘张数 bug |
| promotion 优惠券 | [diff-promotion.md](./diff-promotion.md) | 16 条 | detail 领取结果异步轮询、couponRecords 领取状态筛选 Tab、ActLabels+埋点 |
| tuan 拼团 | [diff-tuan.md](./diff-tuan.md) | 12 大项 | create/detail 会员卡折扣、payresult 凑团二维码、券码核销弹窗、order 上拉分页失效 |

## 跨模块共性问题（普遍回归）

这些问题在多个模块反复出现，建议统一排查修复：

1. **会员卡等级优惠价 / VIP 折扣整套缺失**：activity detail、tuan create/detail/refund、giftbag 等多处，会员价既不展示也不参与金额计算、下单不传会员卡等级参数 → 按原价计费。
2. **微信订阅消息授权全链路缺失**：activity(1000/1001/1002)、gift(800/801)、giftbag(1500)、tuan(102) 各 msgkey 均未拉起订阅、不传 `authApplyId` → 用户收不到推送。
3. **图形验证码 / 防刷(AntiBrushing / Captcha)缺失**：activity detail、activity signup、gift confirm 等，开启风控的活动无法通过校验、332 错误码不处理。
4. **金额明细缺失/口径改错**：activity record detail、gift order detail、tuan 各页普遍缺「小计 / 优惠券优惠 / 抵扣 / 合计」，用券订单金额展示错误或不透明。
5. **列表倒计时整套缺失**：gift index/detail 的限时兑换倒计时（含定时器/onShow 校准/onHide 清理）完全丢失。
6. **`navigationBarHeight` / `windowHeight` 未定义**：activity list、gift index/list/order、tuan index/order 多处，模板引用但 data 未定义 → `undefinedpx`、`calc()` 失效、吸顶/滚动区高度错乱。
7. **滚动容器 `scroll-view`→普通 `view`、`bindscrolltolower`/`loadMore` 失效**：activity list、tuan index/order，上拉分页加载失效或改为整页滚动，交互不一致。
8. **`throttle` 防连点失效**：mc-count 组件、tuan refund、gift manage 等把节流函数从「定义时创建一次」改为「每次点击现建现调」→ 节流形同虚设，可能重复提交。
9. **埋点/全局组件普遍移除**：`mc-statistics`、`tapProxy + data-eventarg`、`mc-floatnavi-global`、`mc-popad`、`mc-floatad` 在多个页面被删 → 页面/点击统计与运营位失效。
10. **分享回流退化**：`onShareTimeline` 缺 query(id/mid/pageUrl)、`onShareAppMessage` 返回未定义 shareData 或缺 path/cid、`AllowShare` 开关失效、海报由本地 canvas 改组件需验证对等 —— activity/gift/tuan 各页普遍存在。
11. **接口错误处理弱化**：多处 `errorCallback`/toast 被注释或缺 try/catch，网络异常时静默失败、loading 不复位。

## 确定性 Bug（非「缺失」，是改出来的错）

- **gift address/manageindex**：删除后本地列表 `splice` 错删第一项（`find` 当下标 + throttle 无参调用），界面错乱。
- **gift order/list**：`<template wx:else>` 未改 `v-else`，退款状态分支可能重复渲染。
- **giftbag index**：自定义计价积分漏乘张数 `*CountPerTimes`；order 订单状态颜色 `statusClass` 未赋值高亮失效。
- **tuan refund/detail**：无退款单时跳转申请页分支被外层 `if` 吞掉，用户停在空白页。
- **gift refund/detail**：退款进度条第一段连接线高亮逻辑反转。
- **activity list**：下拉刷新清空列表写两遍、漏清主列表 → 数据叠加重复。

## 整页/整块功能缺失（新项目无对应实现）

- **activity/polymerize**：团购+活动+优惠三合一聚合落地页，整页缺失。
- **activity/joininfor/infoconfirm**：单场次确认页，无对应文件。
- **activity/joininfor/infoend**：独立报名结果页（含积分不足失败态），失败分支未承接。
- **tuan 拼团单「查看券码/核销」弹窗**：整体移除，核销入口丢失。
- **giftbag 新人专享**：登录态判断/专享提示/`IsUserCanBuy` 按钮态整套缺失。

> 注：activity/calendar 是开源日历控件 wx_calendar（非页面），新项目已移植为 calendar.js，**不构成缺失**。
