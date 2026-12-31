package com.jd.mallcoo.custom.contract.dto.yidigang;

public class InvoicingResponse {
    
    public InvoicingResponse(String invoiceOrderNo, String businessOrderNo, String returnUrl) {
        this.invoiceOrderNo = invoiceOrderNo;
        this.businessOrderNo = businessOrderNo;
        this.returnUrl = returnUrl;
    }
    private String invoiceOrderNo;
    private String businessOrderNo;
    private String returnUrl;
    public String getInvoiceOrderNo() {
        return invoiceOrderNo;
    }
    public void setInvoiceOrderNo(String invoiceOrderNo) {
        this.invoiceOrderNo = invoiceOrderNo;
    }
    public String getBusinessOrderNo() {
        return businessOrderNo;
    }
    public void setBusinessOrderNo(String businessOrderNo) {
        this.businessOrderNo = businessOrderNo;
    }
    public String getReturnUrl() {
        return returnUrl;
    }
    public void setReturnUrl(String returnUrl) {
        this.returnUrl = returnUrl;
    }

    
}
