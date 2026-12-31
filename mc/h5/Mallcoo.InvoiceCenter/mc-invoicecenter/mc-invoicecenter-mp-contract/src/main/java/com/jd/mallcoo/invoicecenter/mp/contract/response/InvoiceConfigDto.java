package com.jd.mallcoo.invoicecenter.mp.contract.response;

import java.time.LocalDateTime;

/**
 * @author : penghaiqing3
 * @date : 2023/7/27 17:08
 * @desc : 文件描述
 */
public class InvoiceConfigDto {
    /**
     * 主键
     */
    private long id;

    /**
     * 开票业务
     */
    private String BusinessType;

    /**
     * 开票业务
     */
    private Integer BusinessTypeCode;

    /**
     * 开票平台
     */
    private String Platform;

    /**
     * 开票业务
     */
    private Integer PlatformCode;

    /**
     * 业务编号
     */
    private String BusinessNumber;

    /**
     * 销方纳税人名称
     */
    private String SalesTaxName;

    /**
     * 销方纳税人识别号
     */
    private String SalesTaxNo;

    /**
     * 电话
     */
    private String SalesTaxPhone;

    /**
     * 记录创建时间
     */
    private LocalDateTime createTime;

    /**
     * 记录更新者用户名
     */
    private String updator;

    /**
     * 记录更新时间
     */
    private LocalDateTime updateTime;

    /**
     * 状态
     */
    private int status;

    /**
     * 状态名称
     */
    private String statusStr;

    /**
     * 企业简称
     */
    private String shortName;

    public String getBusinessType() {
        return BusinessType;
    }

    public void setBusinessType(String businessType) {
        BusinessType = businessType;
    }

    public String getPlatform() {
        return Platform;
    }

    public void setPlatform(String platform) {
        Platform = platform;
    }

    public String getBusinessNumber() {
        return BusinessNumber;
    }

    public void setBusinessNumber(String businessNumber) {
        BusinessNumber = businessNumber;
    }

    public String getSalesTaxName() {
        return SalesTaxName;
    }

    public void setSalesTaxName(String salesTaxName) {
        SalesTaxName = salesTaxName;
    }

    public String getSalesTaxNo() {
        return SalesTaxNo;
    }

    public void setSalesTaxNo(String salesTaxNo) {
        SalesTaxNo = salesTaxNo;
    }

    public String getSalesTaxPhone() {
        return SalesTaxPhone;
    }

    public void setSalesTaxPhone(String salesTaxPhone) {
        SalesTaxPhone = salesTaxPhone;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public String getUpdator() {
        return updator;
    }

    public void setUpdator(String updator) {
        this.updator = updator;
    }

    public LocalDateTime getUpdateTime() {
        return updateTime;
    }

    public void setUpdateTime(LocalDateTime updateTime) {
        this.updateTime = updateTime;
    }

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }

    public String getStatusStr() {
        if(this.status == 1)
            return "正常";
        return "冻结";
    }

    public void setStatusStr(String statusStr) {
        this.statusStr = statusStr;
    }

    public String getShortName() {
        return shortName;
    }

    public void setShortName(String shortName) {
        this.shortName = shortName;
    }

    public Integer getBusinessTypeCode() {
        return BusinessTypeCode;
    }

    public void setBusinessTypeCode(Integer businessTypeCode) {
        BusinessTypeCode = businessTypeCode;
    }

    public Integer getPlatformCode() {
        return PlatformCode;
    }

    public void setPlatformCode(Integer platformCode) {
        PlatformCode = platformCode;
    }
}
