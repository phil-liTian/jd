package com.jd.mallcoo.custom.mp.contract.dto.wuyue;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.mp.contract.base.BaseDto;

import java.time.LocalDateTime;
import java.util.List;

public class ApplicationCopyListResponse extends BaseDto {

    private Long mallid;
    private String mallName;

    private WYCarOwnerInfo wyCarOwnerInfo;


    private Long targetMallId;

    private String targetMallName;


    private String formId;

    /**
     * 生效日期
     */

    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime effectiveDate;

    /**
     * 失效日期
     */

    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime invalidDate;

    /**
     * 用户组ID
     */

    private Long userGroupId;

    /**
     * 用户组
     */

    private String userGroup;

    /**
     * 包月规则ID
     */

    private Long monthlyRuleId;

    /**
     * 包月规则
     */

    private String monthlyRule;

    private Boolean syncResult;

    private String syncMsg;

    public Long getMallid() {
        return mallid;
    }

    public void setMallid(Long mallid) {
        this.mallid = mallid;
    }

    public String getMallName() {
        return mallName;
    }

    public void setMallName(String mallName) {
        this.mallName = mallName;
    }

    public WYCarOwnerInfo getWyCarOwnerInfo() {
        return wyCarOwnerInfo;
    }

    public void setWyCarOwnerInfo(WYCarOwnerInfo wyCarOwnerInfo) {
        this.wyCarOwnerInfo = wyCarOwnerInfo;
    }

    public Long getTargetMallId() {
        return targetMallId;
    }

    public void setTargetMallId(Long targetMallId) {
        this.targetMallId = targetMallId;
    }

    public String getTargetMallName() {
        return targetMallName;
    }

    public void setTargetMallName(String targetMallName) {
        this.targetMallName = targetMallName;
    }

    public String getFormId() {
        return formId;
    }

    public void setFormId(String formId) {
        this.formId = formId;
    }

    public LocalDateTime getEffectiveDate() {
        return effectiveDate;
    }

    public void setEffectiveDate(LocalDateTime effectiveDate) {
        this.effectiveDate = effectiveDate;
    }

    public LocalDateTime getInvalidDate() {
        return invalidDate;
    }

    public void setInvalidDate(LocalDateTime invalidDate) {
        this.invalidDate = invalidDate;
    }

    public Long getUserGroupId() {
        return userGroupId;
    }

    public void setUserGroupId(Long userGroupId) {
        this.userGroupId = userGroupId;
    }

    public String getUserGroup() {
        return userGroup;
    }

    public void setUserGroup(String userGroup) {
        this.userGroup = userGroup;
    }

    public Long getMonthlyRuleId() {
        return monthlyRuleId;
    }

    public void setMonthlyRuleId(Long monthlyRuleId) {
        this.monthlyRuleId = monthlyRuleId;
    }

    public String getMonthlyRule() {
        return monthlyRule;
    }

    public void setMonthlyRule(String monthlyRule) {
        this.monthlyRule = monthlyRule;
    }

    public Boolean getSyncResult() {
        return syncResult;
    }

    public void setSyncResult(Boolean syncResult) {
        this.syncResult = syncResult;
    }

    public String getSyncMsg() {
        return syncMsg;
    }

    public void setSyncMsg(String syncMsg) {
        this.syncMsg = syncMsg;
    }

    public static class WYCarOwnerInfo extends BaseDto {
        private Long mallid;

        /**
         * 用户id
         */

        private Long userId;

        /**
         * 用户昵称
         */

        private String userNickName;

        /**
         * 手机号
         */

        private String phone;

        /**
         * 车主姓名
         */

        private String carOwnerName;

        /**
         * 车主手机号
         */

        private String carOwnerPhone;

        /**
         * 车主类型
         */

        private Integer carOwnerType;

        /**
         * 车牌号
         */

        private String carNum;

        /**
         * 绑定状态
         */

        private Integer bindStatus;

        /**
         * 绑定时间
         */

        @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
        private LocalDateTime bindTime;

        /**
         * 解绑时间
         */

        @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
        private LocalDateTime unBindTime;

        /**
         * 解绑人员
         */

        private String unBindName;

        /**
         * 行驶证复印件
         */

        private List<String> drivingLicenseList;

        /**
         * 车辆保险复印件
         */

        private List<String> vehicleInsuranceList;

        /**
         * 收费标准
         */

        private List<String> chargingStandardList;

        /**
         * 身份证复印件
         */

        private List<String> identityCardList;

        /**
         * 员工证
         */

        private List<String> employeeCardList;

        /**
         * 房产证复印件
         */

        private List<String> houseLicenseList;

        /**
         * 营业执照复印件
         */

        private List<String> businessLicenseList;

        /**
         * 租赁合同复印件
         */

        private List<String> leaseContractList;

        /**
         * 结婚证复印件
         */

        private List<String> marriageCertificateList;
        /**
         * 店员员工证
         */

        private List<String> shopEmployeeCardList;

        public Long getMallid() {
            return mallid;
        }

        public void setMallid(Long mallid) {
            this.mallid = mallid;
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

        public List<String> getShopEmployeeCardList() {
            return shopEmployeeCardList;
        }

        public void setShopEmployeeCardList(List<String> shopEmployeeCardList) {
            this.shopEmployeeCardList = shopEmployeeCardList;
        }
    }
}
