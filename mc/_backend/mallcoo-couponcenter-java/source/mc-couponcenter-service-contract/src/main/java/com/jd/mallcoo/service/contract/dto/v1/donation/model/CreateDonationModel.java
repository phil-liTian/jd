package com.jd.mallcoo.service.contract.dto.v1.donation.model;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 创建券转赠 接口回参
 */
@ApiModel("创建券转赠 接口回参")
public class CreateDonationModel {

    @ApiModelProperty(value = "转赠标识", required = false)
    private String DonationNo;

    public String getDonationNo() {
        return DonationNo;
    }

    public void setDonationNo(String donationNo) {
        DonationNo = donationNo;
    }
}
