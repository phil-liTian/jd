package com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.param;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

@ApiModel("券冻结/解冻 接口入参")
public class FreezeAndThawParam {

    @ApiModelProperty(value = "商场ID【必填】", required = true)
    private long MallID;

    @ApiModelProperty(value = "用户ID【选填（填则查询此用户下的，不填则不分用户）】", required = false)
    private long UserID;

    @ApiModelProperty(value = "事务ID【二者选其一】（发券时传入的事务ID[即：三级渠道ID]，一旦传入则代表当前事物下的券通通冻结或解冻，请谨慎操作）", required = false)
    private String BussinessID;

    @ApiModelProperty(value = "券ID【二者选其一】（此字段优先级最高，一旦有值则只使用此字段并且忽略【事物ID】字段，请谨慎操作）", required = false)
    private long CouponID;

    @ApiModelProperty(value = "是否冻结【必填】（true：冻结 false：解冻[恢复正常]）", required = true)
    private boolean IsFreeze;

    @ApiModelProperty(value = "变更渠道【必填】（CouponChangeChannelV2枚举）", required = true)
    private int ChangeChannel;

    @ApiModelProperty(value = "变更平台【必填】（CouponChangePlatformV2枚举）", required = true)
    private int ChangePlatform;

    @ApiModelProperty(value = "变更人ID【必填】（如果是系统操作这里填写【1】）", required = true)
    private long ChangePeopleID;

    @ApiModelProperty(value = "变更人【必填】（如果是系统操作这里填写【团购系统、券系统...】）", required = true)
    private String ChangePeople;

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long mallID) {
        MallID = mallID;
    }

    public long getUserID() {
        return UserID;
    }

    public void setUserID(long userID) {
        UserID = userID;
    }

    public String getBussinessID() {
        return BussinessID;
    }

    public void setBussinessID(String bussinessID) {
        BussinessID = bussinessID;
    }

    public long getCouponID() {
        return CouponID;
    }

    public void setCouponID(long couponID) {
        CouponID = couponID;
    }

    public boolean getIsFreeze() {
        return IsFreeze;
    }

    public void setIsFreeze(boolean isFreeze) {
        IsFreeze = isFreeze;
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
