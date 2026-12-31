package com.jd.mallcoo.invoicecenter.api.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.invoicecenter.api.contract.base.BaseMallIdRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author : penghaiqing3
 * @date : 2023/10/18 16:07
 * @desc : 文件描述
 */
public class SendEmailRequest extends BaseMallIdRequest {
    @ApiModelProperty(value = "发票中心订单号")
    @JsonProperty("InvoiceOrderNo")
    private String invoiceOrderNo;

    @ApiModelProperty(value = "邮箱")
    @JsonProperty("Email")
    private String email;

    @ApiModelProperty(value = "手机号")
    @JsonProperty("Mobile")
    private String mobile;

    // Getters and Setters
    public String getInvoiceOrderNo() {
        return invoiceOrderNo;
    }

    public void setInvoiceOrderNo(String invoiceOrderNo) {
        this.invoiceOrderNo = invoiceOrderNo;
    }

    public String getEmail() {
        return email;
    }

    public void setEmail(String email) {
        this.email = email;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }
}
