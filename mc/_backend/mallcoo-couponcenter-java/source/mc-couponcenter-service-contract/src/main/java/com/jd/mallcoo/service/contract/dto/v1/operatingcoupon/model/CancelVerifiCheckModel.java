package com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.model;

import java.util.List;

import com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.entity.CouponInfo_CancelVerifiCheck;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 撤销核销 出参
 * 注：需要判断CouponInfoList中的每一条卡券的Code来确认是否可以撤销核销
 */
@ApiModel("撤销核销 出参")
public class CancelVerifiCheckModel {

    @ApiModelProperty(value = "检查的卡券的返回结果集", required = false)
    private List<CouponInfo_CancelVerifiCheck> CouponInfoList;

    public List<CouponInfo_CancelVerifiCheck> getCouponInfoList() {
        return CouponInfoList;
    }

    public void setCouponInfoList(List<CouponInfo_CancelVerifiCheck> CouponInfoList) {
        this.CouponInfoList = CouponInfoList;
    }
}
