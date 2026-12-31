package com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.param;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

@ApiModel("券领取撤销（券作废） 接口入参")
public class CancelByVCodesParam {

    @ApiModelProperty(value = "商场ID【必填】", required = true)
    private long MallID;

    @ApiModelProperty(value = "选填（填则查询此用户下的，不填则不分用户）", required = false)
    private long UID;

    @ApiModelProperty(value = "券码集合【必填】", required = true)
    private List<String> VCodes;

    @ApiModelProperty(value = "变更渠道【必填】（CouponChangeChannelV2枚举）", required = true)
    private int ChangeChannel;

    @ApiModelProperty(value = "变更人ID【必填】", required = true)
    private long ChangePeopleID;

    @ApiModelProperty(value = "变更人【必填】", required = true)
    private String ChangePeople;

    @ApiModelProperty(value = "变更平台【必填】（CouponChangePlatformV2枚举）", required = true)
    private int ChangePlatform;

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

    public List<String> getVCodes() {
        return VCodes;
    }

    public void setVCodes(List<String> VCodes) {
        this.VCodes = VCodes;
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
