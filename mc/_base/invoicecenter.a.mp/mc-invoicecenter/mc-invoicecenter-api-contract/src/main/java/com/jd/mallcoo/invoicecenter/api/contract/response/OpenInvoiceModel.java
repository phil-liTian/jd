package com.jd.mallcoo.invoicecenter.api.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author : penghaiqing3
 * @date : 2023/10/24 17:15
 * @desc : 文件描述
 */
public class OpenInvoiceModel {
    public OpenInvoiceModel(){}
    public OpenInvoiceModel(long orderId,String invoiceId){
        this.OrderID = orderId;
        this.InvoiceID = invoiceId;
    }
    @JsonProperty("OrderID")
    public long OrderID;

    @JsonProperty("InvoiceID")
    public String InvoiceID;
}
