package com.jd.mallcoo.service.contract.dto.v1.donation.param;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 获取指定转赠信息 接口入参
 */
@ApiModel("获取指定转赠信息 接口入参")
public class GetDonationInfoByNoParam {

    @ApiModelProperty(value = "商场ID", required = false)
    private long MallID;

    @ApiModelProperty(value = "转赠标识号", required = false)
    private String DonationNo;

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long mallID) {
        MallID = mallID;
    }

    public String getDonationNo() {
        return DonationNo;
    }

    public void setDonationNo(String donationNo) {
        DonationNo = donationNo;
    }
}
