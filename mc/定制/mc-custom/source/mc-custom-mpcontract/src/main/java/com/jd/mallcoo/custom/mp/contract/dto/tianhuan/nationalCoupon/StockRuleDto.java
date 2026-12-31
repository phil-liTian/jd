package com.jd.mallcoo.custom.mp.contract.dto.tianhuan.nationalCoupon;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.common.enums.th.NationalCoupon.ActivityStatusEnum;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2025/10/27
 */
public class StockRuleDto {

    @JsonProperty("Id")
    private long id;
    /**
     * 活动Id
     */
    @JsonProperty("ActivityId")
    private long activityId;

    /**
     * 活动名称
     */
    @JsonProperty("ActivityName")
    private String activityName;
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
     * 1:固定量
     * 2：随机数
     */
    @JsonProperty("StockReleaseType")
    private Integer stockReleaseType;
    /**
     * 总库存数
     */
    @JsonProperty("AllStockCount")
    private long allStockCount;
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
     * 剩余库存
     */
    @JsonProperty("AllRemainStockCount")
    private long allRemainStockCount;
    /**
     * 状态
     */
    @JsonProperty("Status")
    private  int status;
    /**
     * 状态
     */
    @JsonProperty("StatusName")
    private  String statusName;
    /**
     * 执行时间
     */
    @JsonProperty("ExecuteTime")
    private  String executeTime;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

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

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }

    public String getStatusName() {
        if (this.status == ActivityStatusEnum.NORMAL.getCode()) {
            return "运行中";
        } else if (this.status == ActivityStatusEnum.FREEZE.getCode()) {
            return "停止中";
        } else {
            return this.statusName;
        }
    }
    public void setStatusName(String statusName) {
        this.statusName = statusName;
    }

    public String getExecuteTime() {
        return executeTime;
    }

    public void setExecuteTime(String executeTime) {
        this.executeTime = executeTime;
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
}
