package com.jd.mallcoo.custom.pojo.mongo.custom.xingheCZK;


import com.jd.mallcoo.custom.pojo.mongo.base.BaseStringEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 星河 统计表
 * 用户购卡统计 次数
 * 转增统计 金额
 */
@Document(collection = "XHStoredStatistics")
public class XHStoredStatistics extends BaseStringEntity {

    @Field("MallID")
    private Long mallID;

    public Long getMallID() {
        return mallID;
    }

    public void setMallID(Long mallID) {
        this.mallID = mallID;
    }

    /**
     * 统计类型:
     * COUNT-用户购买次数统计,
     * PRESENT-转增金额统计[单位：分]
     * RECEIVE - 转增领取金额统计[单位：分]
     */
    @Field("Type")
    private String type;


    @Field("ActivityID")
    private Long activityID;

    /**
     * 统计目标ID(用户ID) (用户手机号)
     */
    @Field("TargetId")
    private Long targetId;

    @Field("TargetStr")
    private String targetStr;

    /**
     * 统计年份
     */
    @Field("StatYear")
    private Integer statYear;

    /**
     * 统计月份(店铺统计必填，用户统计可选)
     */
    @Field("StatMonth")
    private Integer statMonth;

    // 统计数据
    /**
     * 次数(用户统计)
     */
    @Field("Times")
    private int times;

    /**
     * 金额(转增统计)
     * 单位：分
     */
    @Field("Amount")
    private long amount;

    public Long getActivityID() {
        return activityID;
    }

    public void setActivityID(Long activityID) {
        this.activityID = activityID;
    }

    public String getType() {
        return type;
    }

    public void setType(String type) {
        this.type = type;
    }

    public Long getTargetId() {
        return targetId;
    }

    public void setTargetId(Long targetId) {
        this.targetId = targetId;
    }

    public String getTargetStr() {
        return targetStr;
    }

    public void setTargetStr(String targetStr) {
        this.targetStr = targetStr;
    }

    public Integer getStatYear() {
        return statYear;
    }

    public void setStatYear(Integer statYear) {
        this.statYear = statYear;
    }

    public Integer getStatMonth() {
        return statMonth;
    }

    public void setStatMonth(Integer statMonth) {
        this.statMonth = statMonth;
    }

    public int getTimes() {
        return times;
    }

    public void setTimes(int times) {
        this.times = times;
    }

    public long getAmount() {
        return amount;
    }

    public void setAmount(long amount) {
        this.amount = amount;
    }
}
