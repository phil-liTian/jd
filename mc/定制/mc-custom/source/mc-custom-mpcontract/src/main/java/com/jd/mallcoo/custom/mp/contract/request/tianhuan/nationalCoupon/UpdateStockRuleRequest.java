package com.jd.mallcoo.custom.mp.contract.request.tianhuan.nationalCoupon;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.IdRequest;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2025/10/27
 */
public class UpdateStockRuleRequest extends IdRequest {
    /**
     * 活动Id
     */
    @JsonProperty("ActivityId")
    private long activityId;
    /**
     * 规则名称
     */
    @JsonProperty("RuleName")
    private String ruleName;
    /**
     * 规则类型
     * 1：年
     * 2：月
     * 3：周
     * 4：不循环
     */
    @JsonProperty("RuleType")
    private Integer ruleType;
    /**
     * 年循环
     */
    @JsonProperty("Years")
    private List<String> years;
    /**
     * 月循环
     */
    @JsonProperty("Months")
    private List<String> months;

    /**
     * 周
     */
    @JsonProperty("Weeks")
    private List<String> weeks;

    /**
     * 固定时间
     */
    @JsonProperty("FixedTimes")
    private List<String> fixedTimes;
    /**
     * 释放库存类型
     */
    @JsonProperty("StockReleaseType")
    private Integer stockReleaseType;
    /**
     * 总库存数
     */
    @JsonProperty("AllStockCount")
    private long allStockCount;
    /**
     * 修改库存
     */
    @JsonProperty("UpdateStockCount")
    private Long updateStockCount;
    /**
     * 单次库存释放
     */
    @JsonProperty("StockCount")
    private  Long stockCount;

    /**
     * 最小值
     */
    @JsonProperty("MinStockCount")
    private  Long minStockCount;

    /**
     * 最大值
     */
    @JsonProperty("MaxStockCount")
    private  Long maxStockCount;

    /**
     * 执行时间
     */
    @JsonProperty("ExecuteTime")
    private  String executeTime;

    public String getExecuteTime() {
        return executeTime;
    }

    public void setExecuteTime(String executeTime) {
        this.executeTime = executeTime;
    }

    public Long getUpdateStockCount() {
        return updateStockCount;
    }

    public void setUpdateStockCount(Long updateStockCount) {
        this.updateStockCount = updateStockCount;
    }

    public Integer getStockReleaseType() {
        return stockReleaseType;
    }

    public void setStockReleaseType(Integer stockReleaseType) {
        this.stockReleaseType = stockReleaseType;
    }

    public void setStockCount(Long stockCount) {
        this.stockCount = stockCount;
    }

    public Long getMinStockCount() {
        return minStockCount;
    }

    public void setMinStockCount(Long minStockCount) {
        this.minStockCount = minStockCount;
    }

    public Long getMaxStockCount() {
        return maxStockCount;
    }

    public void setMaxStockCount(Long maxStockCount) {
        this.maxStockCount = maxStockCount;
    }

    public long getActivityId() {
        return activityId;
    }

    public void setActivityId(long activityId) {
        this.activityId = activityId;
    }

    public String getRuleName() {
        return ruleName;
    }

    public void setRuleName(String ruleName) {
        this.ruleName = ruleName;
    }

    public Integer getRuleType() {
        return ruleType;
    }

    public void setRuleType(Integer ruleType) {
        this.ruleType = ruleType;
    }

    public List<String> getYears() {
        return years;
    }

    public void setYears(List<String> years) {
        this.years = years;
    }

    public List<String> getMonths() {
        return months;
    }

    public void setMonths(List<String> months) {
        this.months = months;
    }

    public List<String> getWeeks() {
        return weeks;
    }

    public void setWeeks(List<String> weeks) {
        this.weeks = weeks;
    }

    public List<String> getFixedTimes() {
        return fixedTimes;
    }

    public void setFixedTimes(List<String> fixedTimes) {
        this.fixedTimes = fixedTimes;
    }

    public long getAllStockCount() {
        return allStockCount;
    }

    public void setAllStockCount(long allStockCount) {
        this.allStockCount = allStockCount;
    }

    public Long getStockCount() {
        return stockCount;
    }
}
