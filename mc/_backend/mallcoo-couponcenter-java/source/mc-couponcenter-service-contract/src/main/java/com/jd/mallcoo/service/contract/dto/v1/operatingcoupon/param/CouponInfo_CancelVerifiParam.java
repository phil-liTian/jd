package com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.param;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.util.ArrayList;
import java.util.List;

@ApiModel("要核销的券信息【参数】")
public class CouponInfo_CancelVerifiParam {

    @ApiModelProperty(value = "商场ID【必填】", required = true)
    private long MallID;

    @ApiModelProperty(value = "商家(商家帐号登录时传入)", required = true)
    private long ShopID;

    @ApiModelProperty(value = "用户ID（撤销核销必传，撤销核销check接口可以不传）", required = false)
    private long UserID;

    @ApiModelProperty(value = "券码【必填】", required = true)
    private String VCode;

    @ApiModelProperty(value = "撤销原因类型（撤销核销check接口可以不传）（CancelType枚举）", required = false)
    private List<Integer> CancelTypeList;

    @ApiModelProperty(value = "撤销核销原因描述（撤销核销check接口可以不传）", required = false)
    private String CancelDesc;

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long mallID) {
        MallID = mallID;
    }

    public long getShopID() {
        return ShopID;
    }

    public void setShopID(long shopID) {
        ShopID = shopID;
    }

    public long getUserID() {
        return UserID;
    }

    public void setUserID(long userID) {
        UserID = userID;
    }

    public String getVCode() {
        return VCode;
    }

    public void setVCode(String vCode) {
        VCode = vCode;
    }

    public List<Integer> getCancelTypeList() {
        return CancelTypeList;
    }

    public void setCancelTypeList(List<Integer> cancelTypeList) {
        CancelTypeList = cancelTypeList;
    }

    public String getCancelDesc() {
        return CancelDesc;
    }

    public void setCancelDesc(String cancelDesc) {
        CancelDesc = cancelDesc;
    }

    public CouponInfo_CancelVerifiParam() {
        CancelTypeList = new ArrayList<>();
    }
}
