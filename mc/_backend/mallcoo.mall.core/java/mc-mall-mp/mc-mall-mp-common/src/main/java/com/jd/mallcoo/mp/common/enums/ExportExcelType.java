package com.jd.mallcoo.mp.common.enums;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * Excel导出类型
 *
 * @author mallcoo
 */
public enum ExportExcelType implements CommonEnum {
    /**
     * 无
     */
    NONE(0, "无"),
    /**
     * 用户列表
     */
    USER_LIST(100, "用户列表"),
    /**
     * 会员列表
     */
    MALL_CARD_LIST(101, "会员列表"),
    /**
     * 意见反馈列表
     */
    MALL_QA_LIST(102, "意见反馈列表"),
    /**
     * 退积分历史列表
     */
    RETURN_BONUS_HISTORY_LIST(103, "退积分历史列表"),
    /**
     * 签到记录列表
     */
    CHECK_IN_RECORD_LIST(104, "签到记录列表"),
    /**
     * 商户外部ID关联列表
     */
    THIRD_PARTY_SHOP_CODE_LIST(105, "商户外部ID关联列表"),
    /**
     * 扫码记录
     */
    PQR_SCAN_RECORD(106, "扫码记录"),
    /**
     * 消费记录
     */
    SPEND_RECOR(107, "消费记录"),
    /**
     * 订座列表
     */
    BOOK_LIST(108, "订座列表"),
    /**
     * 排号订单列表
     */
    QUEUE_LIST(109, "排号订单列表"),
    /**
     * 销售数据列表
     */
    SALES_DATA_LIST(300, "销售数据列表"),
    /**
     * 满赠参与记录
     */
    INCENTIVE_LIST(118, "满赠参与记录"),
    /**
     * 拍照积分列表
     */
    POS_TICKET_BONUS_LIST(119, "拍照积分列表"),
    /**
     * 猫酷众包拍照积分列表
     */
    MC_POS_TICKET_BONUS_LIST(120, "猫酷众包拍照积分列表"),
    /**
     * 猫酷小票审核记录列表
     */
    MC_RECEIPT_VERIFY_RECORD_LIST(121, "猫酷小票审核记录列表"),
    /**
     * 等级变更记录列表
     */
    GRADE_RECORD_LIST(122, "等级变更记录列表"),
    /**
     * 客服台积分列表
     */
    CS_TICKET_BONUS_LIST(123, "客服台积分列表"),
    /**
     * 商户规则列表
     */
    RV_SHOP_RULE_LIST(124, "商户规则列表"),
    /**
     * 消费积分审计记录列表
     */
    CONS_BONUS_AUDIT_RECORD_LIST(125, "消费积分审计记录列表"),
    /**
     * 自研AI识别详细信息列表
     */
    MC_POS_TICKET_SELF_DEV_AI(126, "自研AI识别详细信息列表"),
    /**
     * 商户识别模版列表
     */
    OCR_TEMPLATE(127, "商户识别模版列表"),
    /**
     * 自研AI识别结果列表
     */
    OCR_DISCERN_RESULT(128, "自研AI识别结果列表"),
    /**
     * 拍照积分抽样复审列表
     */
    MC_POS_TICKET_RE_VERIFY(129, "拍照积分抽样复审列表"),
    /**
     * 凭证核销列表
     */
    VOUCHER_RECORD(401, "凭证核销列表"),
    /**
     * 抽奖记录列表
     */
    LOTTERY_RECORD_LIST(402, "抽奖记录列表"),
    /**
     * 报名记录列表
     */
    SIGN_RECORD_LIST(403, "报名记录列表"),
    /**
     * 付费会员购买记录
     */
    VIP_ORDER_LIST(404, "付费会员购买记录"),
    /**
     * 积分变更记录列表
     */
    BONUS_HISTORY_USER_LIST(405, "积分变更记录列表"),
    /**
     * 付费会员兑换码明细
     */
    VIP_REDEEM_CODE_DETAIL(406, "付费会员兑换码明细"),
    /**
     * 开户二维码
     */
    USER_QR_CODE(407, "开户二维码"),
    /**
     * 付费会员列表
     */
    VIP_MEMBER_PLUS(408, "付费会员列表"),
    /**
     * 付费会员退单列表
     */
    VIP_REFUND_LIST(409, "付费会员退单列表"),
    /**
     * 兑换码明细列表
     */
    VIP_REDEEM_CODE_DETAIL_LIST(410, "兑换码明细列表"),
    /**
     * 积分商城订单
     */
    SHOPPING_MALL_ORDER(501, "积分商城订单"),
    /**
     * 积分商城退单
     */
    SHOPPING_MALL_RETURN_ORDER(502, "积分商城退单"),
    /**
     * 积分商城集团订单
     */
    SHOPPING_MALL_GROUP_ORDER(503, "积分商城集团订单"),
    /**
     * 积分商城对账单
     */
    SHOPPING_MALL_ACCOUNT_STATEMENT(504, "积分商城对账单"),
    /**
     * 积分商城集团对账单
     */
    SHOPPING_MALL_GROUP_ACCOUNT_STATEMENT(505, "积分商城集团对账单"),
    /**
     * 猫管家发券列表
     */
    CAT_SEND_VOUCHER_LIST(601, "猫管家发券列表"),
    /**
     * 猫管家券操作记录列表
     */
    OP_RECORD_LIST(602, "猫管家券操作记录列表"),
    /**
     * 猫管家发券记录
     */
    RECORD_LIST(603, "猫管家发券记录"),
    /**
     * 客户经理客户列表
     */
    CM_CUSTOMER_LIST(604, "客户经理客户列表"),
    /**
     * 客户服务记录列表
     */
    CM_SERVICE_LIST(605, "客户服务记录列表"),
    /**
     * 小票二维码投放点
     */
    DELIVERY_POINT_LIST(700, "小票二维码投放点"),
    /**
     * 营销插件抽奖记录
     */
    FUN_DRAW_LIST(801, "营销插件抽奖记录"),
    /**
     * 营销插件中奖记录
     */
    FUN_WIN_LIST(802, "营销插件中奖记录"),
    /**
     * 营销插件机会操作记录
     */
    CHANCE_OPERATE_LIST(803, "营销插件机会操作记录"),
    /**
     * 优惠领取记录
     */
    PROMOTION_RECEIVE_LIST(860, "优惠领取记录"),
    /**
     * 活动订单记录
     */
    ACTIVITY_ORDER_LIST(862, "活动订单记录"),
    /**
     * 开票单记录列表
     */
    INVOICE_ORDER_LIST(903, "开票单记录列表"),
    /**
     * 积分换礼订单
     */
    GIFT_ORDER(904, "积分换礼订单"),
    /**
     * 商户图片
     */
    SHOP_LOGO(905, "商户图片"),
    /**
     * 运营管理列表
     */
    OPERATION_LIST(906, "运营管理列表"),
    /**
     * 积分结算单-积分明细总表
     */
    BS_STATEMENT_TOTAL(920, "积分结算单-积分明细总表"),
    /**
     * 积分结算单-积分结算单明细表
     */
    BS_STATEMENT_DETAIL(921, "积分结算单-积分结算单明细表"),
    /**
     * 积分结算单-活动生产积分汇总表
     */
    BS_ACTIVITY_BONUS_SUM(922, "积分结算单-活动生产积分汇总表"),
    /**
     * 积分结算单-消费生产积分汇总表
     */
    BS_CONSUME_BONUS_SUM(923, "积分结算单-消费生产积分汇总表"),
    /**
     * 积分结算单-积分结算表
     */
    BS_BONUS_STATEMENT(924, "积分结算单-积分结算表"),
    /**
     * 积分结算单-历史出账表
     */
    BS_STATEMENT_HISTORY(925, "积分结算单-历史出账表"),
    /**
     * 积分结算单-结算单元表
     */
    BS_STATEMENT_UNIT(926, "积分结算单-结算单元表"),
    /**
     * 电影运营平台-订单列表
     */
    CINEMA_OPERATE_LIST(930, "电影运营平台-订单列表");

    private final int code;
    private final String desc;

    ExportExcelType(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    @Override
    public int getCode() {
        return code;
    }

    @Override
    public String getDesc() {
        return desc;
    }
}
