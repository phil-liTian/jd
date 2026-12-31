package com.jd.mallcoo.cardvoucher.client.coupon.dto.response;

import java.io.Serializable;

/**
 * 创建券转赠 接口回参
 */
public class CreateDonationResponse implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 转赠标识
     */
    private String DonationNo;

    public String getDonationNo() {
        return DonationNo;
    }

    public void setDonationNo(String donationNo) {
        DonationNo = donationNo;
    }
}
