package com.jd.mallcoo.tuan.common.task;

public class TaskConstant {
    /**
     * 发券任务
     */
    public static final String DeliveryCouponTaskKey = "tuan_deliverycoupon";

    /**
     * 批次发券任务
     */
    public static final String BatchDeliveryCouponTaskKey = "tuan_batchdeliverycoupon";

    /**
     * 支付任务
     */
    public static final String PayCallbackTaskKey = "tuan_paycallback";

    /**
     * 解冻卡券任务
     */
    public static final String UnFreezeCouponTaskKey = "tuan_unfreezecoupon";

    /**
     * 冻结卡券任务
     */
    public static final String FreezeCouponTaskKey = "tuan_freezecoupon";

    /**
     * 系统退款任务
     */
    public static final String SystemRefundTaskKey = "tuan_systemrefund";

    /**
     * 删除卡券任务
     */
    public static final String DeleteCouponTaskKey = "tuan_deletecoupon";

    /**
     * 回滚库存任务
     */
    public static final String RollbackStockTaskKey = "tuan_rollbackstock";

    /**
     * 回滚用户购买数任务
     */
    public static final String RollbackUserBuyCountTaskKey = "tuan_rollbackuserbuycount";

    /**
     * 订单过期任务
     */
    public static final String ExpireOrderTaskKey = "tuan_expireorder";

    /**
     * 秒杀订单过期任务
     */
    public static final String ExpireFlushOrderTaskKey = "tuan_expireflushorder";

    /**
     * 发送团购开始提醒消息任务
     */
    public static final String SendGroupStartMsgTaskKey = "tuan_groupstartmsg";

    /**
     * 团购券过期自动退款任务
     */
    public static final String CouponExpiredRefundTaskKey = "tuan_coupon_expired";

    /**
     * 新天地自动化营销
     */
    public static final String AutomatemarketTaskKey = "tuan_taskexchange";

    /**
     * 退款冻结卡券任务
     */
    public static final String RefundFreezeCouponTaskKey = "tuan_refundfreezecoupon";

    /**
     * 拼团成功参团逻辑处理任务
     */
    public static final String OfferedGroupSucceedTaskKey = "tuan_offeredgroupsucceed";

    /**
     * 到期自动成团任务
     */
    public static final String ExpireFoundGroupTaskKey = "tuan_expirefoundgroup";

    /**
     * 回滚参团人数任务
     */
    public static final String RollbackOfferedNumberTaskKey = "tuan_rollbackOfferedNumber";

    /**
     * 人数足够自动成团任务
     */
    public static final String EnoughPeopleToFoundGroupTaskKey = "tuan_enoughpeoplegroup";

    /**
     * 订单关闭任务
     */
    public static final String ClosedOrderAtOnceTaskKey = "tuan_closedorder";

    /**
     * 退还积分任务
     */
    public static final String ReturnScoreTaskKey = "tuan_returnScore";

    /**
     * 扣除积分任务
     */
    public static final String DeductScoreTaskKey = "tuan_deductScore";

    /**
     * 参团失败处理任务
     */
    public static final String OfferedGroupFailTaskKey = "tuan_offeredgroupfail";

    /**
     * 拼团结果通知任务
     */
    public static final String GroupResultMessageTaskKey = "tuan_groupresultmessage";

    /**
     * 返还券库存任务
     */
    public static final String ReturnCouponStockTaskKey = "tuan_returncouponstock";

    /**
     * 回滚营销活动购买数任务
     */
    public static final String RollbackActivityBuyCountTaskKey = "tuan_rollbackactivitybuycount";

    /**
     * 新增用户额外购买机会任务
     */
    public static final String AddUserExtraBuyChanceTaskKey = "tuan_userextrabuychance";

    /**
     * 回滚营销活动订单任务
     */
    public static final String RollbackActivityOrderTaskKey = "tuan_rollbackactivityorder";

    /**
     * 订单项卡券发放状态查询任务
     */
    public static final String CouponDeliveryStatusTaskKey = "tuan_coupondeliverystatus";

    /**
     * 回滚周期性购买数任务
     */
    public static final String RollbackCyclicBuyCountTaskKey = "tuan_rollbackcyclicbuycount";

    /**
     * 订单发券状态查询任务
     */
    public static final String OrderSendCouponStatusTaskKey = "tuan_ordersendcoupondstatus";

    /**
     * 订单分账任务
     */
    public static final String OrderShareProfitTaskKey = "tuan_shareprofit";

    /**
     * 券全部核销分账任务
     */
    public static final String CouponAllUseddOrderShareTaskKey = "tuan_sharecouponallusedd";

    /**
     * 分账明细券状态查询任务
     */
    public static final String OrderShareDetailCouponStatusTaskKey = "tuan_sharedetailcouponstatus";

    /**
     * 分账退款处理任务
     */
    public static final String OrderShareRefundHandleTaskKey = "tuan_sharerefundhandle";
}