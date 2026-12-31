package com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.param;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 异步发券接口入参
 */
@ApiModel("异步发券接口入参")
public class SendCouponLineParam extends SendCouponParam {

    @ApiModelProperty(value = "异步发券结果通知完整url（会将异步发放结果通过此url通知过去，传入则通知到此处，不传入则通知到站点默认配置中）", required = false)
    private String SendResultInformUrl;

    public String getSendResultInformUrl() {
        return SendResultInformUrl;
    }

    public void setSendResultInformUrl(String sendResultInformUrl) {
        SendResultInformUrl = sendResultInformUrl;
    }
}
