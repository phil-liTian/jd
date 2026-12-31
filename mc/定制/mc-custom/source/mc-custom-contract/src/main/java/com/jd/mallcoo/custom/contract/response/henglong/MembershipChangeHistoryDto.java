package com.jd.mallcoo.custom.contract.response.henglong;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

public class MembershipChangeHistoryDto {

    /**
     * 申请Id
     */
    @ApiModelProperty(value = "申请Id")
    @JsonProperty("ApplyId")
    private String applyId;

    /**
     * 申请时间
     */
    @ApiModelProperty(value = "申请时间，格式：yyyy-MM-dd HH:mm:ss")
    @JsonProperty("ApplyTime")
    private String applyTime;

    /**
     * 审核状态
     */
    @ApiModelProperty(value = "审核状态（状态  1待审批 2审批通过 3已驳回 4 无需审批）")
    @JsonProperty("AuditStatus")
    private Integer auditStatus;

    /**
     * 审核意见
     */
    @ApiModelProperty(value = "审核意见")
    @JsonProperty("AuditOpinion")
    private String auditOpinion;

    /**
     * 执行状态
     */
    @ApiModelProperty(value = "执行状态（0：待执行  100：执行中  200：执行成功 300：执行失败）")
    @JsonProperty("ExecuteStatus")
    private Integer executeStatus;

    /**
     * 执行时间
     */
    @ApiModelProperty(value = "执行时间，格式：yyyy-MM-dd HH:mm:ss")
    @JsonProperty("ExecuteTime")
    private String executeTime;

    /**
     * 变更前商场编号
     */
    @ApiModelProperty(value = "变更前商场编号")
    @JsonProperty("MallId")
    private String mallId;

    /**
     * 变更前商场名称
     */
    @ApiModelProperty(value = "变更前商场名称")
    @JsonProperty("MallName")
    private String mallName;

    /**
     * 变更后商场编号
     */
    @ApiModelProperty(value = "变更后商场编号")
    @JsonProperty("TargetMallId")
    private String targetMallId;

    /**
     * 变更后商场名称
     */
    @ApiModelProperty(value = "变更后商场名称")
    @JsonProperty("TargetMallName")
    private String targetMallName;

    public String getAuditOpinion() {
        return auditOpinion;
    }

    public void setAuditOpinion(String auditOpinion) {
        this.auditOpinion = auditOpinion;
    }

    public String getApplyId() {
        return applyId;
    }

    public void setApplyId(String applyId) {
        this.applyId = applyId;
    }

    public String getApplyTime() {
        return applyTime;
    }

    public void setApplyTime(String applyTime) {
        this.applyTime = applyTime;
    }

    public Integer getAuditStatus() {
        return auditStatus;
    }

    public void setAuditStatus(Integer auditStatus) {
        this.auditStatus = auditStatus;
    }

    public Integer getExecuteStatus() {
        return executeStatus;
    }

    public void setExecuteStatus(Integer executeStatus) {
        this.executeStatus = executeStatus;
    }

    public String getExecuteTime() {
        return executeTime;
    }

    public void setExecuteTime(String executeTime) {
        this.executeTime = executeTime;
    }

    public String getMallId() {
        return mallId;
    }

    public void setMallId(String mallId) {
        this.mallId = mallId;
    }

    public String getMallName() {
        return mallName;
    }

    public void setMallName(String mallName) {
        this.mallName = mallName;
    }

    public String getTargetMallId() {
        return targetMallId;
    }

    public void setTargetMallId(String targetMallId) {
        this.targetMallId = targetMallId;
    }

    public String getTargetMallName() {
        return targetMallName;
    }

    public void setTargetMallName(String targetMallName) {
        this.targetMallName = targetMallName;
    }
}