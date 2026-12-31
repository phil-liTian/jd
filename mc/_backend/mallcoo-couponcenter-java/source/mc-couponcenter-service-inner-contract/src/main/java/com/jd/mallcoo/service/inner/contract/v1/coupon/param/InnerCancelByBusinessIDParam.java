package com.jd.mallcoo.service.inner.contract.v1.coupon.param;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import java.util.List;

/**
 * 券作废 内部入参
 */
@ApiModel("券作废 内部入参")
public class InnerCancelByBusinessIDParam {

    @ApiModelProperty(value = "商场ID【必填】", required = true)
    private long MallID;

    @ApiModelProperty(value = "用户ID【选填（填则查询此用户下的，不填则不分用户）】", required = false)
    private long UID;

    @ApiModelProperty(value = "事务ID【必填】【单个BusinessID查询时传入】", required = true)
    private String BussinessID;

    @ApiModelProperty(value = "事务ID【必填】【多个BusinessID查询时传入】", required = true)
    private List<String> BussinessIDs;

    @ApiModelProperty(value = "券码", required = false)
    private List<String> VCodes;

    @ApiModelProperty(value = "变更渠道【必填】", required = true)
    private int ChangeChannel; // Enum: CouponChangeChannelV2

    @ApiModelProperty(value = "变更人ID【必填】", required = true)
    private long ChangePeopleID;

    @ApiModelProperty(value = "变更人【必填】", required = true)
    private String ChangePeople;

    @ApiModelProperty(value = "变更平台【必填】", required = true)
    private int ChangePlatform; // Enum: CouponChangePlatformV2

    @ApiModelProperty(value = "是否必须全部成功（如果此字段等于true，则有一张券撤销失败则全部券都将撤销失败）【必填】", required = true)
    private boolean IsAllSuccess;

    /**
     * 构造函数
     */
    public InnerCancelByBusinessIDParam() {
        IsAllSuccess = true;
    }

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long MallID) {
        this.MallID = MallID;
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

    public void setBussinessID(String BussinessID) {
        this.BussinessID = BussinessID;
    }

    public List<String> getBussinessIDs() {
        return BussinessIDs;
    }

    public void setBussinessIDs(List<String> BussinessIDs) {
        this.BussinessIDs = BussinessIDs;
    }

    public List<String> getVCodes() {
        return VCodes;
    }

    public void setVCodes(List<String> VCodes) {
        this.VCodes = VCodes;
    }

    public int getChangeChannel() {
        return ChangeChannel;
    }

    public void setChangeChannel(int ChangeChannel) {
        this.ChangeChannel = ChangeChannel;
    }

    public long getChangePeopleID() {
        return ChangePeopleID;
    }

    public void setChangePeopleID(long ChangePeopleID) {
        this.ChangePeopleID = ChangePeopleID;
    }

    public String getChangePeople() {
        return ChangePeople;
    }

    public void setChangePeople(String ChangePeople) {
        this.ChangePeople = ChangePeople;
    }

    public int getChangePlatform() {
        return ChangePlatform;
    }

    public void setChangePlatform(int ChangePlatform) {
        this.ChangePlatform = ChangePlatform;
    }

    public boolean getIsAllSuccess() {
        return IsAllSuccess;
    }

    public void setIsAllSuccess(boolean IsAllSuccess) {
        this.IsAllSuccess = IsAllSuccess;
    }
}
