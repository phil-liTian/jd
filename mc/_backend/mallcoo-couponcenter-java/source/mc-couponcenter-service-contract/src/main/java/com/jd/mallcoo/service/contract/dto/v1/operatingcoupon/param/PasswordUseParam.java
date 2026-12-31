package com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.param;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 口令核销接口 入参
 */
@ApiModel("口令核销接口 入参")
public class PasswordUseParam {

    @ApiModelProperty(value = "商场ID【必填】", required = true)
    private long MallID;

    @ApiModelProperty(value = "商场名称【必填】", required = true)
    private String MallName;

    @ApiModelProperty(value = "核销口令【必填】", required = true)
    private String Password;

    @ApiModelProperty(value = "用户ID【必填】", required = true)
    private long UserID;

    @ApiModelProperty(value = "用户关联平台ID（比如微信券传微信OpenID、支付宝券传支付宝OpenID）【建议填写】", required = false)
    private String UserRefID;

    @ApiModelProperty(value = "券码【必填】", required = true)
    private String VCode;

    @ApiModelProperty(value = "变更渠道【必填】（CouponChangeChannelV2枚举）", required = true)
    private int ChangeChannel;

    @ApiModelProperty(value = "变更平台【必填】（CouponChangePlatformV2枚举）", required = true)
    private int ChangePlatform;

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long mallID) {
        MallID = mallID;
    }

    public String getMallName() {
        return MallName;
    }

    public void setMallName(String mallName) {
        MallName = mallName;
    }

    public String getPassword() {
        return Password;
    }

    public void setPassword(String password) {
        Password = password;
    }

    public long getUserID() {
        return UserID;
    }

    public void setUserID(long userID) {
        UserID = userID;
    }

    public String getUserRefID() {
        return UserRefID;
    }

    public void setUserRefID(String userRefID) {
        UserRefID = userRefID;
    }

    public String getVCode() {
        return VCode;
    }

    public void setVCode(String vCode) {
        VCode = vCode;
    }

    public int getChangeChannel() {
        return ChangeChannel;
    }

    public void setChangeChannel(int changeChannel) {
        ChangeChannel = changeChannel;
    }

    public int getChangePlatform() {
        return ChangePlatform;
    }

    public void setChangePlatform(int changePlatform) {
        ChangePlatform = changePlatform;
    }
}
