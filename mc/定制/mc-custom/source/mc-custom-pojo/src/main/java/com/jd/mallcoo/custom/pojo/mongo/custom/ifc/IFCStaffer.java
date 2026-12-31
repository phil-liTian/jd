package com.jd.mallcoo.custom.pojo.mongo.custom.ifc;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2025-05-22
 */
@Document(collection = "IFCStaffer")
public class IFCStaffer extends BaseIDEntity {
    /**
     * 离职时间
     */
    @Field("ResignTime")
    private LocalDateTime resignTime;
    /**
     * 用户id
     */
    @Field("UserId")
    private  long userId;
    /**
     * 员工卡号
     */
    @Field("StafferCardNo")
    private  String stafferCardNo;
    /**
     * 职员编号
     */
    @Field("StafferNo")
    private String stafferNo;

    /**
     * 职员姓名
     */
    @Field("StafferName")
    private String stafferName;

    /**
     * 公司名称
     */
    @Field("CompanyName")
    private  String companyName;
    /**
     * 部门机构
     */
    @Field("Department")
    private  String  department;

    /**
     * 性别（0：男，1：女）
     */
    @Field("Gender")
    private  Integer  gender;
    /**
     * 职务
     */
    @Field("Position")
    private  String position;
    /**
     * 证件号码
     */
    @Field("IDCard")
    private  String iDCard;
    /**
     * 联系方式
     */
    @Field("Mobile")
    private String  mobile;
    /**
     * 生日
     */
    @Field("Birthday")
    private String birthday;

    /**
     *联系地址
     */
    @Field("Address")
    private  String address;
    /**
     * 备注
     */
    @Field("Remarks")
    private  String remarks;
    /**
     * 1.在职
     * 0：离职
     */
    @Field("DutyStatus")
    private  Integer dutyStatus;

    /**
     * 1.已认证
     * 0：未认证
     */
    @Field("AuthStatus")
    private  Integer authStatus;

    public Integer getAuthStatus() {
        return authStatus;
    }

    public void setAuthStatus(Integer authStatus) {
        this.authStatus = authStatus;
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
    }
}
