package com.jd.mallcoo.custom.contract.dto.wuyue;

import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;
import java.util.List;

public class WYCarOwnerInfoEdit extends WYCarOwnerInfoResponse {


    /**
     * 用户昵称
     */
    @ApiModelProperty(value = "用户昵称")
    private String userNickName;

    /**
     * 手机号
     */
    @ApiModelProperty(value = "手机号")
    private String phone;


    /**
     * 绑定状态
     */
    @ApiModelProperty(value = "绑定状态")
    private Integer bindStatus;

    /**
     * 绑定时间
     */
    @ApiModelProperty(value = "绑定时间")
    private LocalDateTime bindTime;

    /**
     * 解绑时间
     */
    @ApiModelProperty(value = "解绑时间")
    private LocalDateTime unBindTime;

    /**
     * 解绑人员
     */
    @ApiModelProperty(value = "解绑人员")
    private String unBindName;

    /**
     * 行驶证复印件
     */
    @ApiModelProperty(value = "行驶证复印件")
    private List<String> drivingLicenseList;

    /**
     * 车辆保险复印件
     */
    @ApiModelProperty(value = "车辆保险复印件")
    private List<String> vehicleInsuranceList;

    /**
     * 收费标准
     */
    @ApiModelProperty(value = "收费标准")
    private List<String> chargingStandardList;


    /**
     * 员工证
     */
    @ApiModelProperty(value = "员工证")
    private List<String> employeeCardList;

    /**
     * 房产证复印件
     */
    @ApiModelProperty(value = "房产证复印件")
    private List<String> houseLicenseList;

    /**
     * 营业执照复印件
     */
    @ApiModelProperty(value = "营业执照复印件")
    private List<String> businessLicenseList;

    /**
     * 租赁合同复印件
     */
    @ApiModelProperty(value = "租赁合同复印件")
    private List<String> leaseContractList;

    /**
     * 结婚证复印件
     */
    @ApiModelProperty(value = "结婚证复印件")
    private List<String> marriageCertificateList;



    public String getUserNickName() {
        return userNickName;
    }

    public void setUserNickName(String userNickName) {
        this.userNickName = userNickName;
    }

    public String getPhone() {
        return phone;
    }

    public void setPhone(String phone) {
        this.phone = phone;
    }




    public Integer getBindStatus() {
        return bindStatus;
    }

    public void setBindStatus(Integer bindStatus) {
        this.bindStatus = bindStatus;
    }

    public LocalDateTime getBindTime() {
        return bindTime;
    }

    public void setBindTime(LocalDateTime bindTime) {
        this.bindTime = bindTime;
    }

    public LocalDateTime getUnBindTime() {
        return unBindTime;
    }

    public void setUnBindTime(LocalDateTime unBindTime) {
        this.unBindTime = unBindTime;
    }

    public String getUnBindName() {
        return unBindName;
    }

    public void setUnBindName(String unBindName) {
        this.unBindName = unBindName;
    }

    public List<String> getDrivingLicenseList() {
        return drivingLicenseList;
    }

    public void setDrivingLicenseList(List<String> drivingLicenseList) {
        this.drivingLicenseList = drivingLicenseList;
    }

    public List<String> getVehicleInsuranceList() {
        return vehicleInsuranceList;
    }

    public void setVehicleInsuranceList(List<String> vehicleInsuranceList) {
        this.vehicleInsuranceList = vehicleInsuranceList;
    }

    public List<String> getChargingStandardList() {
        return chargingStandardList;
    }

    public void setChargingStandardList(List<String> chargingStandardList) {
        this.chargingStandardList = chargingStandardList;
    }


    public List<String> getEmployeeCardList() {
        return employeeCardList;
    }

    public void setEmployeeCardList(List<String> employeeCardList) {
        this.employeeCardList = employeeCardList;
    }

    public List<String> getHouseLicenseList() {
        return houseLicenseList;
    }

    public void setHouseLicenseList(List<String> houseLicenseList) {
        this.houseLicenseList = houseLicenseList;
    }

    public List<String> getBusinessLicenseList() {
        return businessLicenseList;
    }

    public void setBusinessLicenseList(List<String> businessLicenseList) {
        this.businessLicenseList = businessLicenseList;
    }

    public List<String> getLeaseContractList() {
        return leaseContractList;
    }

    public void setLeaseContractList(List<String> leaseContractList) {
        this.leaseContractList = leaseContractList;
    }

    public List<String> getMarriageCertificateList() {
        return marriageCertificateList;
    }

    public void setMarriageCertificateList(List<String> marriageCertificateList) {
        this.marriageCertificateList = marriageCertificateList;
    }
}
