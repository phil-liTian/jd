package com.jd.paas.custom.pojo.mongo.pos;

import lombok.Data;

/**
 * @Author penghaiqing3
 * @Date 2025/2/8 17:33
 * @Desc TODO
 */
@Data
public class CompensateBonusEntity {
    /**
     * 账户积分
     */
    private double accountBonus;

    /**
     * 抵现积分
     */
    private double cashBonus;

    /**
     * 待偿还积分
     */
    private double waitRepayBonus;

    /**
     * 满赠积分
     */
    private double imsBonus;

    /**
     * 消费积分
     */
    private double consumeBonus;

    /**
     * 正账积分 = 账户积分 + 抵现积分
     */
    private double totalBonus;

    /**
     * 待减积分 = 待偿还积分 + 满赠积分 + 消费积分
     */
    private double decBonus;

    /**
     * 积分预估补偿金额
     */
    private double estimateBonusAmount;

    /**
     * 积分实际补偿金额
     */
    private double realBonusAmount;

    /**
     * 剩余积分 = 正账积分 - 待减积分
     */
    private double surplusBonus;
}
