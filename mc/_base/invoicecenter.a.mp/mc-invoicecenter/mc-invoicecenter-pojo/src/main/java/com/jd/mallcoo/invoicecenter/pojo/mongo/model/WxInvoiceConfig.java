package com.jd.mallcoo.invoicecenter.pojo.mongo.model;

import org.springframework.data.mongodb.core.mapping.Field;

/**
 * @author : penghaiqing3
 * @date : 2023/7/26 15:38
 * @desc : 文件描述
 */
public class WxInvoiceConfig {
    /**
     * 微信公众平台ID
     */
    @Field("AppID")
    private String AppID;

    /**
     * 微信开票平台标识
     */
    @Field("S_pappid")
    private String S_pappid;

    /**
     * 是否设置商户联系方式
     */
    @Field("IsSetContract")
    private boolean IsSetContract;

    /**
     * 微信开票模板ID
     */
    @Field("WxInvoiceTemplateID")
    private String WxInvoiceTemplateID;

    public String getAppID() {
        return AppID;
    }

    public void setAppID(String appID) {
        AppID = appID;
    }

    public String getS_pappid() {
        return S_pappid;
    }

    public void setS_pappid(String s_pappid) {
        S_pappid = s_pappid;
    }

    public boolean isSetContract() {
        return IsSetContract;
    }

    public void setSetContract(boolean setContract) {
        IsSetContract = setContract;
    }

    public String getWxInvoiceTemplateID() {
        return WxInvoiceTemplateID;
    }

    public void setWxInvoiceTemplateID(String wxInvoiceTemplateID) {
        WxInvoiceTemplateID = wxInvoiceTemplateID;
    }
}
