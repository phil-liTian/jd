package com.jd.mallcoo.invoicecenter.mp.contract.response;

import com.alibaba.excel.annotation.ExcelProperty;
import com.alibaba.excel.annotation.format.DateTimeFormat;
import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.invoicecenter.mp.contract.converter.LocalDateTimeConverter;

import java.math.BigDecimal;
import java.text.SimpleDateFormat;
import java.time.LocalDateTime;
import java.util.List;

/**
 * @author : penghaiqing3
 * @date : 2023/8/16 11:45
 * @desc : 文件描述
 */
public class InvoiceOrderExportDto {
    /**
     * 发票中心订单号
     */
    @ExcelProperty(value = "发票中心订单号", index = 0)
    private String invoiceOrderNo;

    /**
     * 开票业务单号
     */
    @ExcelProperty(value = "开票业务单号", index = 1)
    private String businessOrderNo;

    /**
     * 业务订单号
     */
    @ExcelProperty(value = "业务订单号", index = 2)
    private String businessOrderNos;

    /**
     * 合并开票的订单数
     */
    @ExcelProperty(value = "合并开票的订单数", index = 3)
    private int orderNum;

    /**
     * 开票业务
     */
    @ExcelProperty(value = "开票业务", index = 4)
    private String businessTypeStr;

    /**
     * 合计发票金额(元)
     */
    @ExcelProperty(value = "合计发票金额(元)", index = 5)
    private String invoiceAmount;

    /**
     * 开票项目
     */
    @ExcelProperty(value = "开票项目", index = 6)
    private String invoiceProject;

    /**
     * 开票类型
     */
    @ExcelProperty(value = "开票类型", index = 7)
    private String invoiceType;

    /**
     * 开票抬头
     */
    @ExcelProperty(value = "开票抬头", index = 8)
    private String invoiceTitle;

    /**
     * 税号
     */
    @ExcelProperty(value = "税号", index = 9)
    private String taxPayerNo;

    /**
     * 微信插卡状态
     */
    @ExcelProperty(value = "微信插卡状态", index = 10)
    private String wxCardStatusStr;

    /**
     * 支付宝插卡状态
     */
    @ExcelProperty(value = "支付宝插卡状态", index = 11)
    private String aliCardStatusStr;

    /**
     * 邮件状态
     */
    @ExcelProperty(value = "邮件状态", index = 12)
    private String emailStatusStr;

    /**
     * 开票状态
     */
    @ExcelProperty(value = "开票状态", index = 13)
    private String invoiceStatusStr;

    /**
     * 开票单创建时间
     */
    @ExcelProperty(value = "开票单创建时间", index = 14,converter = LocalDateTimeConverter.class)
    private LocalDateTime createTime;

    /**
     * 开票时间
     */
    @ExcelProperty(value = "开票时间", index = 15,converter = LocalDateTimeConverter.class)
    private LocalDateTime invoiceTime;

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

    public String getBusinessOrderNos() {
        return businessOrderNos;
    }

    public void setBusinessOrderNos(String businessOrderNos) {
        this.businessOrderNos = businessOrderNos;
    }

    public int getOrderNum() {
        return orderNum;
    }

    public void setOrderNum(int orderNum) {
        this.orderNum = orderNum;
    }

    public String getBusinessTypeStr() {
        return businessTypeStr;
    }

    public void setBusinessTypeStr(String businessTypeStr) {
        this.businessTypeStr = businessTypeStr;
    }

    public String getInvoiceAmount() {
        return invoiceAmount;
    }

    public void setInvoiceAmount(String invoiceAmount) {
        this.invoiceAmount = invoiceAmount;
    }

    public String getInvoiceProject() {
        return invoiceProject;
    }

    public void setInvoiceProject(String invoiceProject) {
        this.invoiceProject = invoiceProject;
    }

    public String getInvoiceType() {
        return invoiceType;
    }

    public void setInvoiceType(String invoiceType) {
        this.invoiceType = invoiceType;
    }

    public String getInvoiceTitle() {
        return invoiceTitle;
    }

    public void setInvoiceTitle(String invoiceTitle) {
        this.invoiceTitle = invoiceTitle;
    }

    public String getTaxPayerNo() {
        return taxPayerNo;
    }

    public void setTaxPayerNo(String taxPayerNo) {
        this.taxPayerNo = taxPayerNo;
    }

    public String getWxCardStatusStr() {
        return wxCardStatusStr;
    }

    public void setWxCardStatusStr(String wxCardStatusStr) {
        this.wxCardStatusStr = wxCardStatusStr;
    }

    public String getAliCardStatusStr() {
        return aliCardStatusStr;
    }

    public void setAliCardStatusStr(String aliCardStatusStr) {
        this.aliCardStatusStr = aliCardStatusStr;
    }

    public String getEmailStatusStr() {
        return emailStatusStr;
    }

    public void setEmailStatusStr(String emailStatusStr) {
        this.emailStatusStr = emailStatusStr;
    }

    public String getInvoiceStatusStr() {
        return invoiceStatusStr;
    }

    public void setInvoiceStatusStr(String invoiceStatusStr) {
        this.invoiceStatusStr = invoiceStatusStr;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public LocalDateTime getInvoiceTime() {
        return invoiceTime;
    }

    public void setInvoiceTime(LocalDateTime invoiceTime) {
        this.invoiceTime = invoiceTime;
    }
}
