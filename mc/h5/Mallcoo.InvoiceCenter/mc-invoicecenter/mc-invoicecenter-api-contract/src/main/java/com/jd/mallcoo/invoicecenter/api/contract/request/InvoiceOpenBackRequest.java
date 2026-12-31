package com.jd.mallcoo.invoicecenter.api.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author : penghaiqing3
 * @date : 2023/10/18 16:33
 * @desc : 文件描述
 */
public class InvoiceOpenBackRequest {
    @ApiModelProperty(value = "")
    @JsonProperty("orderNo")
    private String orderNo;

    @ApiModelProperty(value = "发票文件下载地址")
    @JsonProperty("receiptImgUrl")
    private String receiptImgUrl;

    @ApiModelProperty(value = "")
    @JsonProperty("receiptCode")
    private String receiptCode;

    // Getters and Setters
    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
    }

    public String getReceiptImgUrl() {
        return receiptImgUrl;
    }

    public void setReceiptImgUrl(String receiptImgUrl) {
        this.receiptImgUrl = receiptImgUrl;
    }

    public String getReceiptCode() {
        return receiptCode;
    }

    public void setReceiptCode(String receiptCode) {
        this.receiptCode = receiptCode;
    }
}
