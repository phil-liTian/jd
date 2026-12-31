package com.jd.mallcoo.service.contract.dto.v1.openapi.model;

import com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.entity.CouponInfo_CancelVerifi;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import java.util.List;
import java.util.ArrayList;

/**
 * [撤销核销接口]返回结果
 */
@ApiModel("[撤销核销接口]返回结果")
public class CancelUseModel {

    @ApiModelProperty(value = "撤销券操作结果集合", required = false)
    private List<CouponInfo_CancelVerifi> CouponInfoList;

    public CancelUseModel() {
        CouponInfoList = new ArrayList<>();
    }

    public List<CouponInfo_CancelVerifi> getCouponInfoList() {
        return CouponInfoList;
    }

    public void setCouponInfoList(List<CouponInfo_CancelVerifi> couponInfoList) {
        CouponInfoList = couponInfoList;
    }
}
