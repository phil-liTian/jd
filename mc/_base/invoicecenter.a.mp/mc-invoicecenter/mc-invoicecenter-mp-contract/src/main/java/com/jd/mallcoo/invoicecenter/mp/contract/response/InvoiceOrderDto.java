package com.jd.mallcoo.invoicecenter.mp.contract.response;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;

/**
 * @author : penghaiqing3
 * @date : 2023/8/14 14:32
 * @desc : 文件描述
 */
public class InvoiceOrderDto {
    /**
     * 主键
     */
    private long id;

    /**
     * 发票中心订单号
     */
    private String InvoiceOrderNo;

    /**
     * 开票业务
     */
    private Integer BusinessType;
    /**
     * 开票业务名称
     */
    private String BusinessTypeName;

    /**
     * 开票业务单号
     */
    private String BusinessOrderNo;

    /**
     * 开票平台
     */
    private int Platform = 1;

    /**
     * 开票平台名称
     */
    private String PlatformName;

    /**
     * 合并开票的订单数
     */
    private int OrderNum;

    /**
     * 业务方订单号
     */
    private List<String> OrderNos;

    /**
     * 合计发票金额(分)
     */
    private BigDecimal InvoiceAmount;

    /**
     * 开票项目
     */
    private List<InvoiceProjectDto> projectList;

    /**
     * 开票类型
     */
    private String invoiceType;

    /**
     * 开票抬头
     */
    private String invoiceTitle;

    /**
     * 开票税号
     */
    private String taxPayerNo;

    /**
     * 微信插卡状态
     */
    private int wxCardStatus;
    private String wxCardStatusStr;

    /**
     * 支付宝插卡状态
     */
    private int aliCardStatus;
    private String aliCardStatusStr;

    /**
     * 邮件状态
     */
    private  int emailStatus;
    private String emailStatusStr;

    /**
     * 开票状态
     */
    private int invoiceStatus;
    private String invoiceStatusStr;

    /**
     * 申请时间
     */
    private LocalDateTime createTime;

    /**
     * 开票时间
     */
    private LocalDateTime invoiceTime;

    /**
     * 发票文件
     */
    private String invoiceUrl;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public String getInvoiceOrderNo() {
        return InvoiceOrderNo;
    }

    public void setInvoiceOrderNo(String invoiceOrderNo) {
        InvoiceOrderNo = invoiceOrderNo;
    }

    public Integer getBusinessType() {
        return BusinessType;
    }

    public void setBusinessType(Integer businessType) {
        BusinessType = businessType;
    }

    public String getBusinessOrderNo() {
        return BusinessOrderNo;
    }

    public void setBusinessOrderNo(String businessOrderNo) {
        BusinessOrderNo = businessOrderNo;
    }

    public int getOrderNum() {
        return OrderNum;
    }

    public void setOrderNum(int orderNum) {
        OrderNum = orderNum;
    }

    public BigDecimal getInvoiceAmount() {
        return InvoiceAmount;
    }

    public void setInvoiceAmount(BigDecimal invoiceAmount) {
        InvoiceAmount = invoiceAmount;
    }

    public List<InvoiceProjectDto> getProjectList() {
        return projectList;
    }

    public void setProjectList(List<InvoiceProjectDto> projectList) {
        this.projectList = projectList;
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

    public int getWxCardStatus() {
        return wxCardStatus;
    }

    public void setWxCardStatus(int wxCardStatus) {
        this.wxCardStatus = wxCardStatus;
    }

    public String getWxCardStatusStr() {
        return wxCardStatusStr;
    }

    public void setWxCardStatusStr(String wxCardStatusStr) {
        this.wxCardStatusStr = wxCardStatusStr;
    }

    public int getAliCardStatus() {
        return aliCardStatus;
    }

    public void setAliCardStatus(int aliCardStatus) {
        this.aliCardStatus = aliCardStatus;
    }

    public String getAliCardStatusStr() {
        return aliCardStatusStr;
    }

    public void setAliCardStatusStr(String aliCardStatusStr) {
        this.aliCardStatusStr = aliCardStatusStr;
    }

    public int getEmailStatus() {
        return emailStatus;
    }

    public void setEmailStatus(int emailStatus) {
        this.emailStatus = emailStatus;
    }

    public String getEmailStatusStr() {
        return emailStatusStr;
    }

    public void setEmailStatusStr(String emailStatusStr) {
        this.emailStatusStr = emailStatusStr;
    }

    public int getInvoiceStatus() {
        return invoiceStatus;
    }

    public void setInvoiceStatus(int invoiceStatus) {
        this.invoiceStatus = invoiceStatus;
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

    public String getInvoiceUrl() {
        return invoiceUrl;
    }

    public void setInvoiceUrl(String invoiceUrl) {
        this.invoiceUrl = invoiceUrl;
    }

    public List<String> getOrderNos() {
        return OrderNos;
    }

    public void setOrderNos(List<String> orderNos) {
        OrderNos = orderNos;
    }

    public String getBusinessTypeName() {
        return BusinessTypeName;
    }

    public void setBusinessTypeName(String businessTypeName) {
        BusinessTypeName = businessTypeName;
    }

    public int getPlatform() {
        return Platform;
    }

    public void setPlatform(int platform) {
        Platform = platform;
    }

    public String getPlatformName() {
        return PlatformName;
    }

    public void setPlatformName(String platformName) {
        PlatformName = platformName;
    }
}
