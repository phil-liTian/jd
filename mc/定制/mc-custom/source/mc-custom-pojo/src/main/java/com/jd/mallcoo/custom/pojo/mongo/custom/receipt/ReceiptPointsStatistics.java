package com.jd.mallcoo.custom.pojo.mongo.custom.receipt;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.index.CompoundIndex;
import org.springframework.data.mongodb.core.index.CompoundIndexes;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDate;
import java.time.LocalDateTime;

/**
 * IFS小票积分统计表
 * 统计维度：
 * 1. 全局中单商户 每日、每周、每月、每季度、每年 参与积分次数
 * 2. 单次活动中，单商户 每日、活动期间 参与积分次数
 */
@Document(collection = "ReceiptPointsStatistics")
//@CompoundIndexes({
//    @CompoundIndex(name = "idx_store_activity_date_type", def = "{'storeId': 1, 'activityId': 1, 'statisticsDate': 1, 'statisticsType': 1}", unique = true),
//    @CompoundIndex(name = "idx_mall_store_activity", def = "{'mallid': 1, 'storeId': 1, 'activityId': 1}"),
//    @CompoundIndex(name = "idx_activity_date_type", def = "{'activityId': 1, 'statisticsDate': 1, 'statisticsType': 1}"),
//    @CompoundIndex(name = "idx_store_date_type", def = "{'storeId': 1, 'statisticsDate': 1, 'statisticsType': 1}")
//})
public class ReceiptPointsStatistics extends BaseMallIdEntity {

    /**
     * 商户ID
     */
    @Field("StoreId")
    private Long storeId;

    /**
     * 商户名称
     */
    @Field("StoreName")
    private String storeName;
//
//    /**
//     * 统计范围
//     * 1：全局统计（不限活动）
//     * 2：单活动统计
//     */
//    @Field("StatisticsScope")
//    private Integer statisticsScope;

    /**
     * 活动ID（全局统计时为null）
     */
    @Field("ActivityId")
    private Long activityId;

    /**
     * 活动名称（全局统计时为null）
     */
    @Field("ActivityName")
    private String activityName;

    /**
     * 统计日期
     * 单日统计
     */
    @Field("StatisticsDate")
    private LocalDate statisticsDate;

    /**
     * 年份
     */
    @Field("Year")
    private Integer year;

    /**
     * 季度（1-4）
     */
    @Field("Quarter")
    private Integer quarter;

    /**
     * 月份（1-12）
     */
    @Field("Month")
    private Integer month;

    @Field("Counts")
    private Long counts;

    /**
     * 备注
     */
    @Field("Remark")
    private String remark;

    public Long getCounts() {
        return counts;
    }

    public void setCounts(Long counts) {
        this.counts = counts;
    }

    public Long getStoreId() {
        return storeId;
    }

    public void setStoreId(Long storeId) {
        this.storeId = storeId;
    }

    public String getStoreName() {
        return storeName;
    }

    public void setStoreName(String storeName) {
        this.storeName = storeName;
    }

    public Long getActivityId() {
        return activityId;
    }

    public void setActivityId(Long activityId) {
        this.activityId = activityId;
    }

    public String getActivityName() {
        return activityName;
    }

    public void setActivityName(String activityName) {
        this.activityName = activityName;
    }

    public LocalDate getStatisticsDate() {
        return statisticsDate;
    }

    public void setStatisticsDate(LocalDate statisticsDate) {
        this.statisticsDate = statisticsDate;
    }
//
//    public Integer getStatisticsScope() {
//        return statisticsScope;
//    }
//
//    public void setStatisticsScope(Integer statisticsScope) {
//        this.statisticsScope = statisticsScope;
//    }

    public Integer getYear() {
        return year;
    }

    public void setYear(Integer year) {
        this.year = year;
    }

    public Integer getMonth() {
        return month;
    }

    public void setMonth(Integer month) {
        this.month = month;
    }

    public Integer getQuarter() {
        return quarter;
    }

    public void setQuarter(Integer quarter) {
        this.quarter = quarter;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }
}