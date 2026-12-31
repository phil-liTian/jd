package com.jd.mallcoo.crm.code.api;

/**
 * @Author: zzc
 * @Date: 2020/9/17 11:26
 */
public enum ConsumeCodeEnum {
    /**
     * 消费记录已经积分
     */
    CONSUME_HAS_BONUS(2101, "消费记录已经积分"),
    /**
     * 消费积分记录不存在
     */
    BONUS_LOG_NOT_EXIST(2102, "消费积分记录不存在"),
    /**
     * 消费记录已经被他人积分
     */
    ConsumeHasBonusByOther(2103, "消费记录已经被他人积分"),
    /**
     * 订单已经被其他用户使用
     */
    ORDER_USED_OTHER(2104, "订单已经被其他用户使用"),
    /**
     * 存在没有完成的退单
     */
    HAS_UNFINISHED_RETURN_ORDER(2105, "存在没有完成的退单"),
    /**
     * 消费积分退货锁定
     */
    CONSUME_BONUS_RETURN_LOCK(2106, "消费积分退货锁定"),
    /**
     * 需要补消费积分差值
     */
    NEED_DIFFERENCE(2107, "需要补消费积分差值"),
    /**
     * 超过可退金额
     */
    OVER_RETURN_AMOUNT(2108, "超过可退金额"),
    /**
     * 退单已完成
     */
    RETURN_ORDER_SUCCESS(2109, "退单已完成"),
    /**
     * 消费已参与满赠
     */
    BONUS_EXIST_FULL_GIFT(2110, "消费已参与满赠"),
    /**
     * 此消费已退完
     */
    CONSUME_ORDER_SUCCESS(2111, "此消费已退完"),
    /**
     * 此消费未审核
     */
    UNAUDITED(2112, "此消费未审核"),

    SERIAL_NUMBER(21113, ""),

    /**
     * 退单异常
     */
    EXCEPTION(2999, "退单异常"),
    /**
     * 存在没有完成的退单
     */
    HAS_NO_END_RETURN_ORDER(3101, "存在没有完成的退单"),
    /**
     * 需要补消费积分差值
     */
    BONUS_NEED_DIFFERENCE(3103, "需要补消费积分差值"),
    /**
     * 消费单已超出有效时间
     */
    BONUS_EXPIRE(3104, "消费单已超出有效时间");
    /**
     * 枚举值
     */
    private final int code;
    /**
     * 枚举描述
     */
    private final String desc;

    ConsumeCodeEnum(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    public int getCode() {
        return code;
    }

    public String getDesc() {
        return desc;
    }
}
