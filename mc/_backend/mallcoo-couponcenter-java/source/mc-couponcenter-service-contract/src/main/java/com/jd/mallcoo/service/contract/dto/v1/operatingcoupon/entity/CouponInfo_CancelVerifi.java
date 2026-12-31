package com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.entity;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 券核销撤销（进行核销撤销的券的结果） 返回
 */
@ApiModel("券核销撤销（进行核销撤销的券的结果） 返回")
public class CouponInfo_CancelVerifi {

    @ApiModelProperty(value = "商场ID", required = false)
    private long MallID;

    @ApiModelProperty(value = "用户ID", required = false)
    private long UserID;

    @ApiModelProperty(value = "券码", required = false)
    private String VCode;

    @ApiModelProperty(value = "券ID", required = false)
    private long CVIID;

    @ApiModelProperty(value = "券模板ID", required = false)
    private long CVRID;

    @ApiModelProperty(value = "操作是否成功", required = false)
    private boolean IsSuccess;

    @ApiModelProperty(value = "类型（APIClientCode）", required = false)
    private int Code;

    @ApiModelProperty(value = "操作描述", required = false)
    private String Msg;

    @ApiModelProperty(value = "券平台类别(PlatformType枚举)", required = false)
    private int PlatformType;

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

    public String getVCode() {
        return VCode;
    }

    public void setVCode(String VCode) {
        this.VCode = VCode;
    }

    public long getCVIID() {
        return CVIID;
    }

    public void setCVIID(long CVIID) {
        this.CVIID = CVIID;
    }

    public long getCVRID() {
        return CVRID;
    }

    public void setCVRID(long CVRID) {
        this.CVRID = CVRID;
    }

    public boolean getIsSuccess() {
        return IsSuccess;
    }

    public void setIsSuccess(boolean IsSuccess) {
        this.IsSuccess = IsSuccess;
    }

    public int getCode() {
        return Code;
    }

    public void setCode(int Code) {
        this.Code = Code;
    }

    public String getMsg() {
        return Msg;
    }

    public void setMsg(String Msg) {
        this.Msg = Msg;
    }

    public int getPlatformType() {
        return PlatformType;
    }

    public void setPlatformType(int PlatformType) {
        this.PlatformType = PlatformType;
    }

    public CouponInfo_CancelVerifi() {
        this.Code = 1; // APIClientCode.Success
        this.Msg = "成功"; // Code.GetDesc()
    }
}
