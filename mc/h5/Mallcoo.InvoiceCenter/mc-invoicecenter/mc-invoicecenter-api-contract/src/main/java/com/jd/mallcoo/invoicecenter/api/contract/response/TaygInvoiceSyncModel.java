package com.jd.mallcoo.invoicecenter.api.contract.response;

import com.fasterxml.jackson.annotation.JsonRawValue;
import com.fasterxml.jackson.dataformat.xml.annotation.JacksonXmlProperty;
import com.fasterxml.jackson.dataformat.xml.annotation.JacksonXmlRootElement;

/**
 * @author : penghaiqing3
 * @date : 2023/10/19 12:02
 * @desc : 天安云谷推送发票
 */
@JacksonXmlRootElement(localName = "request")
public class TaygInvoiceSyncModel {
    @JsonRawValue
    @JacksonXmlProperty(localName = "version")
    private String version;

    @JsonRawValue
    @JacksonXmlProperty(localName = "shopno")
    private String shopNo;

    @JsonRawValue
    @JacksonXmlProperty(localName = "orderno")
    private String orderNo;

    @JsonRawValue
    @JacksonXmlProperty(localName = "posno")
    private String posNo;

    @JsonRawValue
    @JacksonXmlProperty(localName = "amt")
    private String amt;

    @JsonRawValue
    @JacksonXmlProperty(localName = "orderdate")
    private String orderDate;

    @JsonRawValue
    @JacksonXmlProperty(localName = "fptaccount")
    private String fptAccount;

    @JsonRawValue
    @JacksonXmlProperty(localName = "openid")
    private String openId;

    @JsonRawValue
    @JacksonXmlProperty(localName = "phone")
    private String phone;

    @JsonRawValue
    @JacksonXmlProperty(localName = "email")
    private String email;

    @JsonRawValue
    @JacksonXmlProperty(localName = "project")
    private String project;

    @JsonRawValue
    @JacksonXmlProperty(localName = "head")
    private String head;

    @JsonRawValue
    @JacksonXmlProperty(localName = "nsrsbh")
    private String nsrsbh;

    @JsonRawValue
    @JacksonXmlProperty(localName = "sign")
    private String sign;

    @JsonRawValue
    @JacksonXmlProperty(localName = "gmf_nsrsbh")
    private String gmfNsrsbh;

    @JsonRawValue
    @JacksonXmlProperty(localName = "gmf_yhzh")
    private String gmfYhzh;

    @JsonRawValue
    @JacksonXmlProperty(localName = "gmf_dzdh")
    private String gmfDzdh;

    @JsonRawValue
    @JacksonXmlProperty(localName = "wx_order_id")
    private String wxOrderId;

    @JsonRawValue
    @JacksonXmlProperty(localName = "qj_order_id")
    private String qjOrderId;

    @JsonRawValue
    @JacksonXmlProperty(localName = "wx_app_id")
    private String wxAppId;

    @JsonRawValue
    @JacksonXmlProperty(localName = "zfb_uid")
    private String zfbUid;

    public String getVersion() {
        return version;
    }

    public void setVersion(String version) {
        this.version = version;
    }

    public String getShopNo() {
        return shopNo;
    }

    public void setShopNo(String shopNo) {
        this.shopNo = shopNo;
    }

    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
    }

    public String getPosNo() {
        return posNo;
    }

    public void setPosNo(String posNo) {
        this.posNo = posNo;
    }

    public String getAmt() {
        return amt;
    }

    public void setAmt(String amt) {
        this.amt = amt;
    }

    public String getOrderDate() {
        return orderDate;
    }

    public void setOrderDate(String orderDate) {
        this.orderDate = orderDate;
    }

    public String getFptAccount() {
        return fptAccount;
    }

    public void setFptAccount(String fptAccount) {
        this.fptAccount = fptAccount;
    }

    public String getOpenId() {
        return openId;
    }

    public void setOpenId(String openId) {
        this.openId = openId;
    }

    public String getPhone() {
        return phone;
    }

    public void setPhone(String phone) {
        this.phone = phone;
    }

    public String getEmail() {
        return email;
    }

    public void setEmail(String email) {
        this.email = email;
    }

    public String getProject() {
        return project;
    }

    public void setProject(String project) {
        this.project = project;
    }

    public String getHead() {
        return head;
    }

    public void setHead(String head) {
        this.head = head;
    }

    public String getNsrsbh() {
        return nsrsbh;
    }

    public void setNsrsbh(String nsrsbh) {
        this.nsrsbh = nsrsbh;
    }

    public String getSign() {
        return sign;
    }

    public void setSign(String sign) {
        this.sign = sign;
    }

    public String getGmfNsrsbh() {
        return gmfNsrsbh;
    }

    public void setGmfNsrsbh(String gmfNsrsbh) {
        this.gmfNsrsbh = gmfNsrsbh;
    }

    public String getGmfYhzh() {
        return gmfYhzh;
    }

    public void setGmfYhzh(String gmfYhzh) {
        this.gmfYhzh = gmfYhzh;
    }

    public String getGmfDzdh() {
        return gmfDzdh;
    }

    public void setGmfDzdh(String gmfDzdh) {
        this.gmfDzdh = gmfDzdh;
    }

    public String getWxOrderId() {
        return wxOrderId;
    }

    public void setWxOrderId(String wxOrderId) {
        this.wxOrderId = wxOrderId;
    }

    public String getQjOrderId() {
        return qjOrderId;
    }

    public void setQjOrderId(String qjOrderId) {
        this.qjOrderId = qjOrderId;
    }

    public String getWxAppId() {
        return wxAppId;
    }

    public void setWxAppId(String wxAppId) {
        this.wxAppId = wxAppId;
    }

    public String getZfbUid() {
        return zfbUid;
    }

    public void setZfbUid(String zfbUid) {
        this.zfbUid = zfbUid;
    }
}

