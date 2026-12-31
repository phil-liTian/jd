package com.jd.mallcoo.service.contract.dto.v1.querycoupon.param;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 获取当前用户的指定一张卡券详细信息 入参
 */
@ApiModel("获取当前用户的指定一张卡券详细信息 入参")
public class GetCVIDetailByIDAndUserParam {
    @ApiModelProperty(value = "商场ID【必填】", required = true)
    private long MallID;

    @ApiModelProperty(value = "用户ID【必填】", required = true)
    private long UserID;

    @ApiModelProperty(value = "券ID【与 VCode 二选一】", required = false)
    private long CouponID;

    @ApiModelProperty(value = "券码【与 CouponID 二选一】", required = false)
    private String VCode;

    @ApiModelProperty(value = "数据类型（1|更早的数据）", required = true)
    private int DataType;

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long MallID) {
        this.MallID = MallID;
    }

    public long getUserID() {
        return UserID;
    }

    public void setUserID(long UserID) {
        this.UserID = UserID;
    }

    public long getCouponID() {
        return CouponID;
    }

    public void setCouponID(long CouponID) {
        this.CouponID = CouponID;
    }

    public String getVCode() {
        return VCode;
    }

    public void setVCode(String VCode) {
        this.VCode = VCode;
    }

    public int getDataType() {
        return DataType;
    }

    public void setDataType(int DataType) {
        this.DataType = DataType;
    }
}
