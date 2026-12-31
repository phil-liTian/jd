package com.jd.mallcoo.tuan.common.enums;

/**
 * 订单状态
 * 备注：增加、修改状态时请务必检查支付逻辑
 */
public enum OrderStatus implements CommonEnum {
    /**
     * 初始化（c端显示：待支付）
     */
    Init(0, "初始化"),

    /**
     * 创建成功（c端显示：待支付）
     */
    Created(10, "待支付"),

    /**
     * 用户取消订单
     */
    UserCanceled(20, "已取消"),

    /**
     * 支付过期(c端显示：订单关闭)
     */
    Expire(30, "已过期"),

    /**
     * 支付成功（c端显示：已支付）
     */
    Payed(40, "已支付"),

    /**
     * 等待发货
     */
    WaitDelivery(50, "等待发货"),

    /**
     * 已完成（c端显示：已支付）
     */
    Deliveried(60, "已完成"),

    /**
     * 发货失败（c端显示：订单关闭）
     */
    DeliveryFailed(61, "发货失败"),

    /**
     * 发券中（mp端显示,C端不显示）
     */
    Delivering(62, "发券中"),

    /**
     * 部分发券
     */
    Partial(63, "部分发券"),

    /**
     * 积分抵扣失败（c端显示：订单关闭）
     */
    ScoreDeductFailed(70, "积分抵扣失败"),

    /**
     * 拼团已过期（c端显示：订单关闭）
     */
    GroupExpire(80, "拼团已过期"),

    /**
     * 开团有效期已过
     */
    OpenGroupExpire(90, "开团有效期已过"),

    /**
     * 支付中(现金已支付，积分扣款中)
     */
    Paying(100, "支付中");

    private final int code;
    private final String desc;

    OrderStatus(int code, String desc) {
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
