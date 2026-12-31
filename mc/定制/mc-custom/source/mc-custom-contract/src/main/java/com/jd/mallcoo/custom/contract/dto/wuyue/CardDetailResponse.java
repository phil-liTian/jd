package com.jd.mallcoo.custom.contract.dto.wuyue;

import io.swagger.annotations.ApiModelProperty;

import java.util.List;

public class CardDetailResponse {
    /**
     * 车牌号
     */
    @ApiModelProperty(value = "车牌号")
    public String carNum;

    private  Integer plateColor;
    private String txtplateColor;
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
     * 车主姓名
     */
    @ApiModelProperty(value = "车主姓名")
    private String carOwnerName;

    /**
     * 车主手机号
     */
    @ApiModelProperty(value = "车主手机号")
    private String carOwnerPhone;

    /**
     * 车主类型
     */
    @ApiModelProperty(value = "车主类型")
    private Integer carOwnerType;
    /**
     * 身份证复印件
     */
    @ApiModelProperty(value = "身份证复印件")
    private List<String> identityCardList;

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

    private List<String> shopEmployeeCardList;

    public Integer getPlateColor() {
        return plateColor;
    }

    public void setPlateColor(Integer plateColor) {
        this.plateColor = plateColor;
        if(plateColor!=null){
            switch (plateColor) {
                case 1:
                    txtplateColor = "蓝牌";
                    break;
                case 2:
                    txtplateColor = "黄牌";
                    break;
                case 3:
                    txtplateColor = "绿牌";
                    break;
            }
        }
    }

    public String getTxtplateColor() {
        return txtplateColor;
    }

    public List<String> getShopEmployeeCardList() {
        return shopEmployeeCardList;
    }

    public void setShopEmployeeCardList(List<String> shopEmployeeCardList) {
        this.shopEmployeeCardList = shopEmployeeCardList;
    }

    public String getCarNum() {
        return carNum;
    }

    public void setCarNum(String carNum) {
        this.carNum = carNum;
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

    public String getCarOwnerName() {
        return carOwnerName;
    }

    public void setCarOwnerName(String carOwnerName) {
        this.carOwnerName = carOwnerName;
    }

    public String getCarOwnerPhone() {
        return carOwnerPhone;
    }

    public void setCarOwnerPhone(String carOwnerPhone) {
        this.carOwnerPhone = carOwnerPhone;
    }

    public Integer getCarOwnerType() {
        return carOwnerType;
    }

    public void setCarOwnerType(Integer carOwnerType) {
        this.carOwnerType = carOwnerType;
    }

    public List<String> getIdentityCardList() {
        return identityCardList;
    }

    public void setIdentityCardList(List<String> identityCardList) {
        this.identityCardList = identityCardList;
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
