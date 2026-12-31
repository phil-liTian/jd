using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace Mc.Mall.Enum
{
    public enum ExportExcelType
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("无意义的，防止某些序列化工具在序列化时报错")]
        None = 0,
        /// <summary>
        /// 用户列表
        /// </summary>
        [Description("用户列表")]
        UserList = 100,
        /// <summary>
        /// 会员列表
        /// </summary>
        [Description("会员列表")]
        MallCardList = 101,
        /// <summary>
        /// 
        /// </summary>
        [Description("意见反馈列表")]
        MallQAList = 102,
        /// <summary>
        /// 退积分历史列表
        /// </summary>
        [Description("退积分历史列表")]
        ReturnBonusHistoryList = 103,

        /// <summary>
        /// 签到记录列表
        /// </summary>
        [Description("签到记录列表")]
        CheckInRecordList = 104,

        /// <summary>
        /// 消费记录
        /// </summary>
        [Description("消费记录")]
        SpendRecor = 107,


        /// <summary>
        /// 销售数据列表
        /// </summary>
        [Description("销售数据列表")]

        SalesDataList = 300,
        /// <summary>
        /// 商户外部ID关联列表
        /// </summary>
        [Description("商户外部ID关联列表")]
        ThirdPartyShopCodeList = 105,

        /// <summary>
        /// 扫码记录
        /// </summary>
        [Description("扫码记录")]
        PQRScanRecord = 106,


        /// <summary>
        /// 排号订单列表
        /// </summary>
        [Description("排号订单列表")]
        QueueList = 109,

        /// <summary>
        /// 订座列表
        /// </summary>
        [Description("订座列表")]
        BookList = 108,

        /// <summary>
        /// 满赠列表
        /// </summary>
        [Description("满赠参与记录")]
        IncentiveList = 118,

        /// <summary>
        /// 拍照积分列表
        /// </summary>
        [Description("拍照积分列表")]
        PosTicketBonusList = 119,

        /// <summary>
        /// 猫酷众包-拍照积分列表
        /// </summary>
        [Description("猫酷众包拍照积分列表")]
        McPosTicketBonusList = 120,

        /// <summary>
        ///猫酷众包-小票审核记录列表 
        /// </summary>
        [Description("猫酷小票审核记录列表")]
        McReceiptVerifyRecordList = 121,

        /// <summary>
        /// 等级变更记录列表
        /// </summary>
        [Description("等级变更记录列表")]
        GradeRecordList = 122,
        /// <summary>
        /// 客服台积分列表
        /// </summary>
        [Description("客服台积分列表")]
        CsTicketBonusList = 123,
        /// <summary>
        /// 商户规则列表
        /// </summary>
        [Description("商户规则列表")]
        RVShopRuleList = 124,
        /// <summary>
        /// 消费积分审计记录列表
        /// </summary>
        [Description("消费积分审计记录列表")]
        ConsBonusAuditRecordList=125,
        /// <summary>
        /// 消费积分审计记录列表
        /// </summary>
        [Description("自研AI识别详细信息列表")]
        McPosTicketSelfDevAI = 126,
        /// <summary>
        /// 商户识别模版列表
        /// </summary>
        [Description("商户识别模版列表")]
        OCRTemplate = 127,
        /// <summary>
        /// 自研AI识别结果列表
        /// </summary>
        [Description("自研AI识别结果列表")]
        OCRDiscernResult = 128,
        /// <summary>
        /// 拍照积分抽样复审列表
        /// </summary>
        [Description("拍照积分抽样复审列表")]
        McPosTicketReVerify = 129,
        ///// <summary>
        ///// 支付单导出
        ///// </summary>
        //[Description("支付单列表")]
        //PaymentOrdersList = 200,

        ///// <summary>
        ///// 支付成功的交易流水
        ///// </summary>
        //[Description("支付成功交易列表")]
        //TradeFlowList = 201,

        ///// <summary>
        ///// 退款单列表
        ///// </summary>
        //[Description("退款单列表")]
        //RefundOrderList = 202,

        ///// <summary>
        ///// 退款交易流水
        ///// </summary>
        //[Description("退款交易流水列表")]
        //RefundFlowList = 203,

        ///// <summary>
        ///// 手动退款交易流水列表
        ///// </summary>
        //[Description("手动退款交易流水列表")]
        //ManualRefundFlowList = 204,
        //401 - 500：口碑券
        /// <summary>
        /// 凭证核销列表
        /// </summary>
        [Description("凭证核销列表")]
        VoucherRecord = 401,

        /// <summary>
        /// 抽奖记录列表
        /// </summary>
        [Description("抽奖记录列表")]
        LotteryRecordList = 402,

        /// <summary>
        /// 报名记录列表
        /// </summary>
        [Description("报名记录列表")]
        SignRecordList = 403,

        /// <summary>
        /// 付费会员 - 付费订单列表
        /// </summary>
        [Description("付费会员购买记录")]
        VIP_OrderList = 404,

        /// <summary>
        /// 积分变更记录列表
        /// </summary>
        [Description("积分变更记录列表")]
        BonusHistoryUserList = 405,

        /// <summary>
        /// 付费会员 - 兑换码明细
        /// </summary>
        [Description("付费会员兑换码明细")]
        VIP_RedeemCodeDetail = 406,

        /// <summary>
        /// 开户二维码列表
        /// </summary>
        [Description("开户二维码")]
        UserQrCode = 407,

        /// <summary>
        /// 付费会员列表
        /// </summary>
        [Description("付费会员列表")]
        VIP_MemberPlus = 408,

        /// <summary>
        /// 付费会员退单列表 | 409
        /// </summary>
        [Description("付费会员退单列表")]
        VIP_RefundList = 409,

        /// <summary>
        /// 付费会员 - 兑换码明细列表
        /// </summary>
        [Description("兑换码明细列表")]
        VIP_RedeemCodeDetailList = 410,

        /// <summary>
        /// 积分商城订单 | 501
        /// </summary>
        [Description("积分商城订单")]
        ShoppingMall_Order = 501,

        /// <summary>
        /// 积分商城退单 | 502
        /// </summary>
        [Description("积分商城退单")]
        ShoppingMall_ReturnOrder = 502,

        /// <summary>
        /// 积分商城集团订单 | 503
        /// </summary>
        [Description("积分商城集团订单")]
        ShoppingMall_Group_Order = 503,

        /// <summary>
        /// 积分商城对账单 | 504
        /// </summary>
        [Description("积分商城对账单")]
        ShoppingMall_AccountStatement = 504,

        /// <summary>
        /// 积分商城集团对账单 | 505
        /// </summary>
        [Description("积分商城集团对账单")]
        ShoppingMall_Group_AccountStatement = 505,

        /// <summary>
        /// 猫管家发券列表
        /// </summary>
        [Description("猫管家发券列表")]
        CatSendVoucherList = 601,

        /// <summary>
        /// 猫管家券操作记录列表
        /// </summary>
        [Description("猫管家券操作记录列表")]
        OpRecordList = 602,

        /// <summary>
        /// 猫管家发券记录
        /// </summary>
        [Description("猫管家发券记录")]
        RecordList = 603,

        /// <summary>
        /// 客户经理客户列表
        /// </summary>
        [Description("客户经理客户列表")]
        CMCustomerList = 604,

        /// <summary>
        /// 客户服务记录列表
        /// </summary>
        [Description("客户服务记录列表")]
        CMServiceList = 605,

        /// <summary>
        /// 小票二维码投放点
        /// </summary>
        [Description("小票二维码投放点")]
        DeliveryPointList =700,
        /// <summary>
        /// 营销插件抽奖记录
        /// </summary>
        [Description("营销插件抽奖记录")]
        FunDrawList = 801,
        /// <summary>
        /// 营销插件中奖记录
        /// </summary>
        [Description("营销插件中奖记录")]
        FunWinList = 802,
        /// <summary>
        /// 营销插件机会操作记录
        /// </summary>
        [Description("营销插件机会操作记录")]
        ChanceOperateList = 803,
        /// <summary>
        /// 优惠领取记录
        /// </summary>
        [Description("优惠领取记录")]
        PromotionReceiveList = 860,
        /// <summary>
        /// 活动订单记录
        /// </summary>
        [Description("活动订单记录")]
        ActivityOrderList = 862,
        /// <summary>
        /// 开票单记录列表
        /// </summary>
        [Description("开票单记录列表")]
        InvoiceOrderList = 903,
        /// <summary>
        /// 积分换礼订单
        /// </summary>
        [Description("积分换礼订单")]
        GiftOrder = 904,
        /// <summary>
        /// 商户图片
        /// </summary>
        [Description("商户图片")]
        ShopLogo = 905,
        /// <summary>
        /// 运营管理列表
        /// </summary>
        [Description("运营管理列表")]
        OperationList = 906,
        /// <summary>
        /// 积分明细总表
        /// </summary>
        [Description("积分结算单-积分明细总表")]
        BS_STATEMENT_TOTAL =920,
        /// <summary>
        /// 积分结算单明细表
        /// </summary>
        [Description("积分结算单-积分结算单明细表")]
        BS_STATEMENT_DETAIL = 921,
        /// <summary>
        /// 活动生产积分汇总表
        /// </summary>
        [Description("积分结算单-活动生产积分汇总表")]
        BS_ACTIVITY_BONUS_SUM = 922,
        /// <summary>
        /// 消费生产积分汇总表
        /// </summary>
        [Description("积分结算单-消费生产积分汇总表")]
        BS_CONSUME_BONUS_SUM = 923,
        /// <summary>
        /// 积分结算表
        /// </summary>
        [Description("积分结算单-积分结算表")]
        BS_BONUS_STATEMENT = 924,
        /// <summary>
        /// 历史出账表
        /// </summary>
        [Description("积分结算单-历史出账表")]
        BS_STATEMENT_HISTORY = 925,
        /// <summary>
        /// 结算单元表
        /// </summary>
        [Description("积分结算单-结算单元表")]
        BS_STATEMENT_UNIT = 926,

        /// <summary>
        /// 电影运营平台订单
        /// </summary>
        [Description("电影运营平台-订单列表")]
        Cinema_Operate_List = 930,
    }

    public enum ExportExcelStatus
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("无意义的，防止某些序列化工具在序列化时报错")]
        None = 0,

        /// <summary>
        /// 排队中
        /// </summary>
        [Description("排队中")]
        Queue = 1,

        /// <summary>
        /// 导出中
        /// </summary>
        [Description("导出中")]
        ExportIn = 2,

        /// <summary>
        /// 导出成功
        /// </summary>
        [Description("导出成功")]
        ExportSuccess = 3,

        /// <summary>
        /// 失败
        /// </summary>
        [Description("导出失败")]
        Failure = 4,

        /// <summary>
        /// 已失效
        /// </summary>
        [Description("已失效")]
        Expired = 5,
    }
}
