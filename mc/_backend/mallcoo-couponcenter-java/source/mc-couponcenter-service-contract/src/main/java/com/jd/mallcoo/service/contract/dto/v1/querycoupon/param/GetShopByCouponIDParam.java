package com.jd.mallcoo.service.contract.dto.v1.querycoupon.param;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 根据券ID获取其对应商户以及业态基本信息 入参
 */
@ApiModel("根据券ID获取其对应商户以及业态基本信息 入参")
public class GetShopByCouponIDParam {
    @ApiModelProperty(value = "商场ID【选填】【传入后会在适用商场中匹配此商场并放到集合第一个】", required = false)
    private long MallID;

    @ApiModelProperty(value = "券ID【必填】", required = true)
    private long CouponID;

    @ApiModelProperty(value = "数据类型（1|更早的数据）", required = true)
    private int DataType;

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long MallID) {
        this.MallID = MallID;
    }

    public long getCouponID() {
        return CouponID;
    }

    public void setCouponID(long CouponID) {
        this.CouponID = CouponID;
    }

    public int getDataType() {
        return DataType;
    }

    public void setDataType(int DataType) {
        this.DataType = DataType;
    }
}
