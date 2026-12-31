package com.jd.mallcoo.service.contract.dto.v1.openapi.param;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 券冻结/解冻 入参
 */
@ApiModel("券冻结/解冻 入参")
public class FreezeAndThawParam {

    /**
     * 商场ID【必填】
     */
    @ApiModelProperty(value = "商场ID【必填】", required = true)
    private long MallID;

    /**
     * 用户ID【必填】
     */
    @ApiModelProperty(value = "用户ID【必填】", required = true)
    private long UserID;

    /**
     * 事务ID【必填】（发券时传入的事务ID[即：三级渠道ID]，一旦传入则代表当前事物下的券通通冻结或解冻，请谨慎操作）
     */
    @ApiModelProperty(value = "事务ID【必填】（发券时传入的事务ID[即：三级渠道ID]，一旦传入则代表当前事物下的券通通冻结或解冻，请谨慎操作）", required = true)
    private String BussinessID;

    /**
     * 是否冻结【必填】（true：冻结 false：解冻[恢复正常]）
     */
    @ApiModelProperty(value = "是否冻结【必填】（true：冻结 false：解冻[恢复正常]）", required = true)
    private boolean IsFreeze;

    /**
     * 变更渠道【必填】
     */
    @ApiModelProperty(value = "变更渠道【必填】（CouponChangeChannelV2枚举）", required = true)
    private int ChangeChannel;

    /**
     * 变更平台【必填】
     */
    @ApiModelProperty(value = "变更平台【必填】（CouponChangePlatformV2枚举）", required = true)
    private int ChangePlatform;

    /**
     * 变更人ID【必填】（如果是系统操作这里填写【1】）
     */
    @ApiModelProperty(value = "变更人ID【必填】（如果是系统操作这里填写【1】）", required = true)
    private long ChangePeopleID;

    /**
     * 变更人【必填】（如果是系统操作这里填写【团购系统、券系统...】）
     */
    @ApiModelProperty(value = "变更人【必填】（如果是系统操作这里填写【团购系统、券系统...】）", required = true)
    private String ChangePeople;

    /**
     * 是否必须全部成功（如果此字段等于true，有一张不能冻结，则全部不会冻结）【必填】
     */
    @ApiModelProperty(value = "是否必须全部成功（如果此字段等于true，有一张不能冻结，则全部不会冻结）【必填】", required = true)
    private boolean IsAllSuccess;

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

    public boolean isFreeze() {
        return IsFreeze;
    }

    public void setFreeze(boolean freeze) {
        IsFreeze = freeze;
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

    public boolean getIsAllSuccess() {
        return IsAllSuccess;
    }

    public void setIsAllSuccess(boolean allSuccess) {
        IsAllSuccess = allSuccess;
    }
}
