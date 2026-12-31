package com.jd.mallcoo.invoicecenter.pojo.mongo.model;

/**
 * @author : penghaiqing3
 * @date : 2023/7/27 14:44
 * @desc : 文件描述
 */
public class WeChatCardDetail {

    /**
     * 微信平台生成的发票ID
     */
    private String WxInvoiceID;

    /**
     * 微信平台生成的发票code
     */
    private String WxInvoiceCode;

    /**
     * 用户的OpenID
     */
    private String OpenID ;

    public String getWxInvoiceID() {
        return WxInvoiceID;
    }

    public void setWxInvoiceID(String wxInvoiceID) {
        WxInvoiceID = wxInvoiceID;
    }

    public String getWxInvoiceCode() {
        return WxInvoiceCode;
    }

    public void setWxInvoiceCode(String wxInvoiceCode) {
        WxInvoiceCode = wxInvoiceCode;
    }

    public String getOpenID() {
        return OpenID;
    }

    public void setOpenID(String openID) {
        OpenID = openID;
    }
}
