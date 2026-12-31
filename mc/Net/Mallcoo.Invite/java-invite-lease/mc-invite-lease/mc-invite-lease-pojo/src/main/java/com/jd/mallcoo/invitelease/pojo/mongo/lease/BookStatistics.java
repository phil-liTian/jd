package com.jd.mallcoo.invitelease.pojo.mongo.lease;

import com.jd.mallcoo.invitelease.pojo.mongo.base.BaseStringEntity;
import org.springframework.data.mongodb.core.mapping.Field;
import org.springframework.data.mongodb.core.mapping.Document;

import java.time.LocalDateTime;

/**
 * 预约统计
 * @author mallcoo
 */
@Document(collection = "BookStatistics")
public class BookStatistics extends BaseStringEntity {

    /**
     * 物品ID
     */
    @Field("LID")
    private long lid;

    /**
     * MallID
     */
    @Field("MallID")
    private long mallId;

    /**
     * 用户ID
     */
    @Field("UID")
    private long uid;

    /**
     * 最后一次预约时间
     */
    @Field("BookTime")
    private LocalDateTime bookTime;

    /**
     * 预约数量
     */
    @Field("Count")
    private int count;

    // Getters and Setters

    public long getLid() {
        return lid;
    }

    public void setLid(long lid) {
        this.lid = lid;
    }

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public long getUid() {
        return uid;
    }

    public void setUid(long uid) {
        this.uid = uid;
    }

    public LocalDateTime getBookTime() {
        return bookTime;
    }

    public void setBookTime(LocalDateTime bookTime) {
        this.bookTime = bookTime;
    }

    public int getCount() {
        return count;
    }

    public void setCount(int count) {
        this.count = count;
    }
}
