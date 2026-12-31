package com.jd.mallcoo.custom.pojo.mongo.custom.yidigang;

import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.io.Serializable;
import java.math.BigDecimal;
import java.util.List;

/**
 * 用户分类管理
 */
@Document(collection = "UserTypeManager")
public class UserTypeManager implements Serializable {

    /**
     * 用户类别 枚举类：CarUserEnum
     */
    @Field(value = "UserType")
    private Integer userType;

    @Field(value = "UserTypeStr")
    private String userTypeStr;

    /**
     * 每月金额
     */
    @Field(value = "MonthMoney")
    private BigDecimal monthMoney;

    /**
     * 协议名称
     */
    @Field(value = "AgreementName")
    private String agreementName;

    /**
     * 协议管理
     */
    @Field(value = "AgreementManager")
    private String agreementManager;

    /**
     * 公司id集合
     */
    @Field(value = "CompanyIds")
    private List<String> companyIds;

    @Field(value = "PmParkId")
    private String pmParkId;
    @Field(value = "GroupName")
    private String groupName;
    @Field(value = "UsergroupId")
    private String usergroupId;

    public String getPmParkId() {
        return pmParkId;
    }

    public void setPmParkId(String pmParkId) {
        this.pmParkId = pmParkId;
    }

    public String getGroupName() {
        return groupName;
    }

    public void setGroupName(String groupName) {
        this.groupName = groupName;
    }

    public String getUsergroupId() {
        return usergroupId;
    }

    public void setUsergroupId(String usergroupId) {
        this.usergroupId = usergroupId;
    }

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
