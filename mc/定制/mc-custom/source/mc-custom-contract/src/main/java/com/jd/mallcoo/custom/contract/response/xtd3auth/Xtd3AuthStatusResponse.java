package com.jd.mallcoo.custom.contract.response.xtd3auth;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

/**
 * 新天地V3 社区身份认证 — 认证状态响应
 *
 * 状态枚举：0=未认证 1=审核中 2=已认证 3=已拒绝
 */
public class Xtd3AuthStatusResponse {

    @JsonProperty("authType")
    @ApiModelProperty(value = "认证类型：ruianOwner=瑞安业主, ruianOffice=瑞安办公, nearbyOffice=周边办公")
    private String authType;

    @JsonProperty("status")
    @ApiModelProperty(value = "认证状态：0=未认证 1=审核中 2=已认证 3=已拒绝")
    private Integer status;

    @JsonProperty("rejectReason")
    @ApiModelProperty(value = "拒绝原因（status=3 时有值）")
    private String rejectReason;

    @JsonProperty("userName")
    @ApiModelProperty(value = "用户名")
    private String userName;

    @JsonProperty("companyName")
    @ApiModelProperty(value = "公司名称")
    private String companyName;

    @JsonProperty("officeBuilding")
    @ApiModelProperty(value = "办公楼宇")
    private String officeBuilding;

    @JsonProperty("cardImage")
    @ApiModelProperty(value = "名片图片URL")
    private String cardImage;

    @JsonProperty("applyTime")
    @ApiModelProperty(value = "申请时间")
    private String applyTime;

    @JsonProperty("auditTime")
    @ApiModelProperty(value = "审核时间")
    private String auditTime;

    public String getAuthType() { return authType; }
    public void setAuthType(String authType) { this.authType = authType; }
    public Integer getStatus() { return status; }
    public void setStatus(Integer status) { this.status = status; }
    public String getRejectReason() { return rejectReason; }
    public void setRejectReason(String rejectReason) { this.rejectReason = rejectReason; }
    public String getUserName() { return userName; }
    public void setUserName(String userName) { this.userName = userName; }
    public String getCompanyName() { return companyName; }
    public void setCompanyName(String companyName) { this.companyName = companyName; }
    public String getOfficeBuilding() { return officeBuilding; }
    public void setOfficeBuilding(String officeBuilding) { this.officeBuilding = officeBuilding; }
    public String getCardImage() { return cardImage; }
    public void setCardImage(String cardImage) { this.cardImage = cardImage; }
    public String getApplyTime() { return applyTime; }
    public void setApplyTime(String applyTime) { this.applyTime = applyTime; }
    public String getAuditTime() { return auditTime; }
    public void setAuditTime(String auditTime) { this.auditTime = auditTime; }
}
