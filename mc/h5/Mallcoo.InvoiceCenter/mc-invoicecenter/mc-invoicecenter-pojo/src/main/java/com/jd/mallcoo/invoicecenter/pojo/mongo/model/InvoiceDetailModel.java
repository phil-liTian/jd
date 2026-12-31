package com.jd.mallcoo.invoicecenter.pojo.mongo.model;

import org.springframework.data.mongodb.core.mapping.Field;

/**
 * @author : penghaiqing3
 * @date : 2023/7/27 14:41
 * @desc : 文件描述
 */
public class InvoiceDetailModel {
    /**
     * 开票人
     */
    @Field("Drawer")
    private String Drawer;

    /**
     * 发票号码
     */
    @Field("InvoiceNo")
    private String InvoiceNo;

    /**
     * 发票代码
     */
    @Field("InvoiceCode")
    private String InvoiceCode;

    /**
     * 开票人ID
     */
    @Field("DrawerID")
    private String DrawerID;

    /**
     * 发票验证码
     */
    @Field("InvoiceCheckCode")
    private String InvoiceCheckCode;

    public String getDrawer() {
        return Drawer;
    }

    public void setDrawer(String drawer) {
        Drawer = drawer;
    }

    public String getInvoiceNo() {
        return InvoiceNo;
    }

    public void setInvoiceNo(String invoiceNo) {
        InvoiceNo = invoiceNo;
    }

    public String getInvoiceCode() {
        return InvoiceCode;
    }

    public void setInvoiceCode(String invoiceCode) {
        InvoiceCode = invoiceCode;
    }

    public String getDrawerID() {
        return DrawerID;
    }

    public void setDrawerID(String drawerID) {
        DrawerID = drawerID;
    }

    public String getInvoiceCheckCode() {
        return InvoiceCheckCode;
    }

    public void setInvoiceCheckCode(String invoiceCheckCode) {
        InvoiceCheckCode = invoiceCheckCode;
    }
}
