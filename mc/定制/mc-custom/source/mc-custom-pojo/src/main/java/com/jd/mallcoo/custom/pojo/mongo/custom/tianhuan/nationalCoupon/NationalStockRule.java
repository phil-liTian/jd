package com.jd.mallcoo.custom.pojo.mongo.custom.tianhuan.nationalCoupon;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2025/10/27
 * 全明惠规则
 */
@Document(collection = "THNationalStockRule")
public class NationalStockRule extends BaseMallIdEntity {
    /**
     * 活动Id
     */
    @Field("ActivityId")
    private long activityId;
    /**
     * 活动名称
     */
    @Field("ActivityName")
    private String activityName;
    /**
     * 规则名称
     */
    @Field("RuleName")
    private String ruleName;
    /**
     * 规则类型
     * 1：年
     * 2：月
     * 3：周
     * 4：不循环
     */
    @Field("RuleType")
    private Integer ruleType;
    /**
     * 年循环
     */
    @Field("Years")
    private List<String> years;
    /**
     * 月循环
     */
    @Field("Months")
    private List<String> months;

    /**
     * 周
     */
    @Field("Weeks")
    private List<String> weeks;

    /**
     * 固定时间
     */
    @Field("FixedTimes")
    private List<String> fixedTimes;

    /**
     * 执行时间
     */
    @Field("ExecuteTime")
    private  String executeTime;
    /**
     * 释放库存类型
     */
    @Field("StockReleaseType")
    private Integer stockReleaseType;
    /**
     * 总库存数
     */
    @Field("AllStockCount")
    private long allStockCount;

    /**
     * 剩余库存
     */
    @Field("AllRemainStockCount")
    private long allRemainStockCount;
    /**
     * 单次库存释放
     */
    @Field("StockCount")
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
     * 状态
     */
    @Field("Status")
    private int status;

    public long getActivityId() {
        return activityId;
    }

    public void setActivityId(long activityId) {
        this.activityId = activityId;
    }

    public String getActivityName() {
        return activityName;
    }

    public void setActivityName(String activityName) {
        this.activityName = activityName;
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

    public String getExecuteTime() {
        return executeTime;
    }

    public void setExecuteTime(String executeTime) {
        this.executeTime = executeTime;
    }

    public Integer getStockReleaseType() {
        return stockReleaseType;
    }

    public void setStockReleaseType(Integer stockReleaseType) {
        this.stockReleaseType = stockReleaseType;
    }

    public long getAllStockCount() {
        return allStockCount;
    }

    public void setAllStockCount(long allStockCount) {
        this.allStockCount = allStockCount;
    }

    public long getAllRemainStockCount() {
        return allRemainStockCount;
    }

    public void setAllRemainStockCount(long allRemainStockCount) {
        this.allRemainStockCount = allRemainStockCount;
    }

    public Long getStockCount() {
        return stockCount;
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

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }
}
