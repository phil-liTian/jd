package com.jd.mallcoo.custom.mp.contract.dto.huiju;

import com.alibaba.excel.annotation.ExcelIgnore;
import com.alibaba.excel.annotation.ExcelProperty;
import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.mp.contract.base.BaseDto;

import java.time.LocalDateTime;
public class HJEmployeeResponse extends BaseDto {

    @ExcelProperty("用户ID")
    private Long userId;

    @ExcelProperty("手机号")
    private String mobile;

    @ExcelProperty("姓名")
    private String userName;

    @ExcelProperty("邮箱")
    private String email;

    @ExcelProperty("办公楼")
    private String office;

    @ExcelProperty("公司")
    private String company;

    @ExcelIgnore
    private Integer status;

    @ExcelProperty("状态")
    private String statusStr;

    @ExcelProperty("审核意见")
    private String reviewComments;

    @ExcelProperty("审核人ID")
    private Long approvalerId;

    @ExcelProperty("审核人")
    private String approvaler;

    /**
     * 性别
     * 男
     * 女
     */
    @ExcelProperty("性别")
    private String gender;

    @ExcelIgnore
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime approvalTime;

    @ExcelProperty("审核时间")
    private String approvalTimeStr;

    public String getGender() {
        return gender;
    }

    public void setGender(String gender) {
        this.gender = gender;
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

    public LocalDateTime getApprovalTime() {
        return approvalTime;
    }

    public void setApprovalTime(LocalDateTime approvalTime) {
        this.approvalTime = approvalTime;
        if(approvalTime != null){
            this.approvalTimeStr = DateTimeUtil.getLocalDateTimeToStr(approvalTime, null);
        }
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

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
        // 根据状态值设置状态描述
        if(status != null){
            switch(status){
                case 0:
                    this.statusStr = "待审核";
                    break;
                case 1:
                    this.statusStr = "审核通过";
                    break;
                case -1:
                    this.statusStr = "驳回";
                    break;
                case -2:
                    this.statusStr = "解除绑定";
                    break;
                default:
                    this.statusStr = "未知状态";
            }
        }
    }

    public String getReviewComments() {
        return reviewComments;
    }

    public void setReviewComments(String reviewComments) {
        this.reviewComments = reviewComments;
    }

    public String getStatusStr() {
        return statusStr;
    }

    public void setStatusStr(String statusStr) {
        this.statusStr = statusStr;
    }

    public String getApprovalTimeStr() {
        return approvalTimeStr;
    }

    public void setApprovalTimeStr(String approvalTimeStr) {
        this.approvalTimeStr = approvalTimeStr;
    }
}
