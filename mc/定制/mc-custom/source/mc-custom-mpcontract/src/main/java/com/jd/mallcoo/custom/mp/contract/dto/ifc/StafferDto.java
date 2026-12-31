package com.jd.mallcoo.custom.mp.contract.dto.ifc;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2025-05-27
 */
public class StafferDto {

    /**
     * 离职时间
     */
    @JsonProperty("ResignTime")
    private LocalDateTime resignTime;
    /**
     * 用户id
     */
    @JsonProperty("UserId")
    private  long userId;
    /**
     * 员工卡号
     */
    @JsonProperty("StafferCardNo")
    private  String stafferCardNo;
    /**
     * 职员编号
     */
    @JsonProperty("StafferNo")
    private String stafferNo;

    /**
     * 职员姓名
     */
    @JsonProperty("StafferName")
    private String stafferName;

    /**
     * 公司名称
     */
    @JsonProperty("CompanyName")
    private  String companyName;
    /**
     * 部门机构
     */
    @JsonProperty("Department")
    private  String  department;

    /**
     * 性别（0：男，1：女）
     */
    @JsonProperty("Gender")
    private  Integer  gender;

    /**
     * 性别
     */
    @JsonProperty("GenderStr")
    private String genderStr;

    public String getGenderStr() {
        return genderStr;
    }

    /**
     * 职务
     */
    @JsonProperty("Position")
    private  String position;
    /**
     * 证件号码
     */
    @JsonProperty("IDCard")
    private  String iDCard;
    /**
     * 联系方式
     */
    @JsonProperty("Mobile")
    private String  mobile;
    /**
     * 生日
     */
    @JsonProperty("Birthday")
    private String birthday;

    /**
     *联系地址
     */
    @JsonProperty("Address")
    private  String address;
    /**
     * 备注
     */
    @JsonProperty("Remarks")
    private  String remarks;

    /**
     * 1.在职
     * 0：离职
     */
    @JsonProperty("DutyStatus")
    private  Integer dutyStatus;

    /**
     * 1.在职
     * 0：离职
     */
    @JsonProperty("DutyStatusStr")
    private  String dutyStatusStr;

    public String getDutyStatusStr() {
        return dutyStatusStr;
    }

    /**
     * 1.已认证
     * 0：未认证
     */
    @JsonProperty("AuthStatus")
    private  Integer authStatus;

    /**
     *更新时间
     */
    @JsonProperty("UpdateTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private  LocalDateTime updateTime;

    public LocalDateTime getUpdateTime() {
        return updateTime;
    }

    public void setUpdateTime(LocalDateTime updateTime) {
        this.updateTime = updateTime;
    }

    public LocalDateTime getResignTime() {
        return resignTime;
    }

    public void setResignTime(LocalDateTime resignTime) {
        this.resignTime = resignTime;
    }

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public String getStafferCardNo() {
        return stafferCardNo;
    }

    public void setStafferCardNo(String stafferCardNo) {
        this.stafferCardNo = stafferCardNo;
    }

    public String getStafferNo() {
        return stafferNo;
    }

    public void setStafferNo(String stafferNo) {
        this.stafferNo = stafferNo;
    }

    public String getStafferName() {
        return stafferName;
    }

    public void setStafferName(String stafferName) {
        this.stafferName = stafferName;
    }

    public String getCompanyName() {
        return companyName;
    }

    public void setCompanyName(String companyName) {
        this.companyName = companyName;
    }

    public String getDepartment() {
        return department;
    }

    public void setDepartment(String department) {
        this.department = department;
    }

    public Integer getGender() {
        return gender;
    }

    public void setGender(Integer gender) {
        this.gender = gender;
        if(this.gender!=null){
            switch (this.gender){
                case 0:
                    this.genderStr="男";
                    break;
                case 1:
                    this.genderStr="女";
                    break;
                default:
                    this.genderStr="";
                    break;
            }
        }
    }

    public String getPosition() {
        return position;
    }

    public void setPosition(String position) {
        this.position = position;
    }

    public String getiDCard() {
        return iDCard;
    }

    public void setiDCard(String iDCard) {
        this.iDCard = iDCard;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getBirthday() {
        return birthday;
    }

    public void setBirthday(String birthday) {
        this.birthday = birthday;
    }

    public String getAddress() {
        return address;
    }

    public void setAddress(String address) {
        this.address = address;
    }

    public String getRemarks() {
        return remarks;
    }

    public void setRemarks(String remarks) {
        this.remarks = remarks;
    }

    public Integer getDutyStatus() {
        return dutyStatus;
    }

    public void setDutyStatus(Integer dutyStatus) {
        this.dutyStatus = dutyStatus;
        if(this.dutyStatus!=null){
            switch (this.dutyStatus){
                case 0:
                    this.dutyStatusStr="离职";
                    break;
                case 1:
                    this.dutyStatusStr="在职";
                    break;
                default:
                    this.dutyStatusStr="";
                    break;
            }
        }
    }

    public Integer getAuthStatus() {
        return authStatus;
    }

    public void setAuthStatus(Integer authStatus) {
        this.authStatus = authStatus;
    }
}
