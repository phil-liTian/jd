package com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.param;

import com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.entity.SendCoupon_UserInfo;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.util.ArrayList;
import java.util.List;

/**
 * 多券领取接口[参数]
 */
@ApiModel("多券领取接口[参数]")
public class SendCouponParam {

    @ApiModelProperty(value = "用户信息集合【必填】", required = true)
    private List<SendCoupon_UserInfo> UserList;

    @ApiModelProperty(value = "集团ID【集团业务发券必填，否则请勿填写】", required = false)
    private long GroupID;

    @ApiModelProperty(value = "商场ID【必填】", required = true)
    private long MallID;

    @ApiModelProperty(value = "是否必须全部成功（如果此字段等于true，则有一张券发送失败则全部券都将发送失败）【必填】", required = true)
    private boolean IsAllSuccess;

    @ApiModelProperty(value = "领取平台类型【必填】（CouponChangePlatformV2枚举）", required = true)
    private int ChangePlatform;

    @ApiModelProperty(value = "操作渠道【必填】（CouponChangeChannelV2枚举）", required = true)
    private int ChangeChannel;

    @ApiModelProperty(value = "领取状态【必填】（ReceiveState枚举）", required = true)
    private int ReceiveState;

    @ApiModelProperty(value = "发券人ID【选填】", required = false)
    private long ChangePeopleID;

    @ApiModelProperty(value = "发券人【选填】", required = false)
    private String ChangePeople;

    @ApiModelProperty(value = "发券商户ID（主动发券请务必照实填写（没有为0），用户手动领取请无视） 猫管家发券、后台发券、盒子发券、……", required = false)
    private long SendShopID;

    @ApiModelProperty(value = "发券方（主动发券请务必照实填写，用户手动领取请无视） 猫管家发券、后台发券、盒子发券（OperationMethod枚举）", required = false)
    private int SendType;

    public List<SendCoupon_UserInfo> getUserList() {
        return UserList;
    }

    public void setUserList(List<SendCoupon_UserInfo> userList) {
        UserList = userList;
    }

    public long getGroupID() {
        return GroupID;
    }

    public void setGroupID(long groupID) {
        GroupID = groupID;
    }

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long mallID) {
        MallID = mallID;
    }

    public boolean getIsAllSuccess() {
        return IsAllSuccess;
    }

    public void setIsAllSuccess(boolean isAllSuccess) {
        IsAllSuccess = isAllSuccess;
    }

    public int getChangePlatform() {
        return ChangePlatform;
    }

    public void setChangePlatform(int changePlatform) {
        ChangePlatform = changePlatform;
    }

    public int getChangeChannel() {
        return ChangeChannel;
    }

    public void setChangeChannel(int changeChannel) {
        ChangeChannel = changeChannel;
    }

    public int getReceiveState() {
        return ReceiveState;
    }

    public void setReceiveState(int receiveState) {
        ReceiveState = receiveState;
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

    public long getSendShopID() {
        return SendShopID;
    }

    public void setSendShopID(long sendShopID) {
        SendShopID = sendShopID;
    }

    public int getSendType() {
        return SendType;
    }

    public void setSendType(int sendType) {
        SendType = sendType;
    }

    public SendCouponParam() {
        UserList = new ArrayList<>();
        ReceiveState = 1; // ReceiveState.Receive
        SendShopID = 0;
        SendType = 0; // OperationMethod.None
    }
}
