package com.jd.mallcoo.service.contract.dto.v1.openapi.param;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 券领取撤销检查 入参
 */
@ApiModel("券领取撤销检查 入参")
public class CancelByBusinessIDParam {

    /**
     * 商场ID【必填】
     */
    @ApiModelProperty(value = "商场ID【必填】", required = true)
    private long MallID;

    /**
     * 用户ID【必填】
     */
    @ApiModelProperty(value = "用户ID【必填】", required = true)
    private long UID;

    /**
     * 事务ID【必填】
     */
    @ApiModelProperty(value = "事务ID【必填】", required = true)
    private String BussinessID;

    /**
     * 变更渠道【必填】
     */
    @ApiModelProperty(value = "变更渠道【必填】（CouponChangeChannelV2枚举）", required = true)
    private int ChangeChannel;

    /**
     * 变更人ID【必填】
     */
    @ApiModelProperty(value = "变更人ID【必填】", required = true)
    private long ChangePeopleID;

    /**
     * 变更人【必填】
     */
    @ApiModelProperty(value = "变更人【必填】", required = true)
    private String ChangePeople;

    /**
     * 变更平台【必填】
     */
    @ApiModelProperty(value = "变更平台【必填】（CouponChangePlatformV2枚举）", required = true)
    private int ChangePlatform;

    /**
     * 是否必须全部成功（如果此字段等于true，则有一张券撤销失败则全部券都将撤销失败）【必填】
     * 默认是：true
     */
    @ApiModelProperty(value = "是否必须全部成功（如果此字段等于true，则有一张券撤销失败则全部券都将撤销失败）【必填】默认是：true", required = true)
    private boolean IsAllSuccess;

    /**
     * 构造函数
     */
    public CancelByBusinessIDParam() {
        this.IsAllSuccess = true;
    }

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long mallID) {
        MallID = mallID;
    }

    public long getUID() {
        return UID;
    }

    public void setUID(long UID) {
        this.UID = UID;
    }

    public String getBussinessID() {
        return BussinessID;
    }

    public void setBussinessID(String bussinessID) {
        BussinessID = bussinessID;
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

    public boolean getIsAllSuccess() {
        return IsAllSuccess;
    }

    public void setIsAllSuccess(boolean allSuccess) {
        IsAllSuccess = allSuccess;
    }
}
