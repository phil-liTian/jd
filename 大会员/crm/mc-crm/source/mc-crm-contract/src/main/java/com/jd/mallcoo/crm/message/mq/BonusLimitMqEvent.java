package com.jd.mallcoo.crm.message.mq;

/**
 * 积分超上限 MQ 事件
 *
 * @author yuanchengman
 * @date 2021-07-29
 */
public class BonusLimitMqEvent extends BaseMqMsg {
    /**
     * 用户id
     */
    private Long userId;

    /**
     * 用户外部编号
     */
    private String userRefId;

    /**
     * refId
     */
    private String refId;

    /**
     * 商户id
     */
    private Long shopId;

    /**
     * 触发上限的值（积分或次数）
     */
    private String value;

    /**
     * 积分上限的规则值（积分或次数）
     */
    private String ruleValue;

    /**
     * 触发上限的积分类型
     */
    private Integer limitBonusAction;

    /**
     * 当前积分的积分类型
     */
    private Integer currentBonusAction;

    /**
     * 积分上限场景类型（1:商场，2:商户）
     */
    private Integer limitSceneType;

    /**
     * 积分上限对象类型（1:商场Or商户，2:个人）
     */
    private Integer limitObjType;

    /**
     * 积分上限动作类型（1:积分，2:次数）
     */
    private Integer limitActionType;

    /**
     * 时间类型（1:每天，2:每月）
     */
    private Integer limitTimeType;

    /**
     * 备注
     */
    private String remark;

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public String getUserRefId() {
        return userRefId;
    }

    public void setUserRefId(String userRefId) {
        this.userRefId = userRefId;
    }

    public String getRefId() {
        return refId;
    }

    public void setRefId(String refId) {
        this.refId = refId;
    }

    public Long getShopId() {
        return shopId;
    }

    public void setShopId(Long shopId) {
        this.shopId = shopId;
    }

    public String getValue() {
        return value;
    }

    public void setValue(String value) {
        this.value = value;
    }

    public String getRuleValue() {
        return ruleValue;
    }

    public void setRuleValue(String ruleValue) {
        this.ruleValue = ruleValue;
    }

    public Integer getLimitBonusAction() {
        return limitBonusAction;
    }

    public void setLimitBonusAction(Integer limitBonusAction) {
        this.limitBonusAction = limitBonusAction;
    }

    public Integer getCurrentBonusAction() {
        return currentBonusAction;
    }

    public void setCurrentBonusAction(Integer currentBonusAction) {
        this.currentBonusAction = currentBonusAction;
    }

    public Integer getLimitSceneType() {
        return limitSceneType;
    }

    public void setLimitSceneType(Integer limitSceneType) {
        this.limitSceneType = limitSceneType;
    }

    public Integer getLimitObjType() {
        return limitObjType;
    }

    public void setLimitObjType(Integer limitObjType) {
        this.limitObjType = limitObjType;
    }

    public Integer getLimitActionType() {
        return limitActionType;
    }

    public void setLimitActionType(Integer limitActionType) {
        this.limitActionType = limitActionType;
    }

    public Integer getLimitTimeType() {
        return limitTimeType;
    }

    public void setLimitTimeType(Integer limitTimeType) {
        this.limitTimeType = limitTimeType;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }
}
