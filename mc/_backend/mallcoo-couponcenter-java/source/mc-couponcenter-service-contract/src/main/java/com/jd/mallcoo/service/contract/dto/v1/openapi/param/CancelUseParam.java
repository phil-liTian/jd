package com.jd.mallcoo.service.contract.dto.v1.openapi.param;

import com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.param.CouponInfo_CancelVerifiParam;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import java.util.List;
import java.util.ArrayList;

/**
 * [撤销核销接口]参数
 */
@ApiModel("[撤销核销接口]参数")
public class CancelUseParam {

    /**
     * 待撤销券集合[必填]
     */
    @ApiModelProperty(value = "待撤销券集合[必填]", required = true)
    private List<CouponInfo_CancelVerifiParam> CouponInfoList;

    /**
     * 是否使用配置信息(内部部分接口需要撤销核销，不应用商场配置)默认false 不使用商场配置
     */
    @ApiModelProperty(value = "是否使用配置信息(内部部分接口需要撤销核销，不应用商场配置)默认false 不使用商场配置", required = false)
    private boolean IsAllowCouponConfig;

    /**
     * 变更人ID[必填]
     */
    @ApiModelProperty(value = "变更人ID[必填]", required = true)
    private long ChangePeopleID;

    /**
     * 变更人[必填]
     */
    @ApiModelProperty(value = "变更人[必填]", required = true)
    private String ChangePeople;

    /**
     * 变更平台[必填]
     */
    @ApiModelProperty(value = "变更平台[必填]（CouponChangePlatformV2枚举）", required = true)
    private int ChangePlatform;

    /**
     * 默认构造函数
     */
    public CancelUseParam() {
        this.CouponInfoList = new ArrayList<>();
        this.IsAllowCouponConfig = false;
    }

    public List<CouponInfo_CancelVerifiParam> getCouponInfoList() {
        return CouponInfoList;
    }

    public void setCouponInfoList(List<CouponInfo_CancelVerifiParam> couponInfoList) {
        CouponInfoList = couponInfoList;
    }

    public boolean getIsAllowCouponConfig() {
        return IsAllowCouponConfig;
    }

    public void setIsAllowCouponConfig(boolean allowCouponConfig) {
        IsAllowCouponConfig = allowCouponConfig;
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
