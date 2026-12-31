package com.jd.mallcoo.custom.mp.contract.request.dlsdgc;

import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;

public class GiftCouponInfoListRequest extends BasePageRequest {

    @ApiModelProperty(value = "活动ID")
    private String id;

    @ApiModelProperty(value = "券名称")
    private String couponName;

    @ApiModelProperty(value = "礼品名称")
    private String giftName;


    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }

    public String getCouponName() {
        return couponName;
    }

    public void setCouponName(String couponName) {
        this.couponName = couponName;
    }

    public String getGiftName() {
        return giftName;
    }

    public void setGiftName(String giftName) {
        this.giftName = giftName;
    }
}
