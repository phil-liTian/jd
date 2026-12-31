package com.jd.mallcoo.tuan.mp.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;

import java.util.Map;

@Schema(description = "订单商品信息DTO")
public class OrderGoodsInfoDto {

    @Schema(description = "主键")
    @JsonProperty("Id")
    private long id;

    @Schema(description = "订单Id")
    @JsonProperty("OrderItemId")
    private String orderItemId;

    @Schema(description = "用户Id")
    @JsonProperty("UserId")
    private long userId;

    @Schema(description = "团购Id")
    @JsonProperty("TuanId")
    private long tuanId;

    @Schema(description = "投放Id")
    @JsonProperty("CouponPutId")
    private long couponPutId;

    @Schema(description = "卡券Id")
    @JsonProperty("CouponId")
    private long couponId;

    @Schema(description = "卡券名称")
    @JsonProperty("CouponName")
    private String couponName;

    @Schema(description = "商场Id")
    @JsonProperty("MallId")
    private long mallId;

    @Schema(description = "扩展信息")
    @JsonProperty("Extended")
    private Map<String, Object> extended;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public String getOrderItemId() {
        return orderItemId;
    }

    public void setOrderItemId(String orderItemId) {
        this.orderItemId = orderItemId;
    }

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public long getTuanId() {
        return tuanId;
    }

    public void setTuanId(long tuanId) {
        this.tuanId = tuanId;
    }

    public long getCouponPutId() {
        return couponPutId;
    }

    public void setCouponPutId(long couponPutId) {
        this.couponPutId = couponPutId;
    }

    public long getCouponId() {
        return couponId;
    }

    public void setCouponId(long couponId) {
        this.couponId = couponId;
    }

    public String getCouponName() {
        return couponName;
    }

    public void setCouponName(String couponName) {
        this.couponName = couponName;
    }

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public Map<String, Object> getExtended() {
        return extended;
    }

    public void setExtended(Map<String, Object> extended) {
        this.extended = extended;
    }
}