package com.jd.mallcoo.custom.contract.dto.yidigang;

import java.math.BigDecimal;
import java.util.List;

import com.fasterxml.jackson.annotation.JsonProperty;

import io.swagger.annotations.ApiModelProperty;

public class UserTypeManagerResponse {
    /**
     * 用户类别 枚举类：CarUserEnum
     */
    @ApiModelProperty(value = "公司id")
    private Integer userType;

    @ApiModelProperty(value = "")
    private String userTypeStr;

    /**
     * 每月金额
     */
    @ApiModelProperty(value = "每月金额")
    private BigDecimal monthMoney;

    /**
     * 协议名称
     */
    @ApiModelProperty(value = "协议名称")
    private String agreementName;

    /**
     * 协议管理
     */
    @ApiModelProperty(value = "协议")
    private String agreementManager;

    /**
     * 公司id集合
     */
    @ApiModelProperty(value = "公司id集合")
    private List<String> companyIds;

    public Integer getUserType() {
        return userType;
    }

    public void setUserType(Integer userType) {
        this.userType = userType;
    }

    public String getUserTypeStr() {
        return userTypeStr;
    }

    public void setUserTypeStr(String userTypeStr) {
        this.userTypeStr = userTypeStr;
    }

    public BigDecimal getMonthMoney() {
        return monthMoney;
    }

    public void setMonthMoney(BigDecimal monthMoney) {
        this.monthMoney = monthMoney;
    }

    public String getAgreementName() {
        return agreementName;
    }

    public void setAgreementName(String agreementName) {
        this.agreementName = agreementName;
    }

    public String getAgreementManager() {
        return agreementManager;
    }

    public void setAgreementManager(String agreementManager) {
        this.agreementManager = agreementManager;
    }

    public List<String> getCompanyIds() {
        return companyIds;
    }

    public void setCompanyIds(List<String> companyIds) {
        this.companyIds = companyIds;
    }
    
}
