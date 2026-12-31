package com.jd.mallcoo.tuan.pojo.mongo;

import com.jd.mallcoo.tuan.pojo.mongo.base.NoIncBaseEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 卡券过期记录
 */
@Document(collection = "CouponExpired")
public class CouponExpired extends NoIncBaseEntity {

    /**
     * 订单号
     */
    @Field("OrderItemId")
    private String orderItemId;

    /**
     * 卡券ID
     */
    @Field("CouponId")
    private Long couponId;

    /**
     * 卡券过期时间
     */
    @Field("ExpiredTime")
    private LocalDateTime expiredTime;

    public String getOrderItemId() {
        return orderItemId;
    }

    public void setOrderItemId(String orderItemId) {
        this.orderItemId = orderItemId;
    }

    public Long getCouponId() {
        return couponId;
    }

    public void setCouponId(Long couponId) {
        this.couponId = couponId;
    }

    public LocalDateTime getExpiredTime() {
        return expiredTime;
    }

    public void setExpiredTime(LocalDateTime expiredTime) {
        this.expiredTime = expiredTime;
    }
}
