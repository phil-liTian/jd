package com.jd.mallcoo.custom.core.client.invoice.dto;

public class QueryInvoiceOrderRequest {
    
      public QueryInvoiceOrderRequest(Long mallID, String invoiceOrderNo) {
        MallID = mallID;
        InvoiceOrderNo = invoiceOrderNo;
    }
    public Long MallID;
      public Long UID;
      public String InvoiceOrderNo;
}
