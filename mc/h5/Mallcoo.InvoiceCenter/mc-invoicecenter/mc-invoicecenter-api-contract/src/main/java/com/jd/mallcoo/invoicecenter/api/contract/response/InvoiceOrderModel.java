package com.jd.mallcoo.invoicecenter.api.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @author : penghaiqing3
 * @date : 2023/10/24 15:44
 * @desc : 发票信息
 */
public class InvoiceOrderModel {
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
     * 开票项目
     */
    @JsonProperty("ProjectList")
    public List<InvoiceProjectModel> ProjectList;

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
    @JsonProperty("InvoiceTime")
    public LocalDateTime InvoiceTime;

    /**
     * 微信插卡状态
     */
    @JsonProperty("WxCardStatus")
    public Integer WxCardStatus;

    /**
     * 微信插卡状态
     */
    @JsonProperty("WxCardStatus_S")
    public String WxCardStatus_S;

    /**
     * 邮件发送状态
     */
    @JsonProperty("EmailStatus")
    public Integer EmailStatus;

    /**
     * 邮件发送状态
     */
    @JsonProperty("EmailStatus_S")
    public String EmailStatus_S;

    /**
     * 邮箱
     */
    @JsonProperty("Email")
    public String Email;

    /**
     * 发票地址
     */
    @JsonProperty("InvoiceUrl")
    public String InvoiceUrl;

    /**
     * 业务地址
     */
    @JsonProperty("ReturnUrl")
    public String ReturnUrl;

    /**
     * 过期时间小时
     */
    @JsonProperty("ExpiredHour")
    public int ExpiredHour;

    /**
     * 过期时间分钟
     */
    @JsonProperty("ExpiredMin")
    public int ExpiredMin;

    /**
     * 是否有发票地址
     */
    @JsonProperty("HasInvoiceUrl")
    public boolean HasInvoiceUrl;

    /**
     * 平台
     */
    @JsonProperty("Platform")
    public int Platform;

    /**
     * 支持的发票类型
     */
    @JsonProperty("InvoicingTypes")
    public List<KeyValueModel<Integer, String>> InvoicingTypes;

    /**
     * 开具发票的发票类型
     */
    @JsonProperty("InvoicingType")
    public Integer InvoicingType;

    /**
     * 开具发票的发票类型
     */
    @JsonProperty("InvoicingType_S")
    public String InvoicingType_S;
}
