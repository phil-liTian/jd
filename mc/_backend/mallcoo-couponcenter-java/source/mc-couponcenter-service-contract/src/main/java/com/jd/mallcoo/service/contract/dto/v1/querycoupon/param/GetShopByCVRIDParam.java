package com.jd.mallcoo.service.contract.dto.v1.querycoupon.param;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 根据券模板ID获取其对应商户以及业态基本信息 入参
 */
@ApiModel("根据券模板ID获取其对应商户以及业态基本信息 入参")
public class GetShopByCVRIDParam {
    @ApiModelProperty(value = "商场ID【选填】【传入后会在适用商场中匹配此商场并放到集合第一个】", required = false)
    private long MallID;

    @ApiModelProperty(value = "券模板ID【必填】", required = true)
    private long CVRID;

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long MallID) {
        this.MallID = MallID;
    }

    public long getCVRID() {
        return CVRID;
    }

    public void setCVRID(long CVRID) {
        this.CVRID = CVRID;
    }
}
