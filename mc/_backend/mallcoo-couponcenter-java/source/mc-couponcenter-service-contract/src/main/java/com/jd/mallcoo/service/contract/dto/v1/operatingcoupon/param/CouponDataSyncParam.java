package com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.param;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

@ApiModel("发券后数据同步接口")
public class CouponDataSyncParam {

    @ApiModelProperty(value = "券ID集合（券中心CardVoucherInfo.ID）", required = true)
    private List<Long> CouponIDList;

    public List<Long> getCouponIDList() {
        return CouponIDList;
    }

    public void setCouponIDList(List<Long> couponIDList) {
        CouponIDList = couponIDList;
    }
}
