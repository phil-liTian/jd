using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.TaskLib
{
    public static class TaskConstant
    {
        /// <summary>
        /// 发券任务
        /// </summary>
        public const string DeliveryCouponTaskKey = "tuan_deliverycoupon";

        /// <summary>
        /// 批次发券任务
        /// </summary>
        public const string BatchDeliveryCouponTaskKey = "tuan_batchdeliverycoupon";
        /// <summary>
        /// 支付任务
        /// </summary>
        public const string PayCallbackTaskKey = "tuan_paycallback";
        /// <summary>
        /// 解冻卡券任务
        /// </summary>
        public const string UnFreezeCouponTaskKey = "tuan_unfreezecoupon";
        /// <summary>
        /// 冻结卡券任务
        /// </summary>
        public const string FreezeCouponTaskKey = "tuan_freezecoupon";
        /// <summary>
        /// 系统退款任务
        /// </summary>
        public const string SystemRefundTaskKey = "tuan_systemrefund";
        /// <summary>
        /// 删除卡券任务
        /// </summary>
        public const string DeleteCouponTaskKey = "tuan_deletecoupon";
        /// <summary>
        /// 回滚库存任务
        /// </summary>
        public const string RollbackStockTaskKey = "tuan_rollbackstock";
        /// <summary>
        /// 回滚用户购买数任务
        /// </summary>
        public const string RollbackUserBuyCountTaskKey = "tuan_rollbackuserbuycount";
        /// <summary>
        /// 订单过期任务
        /// </summary>
        public const string ExpireOrderTaskKey = "tuan_expireorder";
        /// <summary>
        /// 秒杀订单过期任务
        /// </summary>
        public const string ExpireFlushOrderTaskKey = "tuan_expireflushorder";
        /// <summary>
        /// 发送团购开始提醒消息任务
        /// </summary>
        public const string SendGroupStartMsgTaskKey = "tuan_groupstartmsg";
        /// <summary>
        /// 团购券过期自动退款任务
        /// </summary>
        public const string CouponExpiredRefundTaskKey = "tuan_coupon_expired";

        /// <summary>
        /// 新天地自动化营销
        /// </summary>
        public const string AutomatemarketTaskKey = "tuan_taskexchange";

        /// <summary>
        /// 退款冻结卡券任务
        /// </summary>
        public const string RefundFreezeCouponTaskKey = "tuan_refundfreezecoupon";


        /// <summary>
        /// 拼团成功参团逻辑处理任务
        /// </summary>
        public const string OfferedGroupSucceedTaskKey = "tuan_offeredgroupsucceed";

        /// <summary>
        /// 到期自动成团任务
        /// </summary>
        public const string ExpireFoundGroupTaskKey = "tuan_expirefoundgroup";

        /// <summary>
        /// 回滚参团人数任务
        /// </summary>
        public const string RollbackOfferedNumberTaskKey = "tuan_rollbackOfferedNumber";

        /// <summary>
        /// 人数足够自动成团任务
        /// </summary>
        public const string EnoughPeopleToFoundGroupTaskKey = "tuan_enoughpeoplegroup";

        /// <summary>
        /// 订单关闭任务
        /// </summary> 
        public const string ClosedOrderAtOnceTaskKey = "tuan_closedorder";

        /// <summary>
        /// 退还积分任务
        /// </summary>
        public const string ReturnScoreTaskKey = "tuan_returnScore";
        /// <summary>
        /// 扣除积分任务
        /// </summary>
        public const string DeductScoreTaskKey = "tuan_deductScore";
        /// <summary>
        /// 参团失败处理任务
        /// </summary>
        public const string OfferedGroupFailTaskKey = "tuan_offeredgroupfail";
        /// <summary>
        /// 拼团结果通知任务
        /// </summary>
        public const string GroupResultMessageTaskKey = "tuan_groupresultmessage";
        /// <summary>
        /// 返还券库存任务
        /// </summary>
        public const string ReturnCouponStockTaskKey = "tuan_returncouponstock";


        /// <summary>
        /// 回滚营销活动购买数任务
        /// </summary>
        public const string RollbackActivityBuyCountTaskKey = "tuan_rollbackactivitybuycount";


        /// <summary>
        /// 新增用户额外购买机会任务
        /// </summary>
        public const string AddUserExtraBuyChanceTaskKey = "tuan_userextrabuychance";

        /// <summary>
        /// 回滚营销活动订单任务
        /// </summary>
        public const string RollbackActivityOrderTaskKey = "tuan_rollbackactivityorder";
        /// <summary>
        /// 订单项卡券发放状态查询任务
        /// </summary>
        public const string CouponDeliveryStatusTaskKey = "tuan_coupondeliverystatus";

        /// <summary>
        /// 回滚周期性购买数任务
        /// </summary>
        public const string RollbackCyclicBuyCountTaskKey = "tuan_rollbackcyclicbuycount";

        /// <summary>
        /// 订单发券状态查询任务
        /// </summary>
        public const string  OrderSendCouponStatusTaskKey = "tuan_ordersendcoupondstatus";


        /// <summary>
        /// 订单分账任务
        /// </summary>
        public const string OrderShareProfitTaskKey = "tuan_shareprofit";


        /// <summary>
        /// 券全部核销分账任务
        /// </summary>
        public const string CouponAllUseddOrderShareTaskKey = "tuan_sharecouponallusedd";

        /// <summary>
        /// 分账明细券状态查询任务
        /// </summary>
        public const string  OrderShareDetailCouponStatusTaskKey = "tuan_sharedetailcouponstatus";
        /// <summary>
        /// 分账退款处理任务
        /// </summary>
        public const string OrderShareRefundHandleTaskKey = "tuan_sharerefundhandle";
    }
}
