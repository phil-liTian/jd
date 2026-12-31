package com.jd.mallcoo.custom.contract.dto.hj;

import com.jd.mallcoo.custom.contract.base.BaseDto;

public class ApplyHJEmployeeResponse extends BaseDto {
    
    private Long userId;
    
    private String mobile;
    
    private String userName;
    
    private String email;
    
    private String office;
    
    private String company;
    /**
     * 0：未审核
     * 1：审核通过
     * -1:驳回
     */
    
    private Integer status;
    /**
     * 审核意见
     */
    
    private String reviewComments;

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
}
