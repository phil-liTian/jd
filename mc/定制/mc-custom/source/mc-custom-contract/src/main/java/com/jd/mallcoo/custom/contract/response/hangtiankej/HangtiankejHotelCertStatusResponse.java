package com.jd.mallcoo.custom.contract.response.hangtiankej;

import io.swagger.annotations.ApiModelProperty;

/**
 * 酒店认证状态响应
 * @author JoyCode
 * @date 2025-03-06
 */
public class HangtiankejHotelCertStatusResponse {

    @ApiModelProperty("认证ID")
    private Long certId;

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