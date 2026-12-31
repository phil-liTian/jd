package com.jd.mallcoo.crm.message.api;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.crm.common.encode.UrlEncode;

/**
 * 积分超上限 API 事件
 *
 * @author yuanchengman
 * @date 2021-07-29
 */
public class BonusLimitApiEvent extends BaseApiMsg {
    /**
     * userId
     */
    @JsonProperty("RefID")
    private String userId;

    /**
     * 商户id
     */
    @JsonProperty("ShopCode")
    private Long shopId;

    /**
     * 触发上限的值（积分或次数）
     */
    @JsonProperty("Value")
    private String value;

    /**
     * 积分上限的规则值（积分或次数）
     */
    @JsonProperty("RuleValue")
    private String ruleValue;

    /**
     * 触发上限的积分类型
     */
    @JsonProperty("BonusAction")
    private Integer limitBonusAction;

    /**
     * 当前积分的积分类型
     */
    @JsonProperty("CurBonusAction")
    private Integer currentBonusAction;

    /**
     * 积分上限场景类型（1:商场，2:商户）
     */
    @JsonProperty("BonusLimitSceneType")
    private Integer limitSceneType;

    /**
     * 积分上限对象类型（1:商场Or商户，2:个人）
     */
    @JsonProperty("BonusLimitObjType")
    private Integer limitObjType;

    /**
     * 积分上限动作类型（1:积分，2:次数）
     */
    @JsonProperty("BonusLimitActionType")
    private Integer limitActionType;

    /**
     * 时间类型（1:每天，2:每月）
     */
    @JsonProperty("BonusLimitTimeType")
    private Integer limitTimeType;

    /**
     * 备注
     */
    @JsonProperty("Desc")
    @UrlEncode
    private String remark;

    public String getUserId() {
        return userId;
    }

    public void setUserId(String userId) {
        this.userId = userId;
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
