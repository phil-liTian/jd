package com.jd.mallcoo.custom.mp.contract.dto.ifs;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2023-07-08
 */
public class MedalDiscountOrderDto {
    /**
     * 数据ID
     */
    @JsonProperty("Id")
    private long id;
    /**
     * 规则ID
     */
    @JsonProperty("RuleId")
    private long ruleId;
    /**
     * 规则名称
     */
    @JsonProperty("RuleName")
    private String ruleName;
    /**
     * 模块
     * 1：活动
     * 2:积分换礼
     */
    @JsonProperty("Module")
    private int  module;
    /**
     * 业务ID
     */
    @JsonProperty("BusinessId")
    private long businessId;
    /**
     * 业务标题
     */
    @JsonProperty("BusinessTitle")
    private String  businessTitle;
    /**
     *业务订单ID
     */
    @JsonProperty("BusinessOrderNo")
    private String businessOrderNo;
    /**
     * 勋章折扣详情
     */
    @JsonProperty("MedalDiscounts")
    private List<MedalDiscountDto> medalDiscounts;
    /**
     * 积分
     */
    @JsonProperty("Bonus")
    private long bonus;
    /**
     * 折扣积分
     */
    @JsonProperty("DisCountBonus")
    private long disCountBonus;
    /**
     * 用户ID
     */
    @JsonProperty("UserId")
    private long userId;
    /**
     * 会员卡号
     */
    @JsonProperty("CardNo")
    private String cardNo;
    /**
     * 手机号
     */
    @JsonProperty("Mobile")
    private String mobile;
    /**
     * 状态
     * 1：正常
     * -1：撤销
     */
    @JsonProperty("Status")
    private Integer status;
    /**
     * 开始时间
     */
    @JsonProperty("CreateTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime createTime;

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public long getRuleId() {
        return ruleId;
    }

    public void setRuleId(long ruleId) {
        this.ruleId = ruleId;
    }

    public String getRuleName() {
        return ruleName;
    }

    public void setRuleName(String ruleName) {
        this.ruleName = ruleName;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public int getModule() {
        return module;
    }

    public void setModule(int module) {
        this.module = module;
    }

    public long getBusinessId() {
        return businessId;
    }

    public void setBusinessId(long businessId) {
        this.businessId = businessId;
    }

    public String getBusinessTitle() {
        return businessTitle;
    }

    public void setBusinessTitle(String businessTitle) {
        this.businessTitle = businessTitle;
    }

    public String getBusinessOrderNo() {
        return businessOrderNo;
    }

    public void setBusinessOrderNo(String businessOrderNo) {
        this.businessOrderNo = businessOrderNo;
    }

    public List<MedalDiscountDto> getMedalDiscounts() {
        return medalDiscounts;
    }

    public void setMedalDiscounts(List<MedalDiscountDto> medalDiscounts) {
        this.medalDiscounts = medalDiscounts;
    }

    public long getBonus() {
        return bonus;
    }

    public void setBonus(long bonus) {
        this.bonus = bonus;
    }

    public long getDisCountBonus() {
        return disCountBonus;
    }

    public void setDisCountBonus(long disCountBonus) {
        this.disCountBonus = disCountBonus;
    }

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }
}
