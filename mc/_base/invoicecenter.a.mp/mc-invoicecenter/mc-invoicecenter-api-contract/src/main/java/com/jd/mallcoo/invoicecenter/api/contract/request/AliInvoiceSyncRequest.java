package com.jd.mallcoo.invoicecenter.api.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.invoicecenter.api.contract.base.BaseMallIdRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author : penghaiqing3
 * @date : 2023/10/18 14:28
 * @desc : 文件描述
 */
public class AliInvoiceSyncRequest extends BaseMallIdRequest {

    @ApiModelProperty(value = "用户ID")
    @JsonProperty("UserID")
    private String userID;

    @ApiModelProperty(value = "发票中心订单号")
    @JsonProperty("InvoiceOrderNo")
    private String invoiceOrderNo;

    @ApiModelProperty(value = "开票ID(开票平台返回)")
    @JsonProperty("InvoiceID")
    private String invoiceID;

    @ApiModelProperty(value = "开票业务")
    @JsonProperty("BusinessType")
    private Integer businessType;

    @ApiModelProperty(value = "开票业务单号")
    @JsonProperty("BusinessOrderNo")
    private String businessOrderNo;

    @ApiModelProperty(value = "业务编号")
    @JsonProperty("Busnumber")
    private String busnumber;

    public String getUserID() {
        return userID;
    }

    public void setUserID(String userID) {
        this.userID = userID;
    }

    public String getInvoiceOrderNo() {
        return invoiceOrderNo;
    }

    public void setInvoiceOrderNo(String invoiceOrderNo) {
        this.invoiceOrderNo = invoiceOrderNo;
    }

    public String getInvoiceID() {
        return invoiceID;
    }

    public void setInvoiceID(String invoiceID) {
        this.invoiceID = invoiceID;
    }

    public Integer getBusinessType() {
        return businessType;
    }

    public void setBusinessType(Integer businessType) {
        this.businessType = businessType;
    }

    public String getBusinessOrderNo() {
        return businessOrderNo;
    }

    public void setBusinessOrderNo(String businessOrderNo) {
        this.businessOrderNo = businessOrderNo;
    }

    public String getBusnumber() {
        return busnumber;
    }

    public void setBusnumber(String busnumber) {
        this.busnumber = busnumber;
    }
}
