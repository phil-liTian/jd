package com.jd.mallcoo.custom.mp.contract.request.yidigang;

import com.jd.mallcoo.custom.mp.contract.base.ICustomValidate;
import com.jd.mallcoo.custom.mp.contract.response.yidigang.CompanyIdsRes;
import io.swagger.annotations.ApiModelProperty;
import org.springframework.util.CollectionUtils;

import java.math.BigDecimal;
import java.util.ArrayList;
import java.util.List;


public class UserTypeManager implements ICustomValidate {
    /**
     * 用户类别 枚举类：CarUserEnum
     */
    @ApiModelProperty(value = "用户类别 枚举类：CarUserEnum")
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
    @ApiModelProperty(value = "协议管理")
    private String agreementManager;

    /**
     * 公司id集合
     */
    @ApiModelProperty(value = "公司id集合")
    private List<String> companyIds;
    private String pmParkId;
    private String groupName;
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

    private List<CompanyIdsRes> companyIdsResList;

    public void setCompanyIdsResList(){
        if (!CollectionUtils.isEmpty(companyIds)) {
            List<CompanyIdsRes> list = new ArrayList<>();
            for (String companyId : companyIds) {
                CompanyIdsRes companyIdsRes = new CompanyIdsRes();
                companyIdsRes.setLabel(companyId);
                companyIdsRes.setValue(companyId);
                list.add(companyIdsRes);
            }
            this.companyIdsResList = list;
        }
    }

    @Override
    public String validate() {
        return null;
    }

    public List<CompanyIdsRes> getCompanyIdsResList() {
        return companyIdsResList;
    }

    public void setCompanyIdsResList(List<CompanyIdsRes> companyIdsResList) {
        this.companyIdsResList = companyIdsResList;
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
