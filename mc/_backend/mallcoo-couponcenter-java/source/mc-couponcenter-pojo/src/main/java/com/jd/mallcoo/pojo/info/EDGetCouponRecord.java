package com.jd.mallcoo.pojo.info;

import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 每日领券记录（投放）
 */
@Document(collection = "EDGetCouponRecord")
public class EDGetCouponRecord {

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
     * 投放ID
     */
    @Field("PICMID")
    private long picmid;

    /**
     * 领取数量
     */
    @Field("Count")
    private int count;

    /**
     * 领取日期
     */
    @Field("GetTimeCount")
    private long getTimeCount;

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

    public long getPICMID() {
        return picmid;
    }

    public void setPICMID(long picmid) {
        this.picmid = picmid;
    }

    public int getCount() {
        return count;
    }

    public void setCount(int count) {
        this.count = count;
    }

    public long getGetTimeCount() {
        return getTimeCount;
    }

    public void setGetTimeCount(long getTimeCount) {
        this.getTimeCount = getTimeCount;
    }
}
