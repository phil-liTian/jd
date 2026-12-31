package com.jd.paas.custom.service.core.client.coupon.dto;


public class UseCouponInputModel {

    public UseCouponInputModel(){}

    public UseCouponInputModel(String vcode){
        VCode = vcode;
    }

    //
    // 摘要:
    //     券码【必填】
    public String VCode;
}
