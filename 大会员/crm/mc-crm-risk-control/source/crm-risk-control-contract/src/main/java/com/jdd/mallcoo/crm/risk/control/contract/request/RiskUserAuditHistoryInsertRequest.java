package com.jdd.mallcoo.crm.risk.control.contract.request;

import com.jd.mallcoo.framework.validators.annotation.InList;
import com.jd.mallcoo.framework.validators.annotation.IsMobile;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import org.hibernate.validator.constraints.Length;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotBlank;
import javax.validation.constraints.NotNull;
import java.time.LocalDateTime;
import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-12-03
 */
@ApiModel
public class RiskUserAuditHistoryInsertRequest {
    /**
     * 集团ID
     */
    @NotNull
    @Min(1)
    @ApiModelProperty(value = "集团ID", required = true)
    private Long groupId;

    /**
     * 项目ID
     */
    @NotNull
    @Min(1)
    @ApiModelProperty(value = "项目ID", required = true)
    private Long projectId;

    /**
     * 项目名称
     */
    @NotBlank
    @Length(max = 25)
    @ApiModelProperty(value = "项目名称", required = true)
    private String projectName;

    /**
     * 用户ID
     */
    @NotNull
    @Min(1)
    @ApiModelProperty(value = "用户ID", required = true)
    private Long userId;

    /**
     * 手机号
     */
    @NotBlank
//    @IsMobile
    @Length(max = 20)
    @ApiModelProperty(value = "手机号", required = true)
    private String mobile;

    /**
     * 标记类型 0：未设置，1：异常用户风控，2：IMS系统判定，3：其他
     */
    @NotNull
    @InList(value = {1, 2, 3})
    @ApiModelProperty(value = "标记类型 0：未设置，1：异常用户风控，2：IMS系统判定，3：其他", required = true)
    private Integer riskType;

    /**
     * 标记时间
     */
    @NotNull
    @ApiModelProperty(value = "标记时间", required = true)
    private LocalDateTime riskTime;

    /**
     * 标记原因
     */
    @NotBlank
    @Length(max = 150)
    @ApiModelProperty(value = "标记原因", required = true)
    private String riskReason;

    /**
     * 异常消费信息列表
     */
    @ApiModelProperty(value = "异常消费信息列表")
    private List<RiskConsumeRequest> riskConsumeList;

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

    public List<RiskConsumeRequest> getRiskConsumeList() {
        return riskConsumeList;
    }

    public void setRiskConsumeList(List<RiskConsumeRequest> riskConsumeList) {
        this.riskConsumeList = riskConsumeList;
    }
}
