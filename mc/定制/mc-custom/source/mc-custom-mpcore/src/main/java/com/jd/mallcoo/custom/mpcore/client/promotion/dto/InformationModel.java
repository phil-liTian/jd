package com.jd.mallcoo.custom.mpcore.client.promotion.dto;

/**
 * @author liuxiaoqing45
 * @date 2022-09-22
 */
public class InformationModel {
    /**
     * 名称
     */
    public String ID ;
    /**
     * 名称
     */
    public String Name ;
    /**
     * 图片
     */
    public String Photo ;
    /**
     * 总参与名额
     */
    public Long TotalCount;
    /**
     * 参与名额
     */
    public Long JoinCount ;
    /**
     * 有效剩余名额
     */
    public Long EffectCount ;
    /**
     * 类型
     */
    public Integer UsedForType;
    /**
     * 活动是否需要报名
     */
    public Boolean IsNeedSign ;
    /**
     * 活动需支付金额
     */
    public double PayAmount;
    /**
     * 需支付积分
     */
    public double DeductionBonus ;
}
