package com.jdd.mallcoo.risk.control.mp.contract.response.dto;

import com.jdd.mallcoo.crm.risk.control.enums.SensitiveTypeEnum;
import com.jdd.mallcoo.risk.control.common.annotations.Desensitized;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-12-03
 */
@ApiModel
public class RiskUserAuditHistoryDTO extends DTOBase {
    /**
     * 集团ID
     */
    @ApiModelProperty(value = "集团ID")
    private Long groupId;

    /**
     * 项目ID
     */
    @ApiModelProperty(value = "项目ID")
    private Long projectId;

    /**
     * 项目名称
     */
    @ApiModelProperty(value = "项目名称")
    private String projectName;

    /**
     * 用户ID
     */
    @ApiModelProperty(value = "用户ID")
    private Long userId;

    /**
     * 手机号
     */
    @ApiModelProperty(value = "手机号")
    @Desensitized(SensitiveTypeEnum.MOBILE_PHONE)
    private String mobile;

    /**
     * 标记类型 0：未设置，1：异常用户风控，2：IMS系统判定，3：其他
     */
    @ApiModelProperty(value = "标记类型 0：未设置，1：异常用户风控，2：IMS系统判定，3：其他")
    private Integer riskType;

    /**
     * 标记时间
     */
    @ApiModelProperty(value = "标记时间")
    private LocalDateTime riskTime;

    /**
     * 标记原因
     */
    @ApiModelProperty(value = "标记原因")
    private String riskReason;

    /**
     * 异常行为信息
     */
    @ApiModelProperty(value = "异常行为信息")
    private List<RiskConsumeDTO> riskConsumeList;

    /**
     * 处理状态 0：未设置，1：待处理，2：已处理
     */
    @ApiModelProperty(value = "处理状态 0：未设置，1：待处理，2：已处理")
    private Integer processStatus;

    /**
     * 处理结果 0：未设置，1：暂不处置，2：标记为白名单，3：标记为黑名单
     */
    @ApiModelProperty(value = "处理结果 0：未设置，1：暂不处置，2：标记为白名单，3：标记为黑名单")
    private Integer processResult;

    /**
     * 处理人ID
     */
    @ApiModelProperty(value = "处理人ID")
    private Long processorId;

    /**
     * 处理人
     */
    @ApiModelProperty(value = "处理人")
    private String processor;

    /**
     * 处理时间
     */
    @ApiModelProperty(value = "处理时间")
    private LocalDateTime processTime;

    /**
     * 处理备注
     */
    @ApiModelProperty(value = "处理备注")
    private String processRemark;

    public Long getGroupId() {
        return groupId;
    }

    public void setGroupId(Long groupId) {
        this.groupId = groupId;
    }

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }

    public String getProjectName() {
        return projectName;
    }

    public void setProjectName(String projectName) {
        this.projectName = projectName;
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

    public Integer getRiskType() {
        return riskType;
    }

    public void setRiskType(Integer riskType) {
        this.riskType = riskType;
    }

    public LocalDateTime getRiskTime() {
        return riskTime;
    }

    public void setRiskTime(LocalDateTime riskTime) {
        this.riskTime = riskTime;
    }

    public String getRiskReason() {
        return riskReason;
    }

    public void setRiskReason(String riskReason) {
        this.riskReason = riskReason;
    }

    public List<RiskConsumeDTO> getRiskConsumeList() {
        return riskConsumeList;
    }

    public void setRiskConsumeList(List<RiskConsumeDTO> riskConsumeList) {
        this.riskConsumeList = riskConsumeList;
    }

    public Integer getProcessStatus() {
        return processStatus;
    }

    public void setProcessStatus(Integer processStatus) {
        this.processStatus = processStatus;
    }

    public Integer getProcessResult() {
        return processResult;
    }

    public void setProcessResult(Integer processResult) {
        this.processResult = processResult;
    }

    public Long getProcessorId() {
        return processorId;
    }

    public void setProcessorId(Long processorId) {
        this.processorId = processorId;
    }

    public String getProcessor() {
        return processor;
    }

    public void setProcessor(String processor) {
        this.processor = processor;
    }

    public LocalDateTime getProcessTime() {
        return processTime;
    }

    public void setProcessTime(LocalDateTime processTime) {
        this.processTime = processTime;
    }

    public String getProcessRemark() {
        return processRemark;
    }

    public void setProcessRemark(String processRemark) {
        this.processRemark = processRemark;
    }
}
