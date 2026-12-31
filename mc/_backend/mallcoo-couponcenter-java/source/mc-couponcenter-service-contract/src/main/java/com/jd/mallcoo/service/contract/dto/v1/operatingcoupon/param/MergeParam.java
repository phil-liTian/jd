package com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.param;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * [券合并接口]参数
 */
@ApiModel("[券合并接口]参数")
public class MergeParam {

    @ApiModelProperty(value = "商场ID【必传】", required = true)
    private long MallID;

    @ApiModelProperty(value = "旧用户ID【必传】", required = true)
    private long OldUserID;

    @ApiModelProperty(value = "新用户ID【必传】", required = true)
    private long NewUserID;

    @ApiModelProperty(value = "旧用户关联ID【微信OpenID、支付宝OpenID、……】【微信、支付宝 等建议传入】", required = false)
    private String OldUserRefID;

    @ApiModelProperty(value = "新用户关联ID【微信OpenID、支付宝OpenID、……】【微信、支付宝 等建议传入】", required = false)
    private String NewUserRefID;

    @ApiModelProperty(value = "姓名【选填】", required = false)
    private String UserName;

    @ApiModelProperty(value = "昵称【必传】", required = true)
    private String NickName;

    @ApiModelProperty(value = "卡号【选填】", required = false)
    private String CardNo;

    @ApiModelProperty(value = "手机号【必传】", required = true)
    private String Mobile;

    @ApiModelProperty(value = "变更渠道【必传】（CouponChangeChannelV2枚举）", required = true)
    private int ChangeChannel;

    @ApiModelProperty(value = "变更平台【必传】（CouponChangePlatformV2枚举）", required = true)
    private int ChangePlatform;

    @ApiModelProperty(value = "变更人ID【选填】", required = false)
    private long ChangePeopleID;

    @ApiModelProperty(value = "变更人【选填】", required = false)
    private String ChangePeople;

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long mallID) {
        MallID = mallID;
    }

    public long getOldUserID() {
        return OldUserID;
    }

    public void setOldUserID(long oldUserID) {
        OldUserID = oldUserID;
    }

    public long getNewUserID() {
        return NewUserID;
    }

    public void setNewUserID(long newUserID) {
        NewUserID = newUserID;
    }

    public String getOldUserRefID() {
        return OldUserRefID;
    }

    public void setOldUserRefID(String oldUserRefID) {
        OldUserRefID = oldUserRefID;
    }

    public String getNewUserRefID() {
        return NewUserRefID;
    }

    public void setNewUserRefID(String newUserRefID) {
        NewUserRefID = newUserRefID;
    }

    public String getUserName() {
        return UserName;
    }

    public void setUserName(String userName) {
        UserName = userName;
    }

    public String getNickName() {
        return NickName;
    }

    public void setNickName(String nickName) {
        NickName = nickName;
    }

    public String getCardNo() {
        return CardNo;
    }

    public void setCardNo(String cardNo) {
        CardNo = cardNo;
    }

    public String getMobile() {
        return Mobile;
    }

    public void setMobile(String mobile) {
        Mobile = mobile;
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
}
