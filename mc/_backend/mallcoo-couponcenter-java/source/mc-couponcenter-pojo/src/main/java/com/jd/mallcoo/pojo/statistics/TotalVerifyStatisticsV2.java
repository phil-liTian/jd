package com.jd.mallcoo.pojo.statistics;

import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 累计核销统计实体
 */
@Document(collection = "TotalVerifyStatisticsV2")
public class TotalVerifyStatisticsV2 {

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
     * 核销数量
     */
    @Field("Count")
    private long count;

    /**
     * 撤销核销数量
     * 核销的券中，又被当前商户或商场撤销核销的数量
     */
    @Field("CancelCount")
    private long cancelCount;

    /**
     * 更新时间
     */
    @Field("UpdateTime")
    private LocalDateTime updateTime;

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

    /**
     * 构造函数
     */
    public TotalVerifyStatisticsV2() {
        this.cancelCount = 0;
    }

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

    public long getCancelCount() {
        return cancelCount;
    }

    public void setCancelCount(long cancelCount) {
        this.cancelCount = cancelCount;
    }

    public LocalDateTime getUpdateTime() {
        return updateTime;
    }

    public void setUpdateTime(LocalDateTime updateTime) {
        this.updateTime = updateTime;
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
