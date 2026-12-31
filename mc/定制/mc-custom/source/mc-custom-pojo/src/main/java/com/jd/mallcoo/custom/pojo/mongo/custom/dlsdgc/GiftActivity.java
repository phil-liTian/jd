package com.jd.mallcoo.custom.pojo.mongo.custom.dlsdgc;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 礼品兑换活动配置
 */
@Document(collection = "GiftActivity")
public class GiftActivity extends BaseMallIdEntity {

    /**活动名称*/
    @Field(value = "Name")
    private String name;

    /**活动编号*/
    @Field(value = "ActivityNo")
    private String activityNo;

    /**权重*/
    @Field(value = "Rank")
    private Integer rank;

    /**背景图片*/
    @Field(value = "Image")
    private String image;

    /**活动开始时间*/
    @Field(value = "StartTime")
    private LocalDateTime startTime;

    /**活动结束时间*/
    @Field(value = "EndTime")
    private LocalDateTime endTime;

    /**积分清零时间*/
    @Field(value = "ClearTime")
    private LocalDateTime clearTime;

    /**
     * 活动状态
     */
    @Field(value = "Status")
    private Integer status;

    /**设置积分档位区间*/
    @Field(value = "BonusBandList")
    private List<GiftBonusBand> bonusBandList;


    /**兑礼详情*/
    @Field(value = "Describe")
    private String describe;

    /**兑换规则*/
    @Field(value = "ExchangeRules")
    private String exchangeRules;


    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getActivityNo() {
        return activityNo;
    }

    public void setActivityNo(String activityNo) {
        this.activityNo = activityNo;
    }

    public Integer getRank() {
        return rank;
    }

    public void setRank(Integer rank) {
        this.rank = rank;
    }

    public String getImage() {
        return image;
    }

    public void setImage(String image) {
        this.image = image;
    }

    public LocalDateTime getStartTime() {
        return startTime;
    }

    public void setStartTime(LocalDateTime startTime) {
        this.startTime = startTime;
    }

    public LocalDateTime getEndTime() {
        return endTime;
    }

    public void setEndTime(LocalDateTime endTime) {
        this.endTime = endTime;
    }

    public LocalDateTime getClearTime() {
        return clearTime;
    }

    public void setClearTime(LocalDateTime clearTime) {
        this.clearTime = clearTime;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public List<GiftBonusBand> getBonusBandList() {
        return bonusBandList;
    }

    public void setBonusBandList(List<GiftBonusBand> bonusBandList) {
        this.bonusBandList = bonusBandList;
    }


    public String getDescribe() {
        return describe;
    }

    public void setDescribe(String describe) {
        this.describe = describe;
    }

    public String getExchangeRules() {
        return exchangeRules;
    }

    public void setExchangeRules(String exchangeRules) {
        this.exchangeRules = exchangeRules;
    }
}

