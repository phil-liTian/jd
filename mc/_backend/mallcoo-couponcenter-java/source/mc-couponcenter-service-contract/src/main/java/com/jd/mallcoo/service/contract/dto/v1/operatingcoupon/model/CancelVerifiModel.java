package com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.model;

import java.util.List;

import com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.entity.CouponInfo_CancelVerifi;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 券撤销核销 出参
 */
@ApiModel("券撤销核销 出参")
public class CancelVerifiModel {

    @ApiModelProperty(value = "撤销券操作结果集合", required = false)
    private List<CouponInfo_CancelVerifi> CouponInfoList;

    public List<CouponInfo_CancelVerifi> getCouponInfoList() {
        return CouponInfoList;
    }

    public void setCouponInfoList(List<CouponInfo_CancelVerifi> CouponInfoList) {
        this.CouponInfoList = CouponInfoList;
    }
}
