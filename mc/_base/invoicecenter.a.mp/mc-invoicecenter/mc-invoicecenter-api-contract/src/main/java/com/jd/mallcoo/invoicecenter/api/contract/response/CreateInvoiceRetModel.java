package com.jd.mallcoo.invoicecenter.api.contract.response;

import java.time.LocalDateTime;

/**
 * @author : penghaiqing3
 * @date : 2023/10/24 18:06
 * @desc : 文件描述
 */
public class CreateInvoiceRetModel {
    /**
     * 发票号码
     */
    public String InvoiceNo;

    /**
     * 发票代码
     */
    public String InvoiceCode;

    /**
     * 开票时间
     */
    public String InvoiceDate;

    /**
     * 发票验证码
     */
    public String InvoiceCheckCode;

    /**
     * 开票平台返回
     */
    public String InvoiceID;

    /**
     * 发票PDF文件
     */
    public String InvoicePdf;
}
