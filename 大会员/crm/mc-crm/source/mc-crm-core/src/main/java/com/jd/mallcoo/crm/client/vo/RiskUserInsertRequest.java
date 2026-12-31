package com.jd.mallcoo.crm.client.vo;

import com.jd.mallcoo.crm.openapi.contract.RiskConsumeRequest;
import com.jd.mallcoo.framework.validators.annotation.InList;
import org.hibernate.validator.constraints.Length;

import javax.validation.Valid;
import javax.validation.constraints.Min;
import javax.validation.constraints.NotBlank;
import javax.validation.constraints.NotNull;
import java.time.LocalDateTime;
import java.util.List;

/**
 * @author yuanchengman
 * @date 2020-12-22
 */
@Valid
public class RiskUserInsertRequest {
    /**
     * 集团ID
     */
    @Min(1)
    private Long groupId;

    /**
     * 项目ID
     */
    @NotNull
    @Min(1)
    private Long projectId;

    /**
     * 项目名称
     */
    @NotBlank
    @Length(max = 25)
    private String projectName;

    /**
     * 用户ID
     */
    @NotNull
    @Min(1)
    private Long userId;

    /**
     * 手机号
     */
    @NotBlank
    private String mobile;

    /**
     * 标记类型 0：未设置，1：异常用户风控，2：IMS系统判定，3：其他
     */
    @NotNull
    @InList(value = {1, 2, 3})
    private Integer riskType;

    /**
     * 标记时间
     */
    @NotNull
    private LocalDateTime riskTime;

    /**
     * 标记原因
     */
    @NotBlank
    @Length(max = 150)
    private String riskReason;

    /**
     * 异常消费信息列表
     */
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
