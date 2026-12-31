package com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.param;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

@ApiModel("券撤销核销 入参")
public class CancelVerifiParam {

    @ApiModelProperty(value = "待撤销券集合[必填]", required = true)
    private List<CouponInfo_CancelVerifiParam> CouponInfoList;

    @ApiModelProperty(value = "是否使用配置信息(内部部分接口需要撤销核销，不应用商场配置)默认false 不使用商场配置", required = false)
    private boolean IsAllowCouponConfig;

    @ApiModelProperty(value = "变更渠道[必填]（CouponChangeChannelV2枚举）", required = true)
    private int ChangeChannel;

    @ApiModelProperty(value = "变更人ID[必填]", required = true)
    private long ChangePeopleID;

    @ApiModelProperty(value = "变更人[必填]", required = true)
    private String ChangePeople;

    @ApiModelProperty(value = "变更平台[必填]（CouponChangePlatformV2枚举）", required = true)
    private int ChangePlatform;

    public List<CouponInfo_CancelVerifiParam> getCouponInfoList() {
        return CouponInfoList;
    }

    public void setCouponInfoList(List<CouponInfo_CancelVerifiParam> couponInfoList) {
        CouponInfoList = couponInfoList;
    }

    public boolean getIsAllowCouponConfig() {
        return IsAllowCouponConfig;
    }

    public void setIsAllowCouponConfig(boolean isAllowCouponConfig) {
        IsAllowCouponConfig = isAllowCouponConfig;
    }

    public int getChangeChannel() {
        return ChangeChannel;
    }

    public void setChangeChannel(int changeChannel) {
        ChangeChannel = changeChannel;
    }

    public long getChangePeopleID() {
        return ChangePeopleID;
    }

    public void setChangePeopleID(long changePeopleID) {
        ChangePeopleID = changePeopleID;
    }

    public String getChangePeople() {
        return ChangePeople;
    }

    public void setChangePeople(String changePeople) {
        ChangePeople = changePeople;
    }

    public int getChangePlatform() {
        return ChangePlatform;
    }

    public void setChangePlatform(int changePlatform) {
        ChangePlatform = changePlatform;
    }
}
