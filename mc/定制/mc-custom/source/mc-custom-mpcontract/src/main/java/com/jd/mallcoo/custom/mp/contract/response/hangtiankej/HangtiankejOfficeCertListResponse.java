package com.jd.mallcoo.custom.mp.contract.response.hangtiankej;

import io.swagger.annotations.ApiModelProperty;

/**
 * 写字楼认证列表响应
 * @author JoyCode
 * @date 2025-03-10
 */
public class HangtiankejOfficeCertListResponse {

    @ApiModelProperty("认证ID")
    private Long certId;

    @ApiModelProperty("用户ID")
    private Long userId;

    @ApiModelProperty("用户姓名")
    private String userName;

    @ApiModelProperty("手机号")
    private String mobile;

    @ApiModelProperty("认证状态：0-待审核，2-已通过，3-已拒绝")
    private Integer status;

    @ApiModelProperty("申请时间")
    private String applyTime;

    @ApiModelProperty("审核时间")
    private String auditTime;

    @ApiModelProperty("审核备注")
    private String auditRemark;

    public Long getCertId() {
        return certId;
    }

    public void setCertId(Long certId) {
        this.certId = certId;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public String getUserName() {
        return userName;
    }

    public void setUserName(String userName) {
        this.userName = userName;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public String getApplyTime() {
        return applyTime;
    }

    public void setApplyTime(String applyTime) {
        this.applyTime = applyTime;
    }

    public String getAuditTime() {
        return auditTime;
    }

    public void setAuditTime(String auditTime) {
        this.auditTime = auditTime;
    }

    public String getAuditRemark() {
        return auditRemark;
    }

    public void setAuditRemark(String auditRemark) {
        this.auditRemark = auditRemark;
    }
}