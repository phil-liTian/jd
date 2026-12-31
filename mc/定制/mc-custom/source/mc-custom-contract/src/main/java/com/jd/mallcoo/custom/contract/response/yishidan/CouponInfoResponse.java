package com.jd.mallcoo.custom.contract.response.yishidan;

import io.swagger.annotations.ApiModelProperty;
import java.util.List;

/**
 * 权益信息响应
 */
public class CouponInfoResponse {

    @ApiModelProperty(value = "可用权益数量")
    private Integer count;

    @ApiModelProperty(value = "权益详情集合")
    private List<CouponInfo> couponInfoList;

    public Integer getCount() {
        return count;
    }

    public void setCount(Integer count) {
        this.count = count;
    }

    public List<CouponInfo> getCouponInfoList() {
        return couponInfoList;
    }

    public void setCouponInfoList(List<CouponInfo> couponInfoList) {
        this.couponInfoList = couponInfoList;
    }
}