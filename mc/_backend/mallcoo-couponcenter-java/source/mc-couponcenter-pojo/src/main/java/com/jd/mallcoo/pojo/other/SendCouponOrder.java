package com.jd.mallcoo.pojo.other;

import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;
import java.time.LocalDateTime;

/**
 * 发券接口订单表
 */
@Document(collection = "SendCouponOrder")
public class SendCouponOrder {

    /**
     * 主键（由调用方动态拼接而成，天生支持并发）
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
     * 追踪ID【四级渠道ID】
     */
    @Field("TraceID")
    private String traceID;

    /**
     * 关联ID
     */
    @Field("RefID")
    private String refID;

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

    public String getTraceID() {
        return this.traceID;
    }

    public void setTraceID(String traceID) {
        this.traceID = traceID;
    }

    public String getRefID() {
        return this.refID;
    }

    public void setRefID(String refID) {
        this.refID = refID;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }
}
