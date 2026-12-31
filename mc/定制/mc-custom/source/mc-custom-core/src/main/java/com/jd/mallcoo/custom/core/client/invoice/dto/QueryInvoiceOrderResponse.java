package com.jd.mallcoo.custom.core.client.invoice.dto;

import java.util.List;

public class QueryInvoiceOrderResponse {
      public String InvoiceOrderNo;
      public Integer BusinessType;
      public String BusinessType_S;
      public String BusinessOrderNo;
      public Integer OrderNum;
      public Integer InvoiceAmount;
      public String InvoiceAmount_S;
      public List<InvoiceProjectModel> ProjectList;
      public Integer InvoiceStatus;
      public String InvoiceStatus_S;
      public String SalesTaxName;
      public String BuyerTaxName;
      public String InvoiceTime;
      public Integer WxCardStatus;
      public String WxCardStatus_S;
      public Integer EmailStatus;
      public String EmailStatus_S;
      public String Email;
      public String InvoiceUrl;
      public String ReturnUrl;
      public Integer ExpiredHour;
      public Integer ExpiredMin;
      public boolean HasInvoiceUrl;
      public Integer Platform;
}
