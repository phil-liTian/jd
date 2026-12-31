package com.jd.mallcoo.settlement.pojo.othersystem;

import java.time.LocalDateTime;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 团购表
 */
@Document(collection = "TuanOffer")
public class TuanOffer {

    /**
     * 主键ID
     */
    @Id
    private long id;

    /**
     * 商场ID
     */
    @Field("MallId")
    private long mallId;

    /**
     * 有效开始时间
     */
    @Field("BeginTime")
    private LocalDateTime beginTime;

    /**
     * 有效结束时间
     */
    @Field("EndTime")
    private LocalDateTime endTime;

    /**
     * 团购价
     */
    @Field("Price")
    private double price;

    /**
     * 创建人
     */
    @Field("Creator")
    private String creator;

    /**
     * 记录创建人ID
     */
    @Field("CreateID")
    private long createID;

    /**
     * 记录创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    // Getters and Setters
    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public LocalDateTime getBeginTime() {
        return beginTime;
    }

    public void setBeginTime(LocalDateTime beginTime) {
        this.beginTime = beginTime;
    }

    public LocalDateTime getEndTime() {
        return endTime;
    }

    public void setEndTime(LocalDateTime endTime) {
        this.endTime = endTime;
    }

    public double getPrice() {
        return price;
    }

    public void setPrice(double price) {
        this.price = price;
    }

    public String getCreator() {
        return creator;
    }

    public void setCreator(String creator) {
        this.creator = creator;
    }

    public long getCreateID() {
        return this.createID;
    }

    public void setCreateID(long createID) {
        this.createID = createID;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }
}
