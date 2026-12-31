package com.jd.mallcoo.pojo.statistics;

import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 发券统计（每日）
 */
@Document(collection = "DailySendCouponStatistics")
public class DailySendCouponStatistics {

    /**
     * 自动增长列
     */
    @Id
    private String id;

    /**
     * 商场ID
     */
    @Field("MallID")
    private long mallID;

    /**
     * 商户ID
     */
    @Field("ShopID")
    private long shopID;

    /**
     * 券模板ID（CardVoucherRule.ID）（券中心模板ID）
     */
    @Field("CVRID")
    private long cvrId;

    /**
     * 发券数量
     */
    @Field("Count")
    private long count;

    /**
     * 日期的天数
     */
    @Field("CreateTimeCount")
    private long createTimeCount;

    /**
     * 创建日期
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    /**
     * 统计类别
     * 枚举类型：StatisticsType
     */
    @Field("StatisticsType")
    private int statisticsType;

    /**
     * 唯一值
     */
    @Field("Only")
    private String only;

    // Getters and Setters

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }

    public long getMallID() {
        return this.mallID;
    }

    public void setMallID(long mallID) {
        this.mallID = mallID;
    }

    public long getShopID() {
        return this.shopID;
    }

    public void setShopID(long shopID) {
        this.shopID = shopID;
    }

    public long getCVRID() {
        return cvrId;
    }

    public void setCVRID(long cvrId) {
        this.cvrId = cvrId;
    }

    public long getCount() {
        return count;
    }

    public void setCount(long count) {
        this.count = count;
    }

    public long getCreateTimeCount() {
        return createTimeCount;
    }

    public void setCreateTimeCount(long createTimeCount) {
        this.createTimeCount = createTimeCount;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public int getStatisticsType() {
        return statisticsType;
    }

    public void setStatisticsType(int statisticsType) {
        this.statisticsType = statisticsType;
    }

    public String getOnly() {
        return only;
    }

    public void setOnly(String only) {
        this.only = only;
    }
}
