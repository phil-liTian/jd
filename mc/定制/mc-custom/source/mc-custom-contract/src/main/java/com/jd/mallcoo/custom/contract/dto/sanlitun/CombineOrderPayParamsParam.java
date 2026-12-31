package com.jd.mallcoo.custom.contract.dto.sanlitun;

import com.jd.mallcoo.custom.contract.base.ICustomValidate;

/**
 * @author jiangzhiwei15
 */
public class CombineOrderPayParamsParam implements ICustomValidate {
    /**
     * 支付单号（等同订单号）
     */
    private String orderNo ;
    /**
     * 支付渠道 1微信公众号，2支付宝，3微信开放平台
     */
    private Integer channel;
    /**
     * 小程序中的用户的openId
     */
    private String openId;
    /**
     * 通知页面地址
     */
    private String returnUrl;

    /**
     * 微信小程序appId，指定小程序appId完成支付动作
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

    @Override
    public String validate() {
        return null;
    }
}
