package com.jd.mallcoo.custom.mp.contract.request.tianhuan.nationalCoupon;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;

/**
 * @author liuxiaoqing45
 * @date 2025/9/8
 */
public class ImportRecordPageListRequest extends BasePageRequest {
    /**
     * 券码
     */
    @JsonProperty("CouponNo")
    private String couponNo;

    /**
     * 券码
     */
    @JsonProperty("CouponId")
    private String couponId;
    /**
     * 流水号
     */
    @JsonProperty("SerialNo")
    private String serialNo;

    public String getCouponNo() {
        return couponNo;
    }

    public void setCouponNo(String couponNo) {
        this.couponNo = couponNo;
    }

    public String getCouponId() {
        return couponId;
    }

    public void setCouponId(String couponId) {
        this.couponId = couponId;
    }

    public String getSerialNo() {
        return serialNo;
    }

    public void setSerialNo(String serialNo) {
        this.serialNo = serialNo;
    }
}
