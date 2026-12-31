package com.jd.mallcoo.custom.common.enums.xtd;

import com.jd.mallcoo.custom.common.enums.CommonEnum;

/**
 * @author liuxiaoqing45
 * @date 2023-08-18
 */
public enum IntegralChangeTypeEnum implements CommonEnum {

    /**
     * 消费绿心
     */
    CONSUME(1,"消费绿心"),
    /**
     * iTiandi积分兑换
     */
    INTEGRAL＿EXCHANGE(2,"iTiandi积分兑换"),
    /**
     * 公益捐赠
     */
    DONATE(3,"公益捐赠"),
    /**
     * 任务奖励
     */
    GREEN_QUEST(4,"任务奖励"),
    /**
     * 礼品兑换
     */
    DISCOUNT_GIFT(5,"礼品兑换"),
    /**
     * 活动扣减
     */
    DISCOUNT_ACTIVITY(6,"活动扣减"),
    /**
     * 微信运动
     */
    WECHAT_CAMPAIGN(7,"微信运动"),
    /**
     * 光盘打卡
     */
    CD_CLOCK_IN(8,"光盘打卡"),
    /**
     * 自带杯活动
     */
    SELF_BROUGHT_CUP_ACTIVITY(9,"自带杯活动"),
    /**
     * 新能源缴费
     */
    NEW_ENERGY_PAYMENT(10,"新能源缴费"),
    /**
     * 手动调整
     */
    Manual_adjustment(11,"手动调整"),
    /**
     * 其它
     */
    OTHER(99,"其它");
    private final int code;
    private final String desc;

    IntegralChangeTypeEnum(int code, String desc) {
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
