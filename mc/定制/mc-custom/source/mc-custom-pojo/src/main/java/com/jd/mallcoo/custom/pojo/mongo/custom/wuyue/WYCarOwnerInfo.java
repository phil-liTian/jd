package com.jd.mallcoo.custom.pojo.mongo.custom.wuyue;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 吾悦月租车车主车辆信息
 * @Autor： ygm
 * @date： 2022/1/10
 * @description：吾悦月租车车主车辆信息
 */
@Document(collection = "WYCarOwnerInfo")
public class WYCarOwnerInfo extends BaseMallIdEntity {
    /**
     * 车牌颜色
     * 1:蓝牌
     * 2：黄牌
     * 3：绿牌
     */
    @Field(value = "PlateColor")
    private  Integer plateColor;
    /**
     * 用户id
     */
    @Field(value = "UserId")
    private Long userId;

    /**
     * 用户昵称
     */
    @Field(value = "UserNickName")
    private String userNickName;

    /**
     * 手机号
     */
    @Field(value = "Phone")
    private String phone;

    /**
     * 车主姓名
     */
    @Field(value = "CarOwnerName")
    private String carOwnerName;

    /**
     * 车主手机号
     */
    @Field(value = "CarOwnerPhone")
    private String carOwnerPhone;

    /**
     * 车主类型
     */
    @Field(value = "CarOwnerType")
    private Integer carOwnerType;

    /**
     * 车牌号
     */
    @Field(value = "CarNum")
    private String carNum;

    /**
     * 绑定状态
     */
    @Field(value = "BindStatus")
    private Integer bindStatus;

    /**
     * 绑定时间
     */
    @Field(value = "BindTime")
    private LocalDateTime bindTime;

    /**
     * 解绑时间
     */
    @Field(value = "UnBindTime")
    private LocalDateTime unBindTime;

    /**
     * 解绑人员
     */
    @Field(value = "UnBindName")
    private String unBindName;

    /**
     * 行驶证复印件
     */
    @Field(value = "DrivingLicenseList")
    private List<String> drivingLicenseList;

    /**
     * 车辆保险复印件
     */
    @Field(value = "VehicleInsuranceList")
    private List<String> vehicleInsuranceList;

    /**
     * 收费标准
     */
    @Field(value = "ChargingStandardList")
    private List<String> chargingStandardList;

    /**
     * 身份证复印件
     */
    @Field(value = "IdentityCardList")
    private List<String> identityCardList;

    /**
     * 员工证
     */
    @Field(value = "EmployeeCardList")
    private List<String> employeeCardList;

    /**
     * 房产证复印件
     */
    @Field(value = "HouseLicenseList")
    private List<String> houseLicenseList;

    /**
     * 营业执照复印件
     */
    @Field(value = "BusinessLicenseList")
    private List<String> businessLicenseList;

    /**
     * 租赁合同复印件
     */
    @Field(value = "LeaseContractList")
    private List<String> leaseContractList;

    /**
     * 结婚证复印件
     */
    @Field(value = "MarriageCertificateList")
    private List<String> marriageCertificateList;
    /**
     * 店员员工证
     */
    @Field(value = "ShopEmployeeCardList")
    private List<String> shopEmployeeCardList;

    public Integer getPlateColor() {
        return plateColor;
    }

    public void setPlateColor(Integer plateColor) {
        this.plateColor = plateColor;
    }


    public List<String> getShopEmployeeCardList() {
        return shopEmployeeCardList;
    }

    public void setShopEmployeeCardList(List<String> shopEmployeeCardList) {
        this.shopEmployeeCardList = shopEmployeeCardList;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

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

    public String getCarNum() {
        return carNum;
    }

    public void setCarNum(String carNum) {
        this.carNum = carNum;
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
