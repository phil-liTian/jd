package com.jd.paas.custom.pojo.mongo.pos;

import lombok.Data;

/**
 * @Author penghaiqing3
 * @Date 2025/2/8 17:02
 * @Desc 满赠权益
 */
@Data
public class ImsRightsEntity {

    /**
     * 满赠活动ID
     */
    private Long planId;

    /**
     * 满赠活动名称
     */
    private String planName;

    /**
     * 权益类型 0：积分 其余各种券类型ID
     */
    private int rightsType;

    /**
     * 权益类型名称
     */
    private String rightsTypeName;

    /**
     * 权益名称
     */
    private String rightsName;

    /**
     * 权益积分
     */
    private double rightsBonus;

    /**
     * 权益状态 3：未使用 1：已使用 2：已过期 5:已作废
     */
    private int rightsStatus;

    /**
     * 权益ID
     */
    private Long rightsId;

    /**
     * 是否需要补偿
     */
    private boolean needCompensate;
    /**
     * 预估补偿金额
     */
    private double compensateAmount;
    /**
     * 实际补偿金额
     */
    private double realCompensateAmount;
}
