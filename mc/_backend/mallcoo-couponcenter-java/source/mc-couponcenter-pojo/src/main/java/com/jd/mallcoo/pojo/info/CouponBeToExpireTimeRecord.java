package com.jd.mallcoo.pojo.info;

import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;
import java.time.LocalDateTime;

/**
 * 券即将过期时间记录表
 * 记录需要做即将过期推送的券
 */
@Document(collection = "CouponBeToExpireTimeRecord")
public class CouponBeToExpireTimeRecord {

    /**
     * 主键
     */
    @Id
    private String id;

    /**
     * 商场ID
     */
    @Field("MallID")
    private long mallID;

    /**
     * 用户ID
     */
    @Field("UserID")
    private long userID;

    /**
     * 券ID
     */
    @Field("CouponID")
    private long couponID;

    /**
     * 推送时间（应该要做推送的时间）
     */
    @Field("SendTime")
    private LocalDateTime sendTime;

    /**
     * 创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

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

    public long getUserID() {
        return this.userID;
    }

    public void setUserID(long userID) {
        this.userID = userID;
    }

    public long getCouponID() {
        return this.couponID;
    }

    public void setCouponID(long couponID) {
        this.couponID = couponID;
    }

    public LocalDateTime getSendTime() {
        return sendTime;
    }

    public void setSendTime(LocalDateTime sendTime) {
        this.sendTime = sendTime;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }
}
