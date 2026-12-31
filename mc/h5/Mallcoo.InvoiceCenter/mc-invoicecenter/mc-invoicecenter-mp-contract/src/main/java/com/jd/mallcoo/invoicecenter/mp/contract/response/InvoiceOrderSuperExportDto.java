package com.jd.mallcoo.invoicecenter.mp.contract.response;

import com.alibaba.excel.annotation.ExcelProperty;

/**
 * @author : penghaiqing3
 * @date : 2023/8/16 11:49
 * @desc : 文件描述
 */
public class InvoiceOrderSuperExportDto extends  InvoiceOrderExportDto{

    /**
     * 发票文件
     */
    @ExcelProperty(value = "发票文件", index = 16)
    private String invoiceUrl;

    public String getInvoiceUrl() {
        return invoiceUrl;
    }

    public void setInvoiceUrl(String invoiceUrl) {
        this.invoiceUrl = invoiceUrl;
    }
}
