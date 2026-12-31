package com.jd.mallcoo.custom.core.client.paycenter.dto;

import lombok.Data;

/**
 * @author jiangzhiwei15
 */
public class CombineOrderPayParamsRequest {
    /**
     * 支付单号（等同订单号）
     */
    private String orderNo ;
    /**
     * 支付渠道 1微信公众号，2支付宝，3微信开放平台
     */
    private Integer channel;
    /**
     * 支付发起者在公众号下openid,如果是小程序支付，则传code
     */
    private String openId;
    /**
     * 通知页面地址
     */
    private String returnUrl;

    /**
     * 微信小程序appid，指定小程序appid完成支付动作
     */
    private String liteAppId ;

    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
    }

    public Integer getChannel() {
        return channel;
    }

    public void setChannel(Integer channel) {
        this.channel = channel;
    }

    public String getOpenId() {
        return openId;
    }

    public void setOpenId(String openId) {
        this.openId = openId;
    }

    public String getReturnUrl() {
        return returnUrl;
    }

    public void setReturnUrl(String returnUrl) {
        this.returnUrl = returnUrl;
    }

    public String getLiteAppId() {
        return liteAppId;
    }

    public void setLiteAppId(String liteAppId) {
        this.liteAppId = liteAppId;
    }
}
