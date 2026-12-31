package com.jd.mallcoo.invoicecenter.api.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @author : penghaiqing3
 * @date : 2023/10/24 16:36
 * @desc : 文件描述
 */
public class InvoiceOrderListModel {

    /**
     * 发票单编码
     */
    @JsonProperty("InvoiceOrderNo")
    public String InvoiceOrderNo;

    /**
     * 开票业务
     */
    @JsonProperty("BusinessType")
    public Integer BusinessType;

    /**
     * 开票业务
     */
    @JsonProperty("BusinessType_S")
    public String BusinessType_S;

    /**
     * 开票业务单号
     */
    @JsonProperty("BusinessOrderNo")
    public String BusinessOrderNo;

    /**
     * 合并开票的订单数
     */
    @JsonProperty("OrderNum")
    public int OrderNum;

    /**
     * 合计发票金额(分)
     */
    @JsonProperty("InvoiceAmount")
    public int InvoiceAmount;

    /**
     * 合计发票金额(元)
     */
    @JsonProperty("InvoiceAmount_S")
    public String InvoiceAmount_S;

    /**
     * 开票状态
     */
    @JsonProperty("InvoiceStatus")
    public Integer InvoiceStatus;

    /**
     * 开票状态
     */
    @JsonProperty("InvoiceStatus_S")
    public String InvoiceStatus_S;

    /**
     * 销方纳税人名称
     */
    @JsonProperty("SalesTaxName")
    public String SalesTaxName;

    /**
     * 购方纳税人名称
     */
    @JsonProperty("BuyerTaxName")
    public String BuyerTaxName;

    /**
     * 开票时间
     */
    @JsonProperty("CreateTime")
    public LocalDateTime CreateTime;
}
