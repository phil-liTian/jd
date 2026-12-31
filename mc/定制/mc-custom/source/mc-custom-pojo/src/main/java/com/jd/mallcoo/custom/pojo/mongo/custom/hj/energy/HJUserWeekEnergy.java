package com.jd.mallcoo.custom.pojo.mongo.custom.hj.energy;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseStringEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 绿能每周
 */
@Document(value = "HJUserWeekEnergy")
public class HJUserWeekEnergy extends BaseStringEntity {

    @Field("MallID")
    public Long mallID;

    /**
     * 用户ID
     */
    @Field(value = "UserId")
    private Long userId;

    /**
     * 累积能量值
     */
    @Field(value = "TotalEnergyValue")
    private long totalEnergyValue;

    /**
     * 年份
     */
    @Field(value = "Year")
    private Integer year;

    /**
     * 默认 周一 开始
     * 第几周
     */
    @Field(value = "WeekOfYear")
    private Integer weekOfYear;

    /**
     * 记录更新时间
     */
    @Field(value = "UpdateTime")
    private LocalDateTime updateTime;


    public LocalDateTime getUpdateTime() {
        return updateTime;
    }

    public void setUpdateTime(LocalDateTime updateTime) {
        this.updateTime = updateTime;
    }

    public Long getMallID() {
        return mallID;
    }

    public void setMallID(Long mallID) {
        this.mallID = mallID;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public long getTotalEnergyValue() {
        return totalEnergyValue;
    }

    public void setTotalEnergyValue(long totalEnergyValue) {
        this.totalEnergyValue = totalEnergyValue;
    }

    public Integer getYear() {
        return year;
    }

    public void setYear(Integer year) {
        this.year = year;
    }

    public Integer getWeekOfYear() {
        return weekOfYear;
    }

    public void setWeekOfYear(Integer weekOfYear) {
        this.weekOfYear = weekOfYear;
    }
}
