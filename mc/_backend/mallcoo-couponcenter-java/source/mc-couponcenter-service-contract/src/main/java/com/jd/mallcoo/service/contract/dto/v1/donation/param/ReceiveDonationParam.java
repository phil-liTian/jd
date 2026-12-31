package com.jd.mallcoo.service.contract.dto.v1.donation.param;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 领取券转赠 接口入参
 */
@ApiModel("领取券转赠 接口入参")
public class ReceiveDonationParam {

    @ApiModelProperty(value = "商场ID【必填】", required = true)
    private long MallID;

    @ApiModelProperty(value = "领取用户ID【必填】", required = true)
    private long UserID;

    @ApiModelProperty(value = "转赠标识号【必填】", required = true)
    private String DonationNo;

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

    public String getDonationNo() {
        return DonationNo;
    }

    public void setDonationNo(String donationNo) {
        DonationNo = donationNo;
    }
}
