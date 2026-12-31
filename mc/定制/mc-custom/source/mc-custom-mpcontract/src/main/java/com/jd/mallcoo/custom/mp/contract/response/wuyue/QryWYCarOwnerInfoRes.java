package com.jd.mallcoo.custom.mp.contract.response.wuyue;

import com.jd.mallcoo.custom.common.annotations.ExcelAttribute;
import com.jd.mallcoo.custom.mp.contract.base.BaseDto;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @Autor： ygm
 * @date： 2022/1/12
 * @description：车主信息
 */
public class QryWYCarOwnerInfoRes extends BaseDto {

    @ExcelAttribute(order = 1, headerName = "列表编号")
    public Long exportId;

    /**
     * 商场ID
     */
    @ExcelAttribute(order = 2, headerName = "商场ID")
    @ApiModelProperty(value = "商场ID")
    public Long mallid;

    /**
     * 用户id
     */
    @ApiModelProperty("用户id")
    @ExcelAttribute(order = 3, headerName = "用户id")
    private Long userId;

    /**
     * 车主姓名
     */
    @ApiModelProperty("车主姓名")
    @ExcelAttribute(order = 6, headerName = "车主姓名")
    private String carOwnerName;

    /**
     * 车主手机号
     */
    @ApiModelProperty("车主手机号")
    @ExcelAttribute(order = 7, headerName = "车主手机号")
    private String carOwnerPhone;

    /**
     * 车主类型
     */
    @ApiModelProperty("车主类型")
    private Integer carOwnerType;

    /**
     * 车主类型字符串
     */
    @ApiModelProperty("车主类型字符串")
    @ExcelAttribute(order = 8, headerName = "车主类型")
    private String carOwnerTypeStr;

    /**
     * 车牌号
     */
    @ApiModelProperty("车牌号")
    @ExcelAttribute(order = 9, headerName = "车牌号")
    private String carNum;

    /**
     * 用户昵称
     */
    @ApiModelProperty(value = "用户昵称")
    @ExcelAttribute(order = 4, headerName = "用户昵称")
    private String userNickName;

    /**
     * 手机号
     */
    @ApiModelProperty(value = "手机号")
    @ExcelAttribute(order = 5, headerName = "手机号")
    private String phone;

    /**
     * 绑定状态
     */
    @ApiModelProperty(value = "绑定状态")
    private Integer bindStatus;

    /**
     * 绑定状态字符串
     */
    @ApiModelProperty(value = "绑定状态字符串")
    @ExcelAttribute(order = 10, headerName = "绑定状态")
    private String bindStatusStr;

    /**
     * 绑定时间
     */
    @ApiModelProperty(value = "绑定时间")
    @ExcelAttribute(order = 11, headerName = "绑定时间", dateTimeFormatString = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime bindTime;

    /**
     * 解绑时间
     */
    @ApiModelProperty(value = "解绑时间")
    @ExcelAttribute(order = 12, headerName = "解绑时间", dateTimeFormatString = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime unBindTime;

    /**
     * 解绑人员
     */
    @ApiModelProperty(value = "解绑人员")
    @ExcelAttribute(order = 13, headerName = "解绑人员")
    private String unBindName;
    /**
     * 车牌颜色
     * 1:蓝牌
     * 2：黄牌
     * 3：绿牌
     */
    private  Integer plateColor;

    @ExcelAttribute(order = 14, headerName = "车牌颜色")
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

    /**
     * 店员员工证
     */
    @ApiModelProperty(value = "店员员工证")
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

    public Long getExportId() {
        return exportId;
    }

    public void setExportId(Long exportId) {
        this.exportId = exportId;
    }

    public Long getMallid() {
        return mallid;
    }

    public void setMallid(Long mallid) {
        this.mallid = mallid;
    }

    public String getBindStatusStr() {
        return bindStatusStr;
    }

    public void setBindStatusStr(String bindStatusStr) {
        this.bindStatusStr = bindStatusStr;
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

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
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

    public String getCarOwnerTypeStr() {
        return carOwnerTypeStr;
    }

    public void setCarOwnerTypeStr(String carOwnerTypeStr) {
        this.carOwnerTypeStr = carOwnerTypeStr;
    }

    public String getCarNum() {
        return carNum;
    }

    public void setCarNum(String carNum) {
        this.carNum = carNum;
    }
}
