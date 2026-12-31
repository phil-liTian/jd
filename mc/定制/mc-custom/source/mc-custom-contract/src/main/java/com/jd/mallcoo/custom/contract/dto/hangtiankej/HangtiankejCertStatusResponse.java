package com.jd.mallcoo.custom.contract.dto.hangtiankej;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 认证状态响应（通用）
 * @author JoyCode
 * @date 2025-03-06
 */
@ApiModel(description = "认证状态响应")
public class HangtiankejCertStatusResponse {

    @ApiModelProperty(value = "认证ID")
    private String certId;

    @ApiModelProperty(value = "认证状态: 0-待审核, 1-认证中, 2-已通过, 3-未通过")
    private Integer certStatus;

    @ApiModelProperty(value = "认证状态描述")
    private String certStatusDesc;

    @ApiModelProperty(value = "申请时间")
    private String applyTime;

    @ApiModelProperty(value = "审核时间")
    private String auditTime;

    @ApiModelProperty(value = "审核备注")
    private String auditRemark;

    public String getCertId() {
        return certId;
    }

    public void setCertId(String certId) {
        this.certId = certId;
    }

    public Integer getCertStatus() {
        return certStatus;
    }

    public void setCertStatus(Integer certStatus) {
        this.certStatus = certStatus;
    }

    public String getCertStatusDesc() {
        return certStatusDesc;
    }

    public void setCertStatusDesc(String certStatusDesc) {
        this.certStatusDesc = certStatusDesc;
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