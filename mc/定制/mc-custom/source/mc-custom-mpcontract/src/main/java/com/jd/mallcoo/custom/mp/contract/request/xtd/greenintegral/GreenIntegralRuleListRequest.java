package com.jd.mallcoo.custom.mp.contract.request.xtd.greenintegral;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;

/**
 * @author liuxiaoqing45
 * @date 2022-08-15
 */
public class GreenIntegralRuleListRequest extends BasePageRequest {
    /**
     * 规则层级
     */
    @JsonProperty(value = "RuleLevel")
    private Integer ruleLevel;
    /**
     * 规则名称
     */
    @JsonProperty(value = "RuleName")
    private String ruleName;
    /**
     * 一级业态
     */
    @JsonProperty(value = "OneLevelCategory")
    private Long oneLevelCategory;
    /**
     * 二级业态
     */
    @JsonProperty(value = "TwoLevelCategory")
    private Long twoLevelCategory;
    /**
     * 状态
     */
    @JsonProperty(value = "Status")
    private Integer status;
    /**
     * 状态
     */
    @JsonProperty(value = "ShopId")
    private Long shopId;

    public Long getOneLevelCategory() {
        return oneLevelCategory;
    }

    public void setOneLevelCategory(Long oneLevelCategory) {
        this.oneLevelCategory = oneLevelCategory;
    }

    public Long getTwoLevelCategory() {
        return twoLevelCategory;
    }

    public void setTwoLevelCategory(Long twoLevelCategory) {
        this.twoLevelCategory = twoLevelCategory;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public Long getShopId() {
        return shopId;
    }

    public void setShopId(Long shopId) {
        this.shopId = shopId;
    }

    public Integer getRuleLevel() {
        return ruleLevel;
    }

    public void setRuleLevel(Integer ruleLevel) {
        this.ruleLevel = ruleLevel;
    }

    public String getRuleName() {
        return ruleName;
    }

    public void setRuleName(String ruleName) {
        this.ruleName = ruleName;
    }
}
