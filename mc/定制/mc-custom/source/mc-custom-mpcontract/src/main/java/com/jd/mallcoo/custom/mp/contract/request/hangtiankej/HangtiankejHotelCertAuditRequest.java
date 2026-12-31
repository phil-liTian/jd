package com.jd.mallcoo.custom.mp.contract.request.hangtiankej;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.mp.contract.base.ICustomValidate;

import io.swagger.annotations.ApiModelProperty;

/**
 * 酒店认证审核请求
 * @author JoyCode
 * @date 2025-03-06
 */
public class HangtiankejHotelCertAuditRequest extends BaseMallIDRequest implements ICustomValidate {

    @ApiModelProperty(value = "审核ID", required = true)
    @JsonProperty("certId")
    private Long certId;

    @ApiModelProperty(value = "审核结果：0-通过，1-拒绝", required = true)
    @JsonProperty("auditResult")
    private Integer auditResult;

    @ApiModelProperty(value = "审核备注")
    @JsonProperty("auditRemark")
    private String auditRemark;

    @ApiModelProperty(value = "审核人ID", hidden = true)
    private Long auditorId;

    public Long getCertId() {
        return certId;
    }

    public void setCertId(Long certId) {
        this.certId = certId;
    }

    public Integer getAuditResult() {
        return auditResult;
    }

    public void setAuditResult(Integer auditResult) {
        this.auditResult = auditResult;
    }

    public String getAuditRemark() {
        return auditRemark;
    }

    public void setAuditRemark(String auditRemark) {
        this.auditRemark = auditRemark;
    }

    public Long getAuditorId() {
        return auditorId;
    }

    public void setAuditorId(Long auditorId) {
        this.auditorId = auditorId;
    }

    @Override
    public String validate() {
        if (certId == null) {
            return "审核ID不能为空";
        }
        if (auditResult == null || (auditResult != 0 && auditResult != 1)) {
            return "审核结果不能为空，且只能为0（通过）或1（拒绝）";
        }
        return null;
    }
}