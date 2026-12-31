package com.jd.mallcoo.service.inner.contract.v1.coupon.model;

import com.jd.mallcoo.service.inner.contract.v1.coupon.entity.InnerCouponInfo_CancelVerifi_Out;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import java.util.List;

/**
 * 券撤销核销 内部出参
 */
@ApiModel("券撤销核销 内部出参")
public class InnerCancelVerifiModel {

    @ApiModelProperty(value = "撤销券操作结果集合", required = false)
    private List<InnerCouponInfo_CancelVerifi_Out> CouponInfoList;

    public List<InnerCouponInfo_CancelVerifi_Out> getCouponInfoList() {
        return CouponInfoList;
    }

    public void setCouponInfoList(List<InnerCouponInfo_CancelVerifi_Out> CouponInfoList) {
        this.CouponInfoList = CouponInfoList;
    }
}
