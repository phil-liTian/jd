package com.jd.mallcoo.service.contract.dto.v2.operatingcoupon.entity;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 券 冻结/解冻 V2 Entity
 */
@ApiModel("券 冻结/解冻 V2 Entity")
public class FreezeAndThawV2_Out {

    @ApiModelProperty(value = "券ID", required = false)
    private long CouponID;

    @ApiModelProperty(value = "券名称", required = false)
    private String Name;

    @ApiModelProperty(value = "券码", required = false)
    private String VCode;

    @ApiModelProperty(value = "使用状态（单券状态）（UseCouponState 枚举类型）", required = false)
    private int UseState;

    @ApiModelProperty(value = "当前券操作结果（ClientCode.APIClientCode 枚举类型）", required = false)
    private int Code;

    @ApiModelProperty(value = "当前券操作结果描述", required = false)
    private String Message;

    @ApiModelProperty(value = "券平台类别（PlatformType 枚举类型）", required = false)
    private int PlatformType;

    public long getCouponID() {
        return CouponID;
    }

    public void setCouponID(long couponID) {
        CouponID = couponID;
    }

    public String getName() {
        return Name;
    }

    public void setName(String name) {
        Name = name;
    }

    public String getVCode() {
        return VCode;
    }

    public void setVCode(String vCode) {
        VCode = vCode;
    }

    public int getUseState() {
        return UseState;
    }

    public void setUseState(int useState) {
        UseState = useState;
    }

    public int getCode() {
        return Code;
    }

    public void setCode(int code) {
        Code = code;
    }

    public String getMessage() {
        return Message;
    }

    public void setMessage(String message) {
        Message = message;
    }

    public int getPlatformType() {
        return PlatformType;
    }

    public void setPlatformType(int platformType) {
        PlatformType = platformType;
    }
}
