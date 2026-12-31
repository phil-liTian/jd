package com.jd.mallcoo.custom.pojo.mongo.custom.hj.employeeCertification;

import com.jd.mallcoo.auto.annotation.AutoRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.BusinessLongEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

@Document(collection = "HJEmployee")
@AutoRepository
public class HJEmployee extends BusinessLongEntity {
    @Field("UserId")
    private Long userId;
    @Field("Mobile")
    private String mobile;
    @Field("UserName")
    private String userName;
    @Field("Email")
    private String email;
    @Field("Office")
    private String office;
    @Field("Company")
    private String company;
    @Field("ApprovalerId")
    private Long approvalerId;
    @Field("Approvaler")
    private String approvaler;
    @Field("ApprovalTime")
    private LocalDateTime approvalTime;
    /**
     * 0：未审核
     * 1：审核通过
     * -1:驳回
     * -2:解除认证
     */
    @Field("Status")
    private Integer status;
    /**
     * 审核意见
     */
    @Field("ReviewComments")
    private String reviewComments;

    /**
     * 性别
     * 男
     * 女
     */
    @Field("Gender")
    private String gender;

    public String getGender() {
        return gender;
    }

    public void setGender(String gender) {
        this.gender = gender;
    }

    public LocalDateTime getApprovalTime() {
        return approvalTime;
    }

    public void setApprovalTime(LocalDateTime approvalTime) {
        this.approvalTime = approvalTime;
    }

    public Long getApprovalerId() {
        return approvalerId;
    }

    public void setApprovalerId(Long approvalerId) {
        this.approvalerId = approvalerId;
    }

    public String getApprovaler() {
        return approvaler;
    }

    public void setApprovaler(String approvaler) {
        this.approvaler = approvaler;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public String getReviewComments() {
        return reviewComments;
    }

    public void setReviewComments(String reviewComments) {
        this.reviewComments = reviewComments;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getUserName() {
        return userName;
    }

    public void setUserName(String userName) {
        this.userName = userName;
    }

    public String getEmail() {
        return email;
    }

    public void setEmail(String email) {
        this.email = email;
    }

    public String getOffice() {
        return office;
    }

    public void setOffice(String office) {
        this.office = office;
    }

    public String getCompany() {
        return company;
    }

    public void setCompany(String company) {
        this.company = company;
    }
}
