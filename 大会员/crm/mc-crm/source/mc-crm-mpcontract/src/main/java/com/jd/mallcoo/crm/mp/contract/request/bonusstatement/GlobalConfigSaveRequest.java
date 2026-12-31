package com.jd.mallcoo.crm.mp.contract.request.bonusstatement;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotNull;
import java.math.BigDecimal;
import java.time.LocalDate;

/**
 * @author zhongjianxian
 * @date 2023-03-14
 */
@ApiModel("保存全局配置请求参数类")
public class GlobalConfigSaveRequest {
    /**
     * 集团ID
     */
    @NotNull
    @Min(1)
    @ApiModelProperty(value = "集团ID", required = true)
    private Long groupId;
    /**
     * 会员池ID
     */
    @NotNull
    @Min(1)
    @ApiModelProperty(value = "会员池ID", required = true)
    private Long bonusPoolId;
    /**
     * 项目ID
     */
    @NotNull
    @ApiModelProperty(value = "项目ID", required = true)
    private Long projectId;
    /**
     * 主键id
     */
    @ApiModelProperty(value = "主键ID")
    private Long id;
    /**
     * 积分价值,一积分价值多少元，不支持输入负数，小数位支持到5位
     */
    @NotNull
    @ApiModelProperty(value = "积分价值,一积分价值多少元，不支持输入负数，小数位支持到5位", required = true)
    private BigDecimal bonusValue;
    /**
     * CRM类型 2|crm2.0 3|crm3.0
     */
    @ApiModelProperty(value = "CRM类型 2|crm2.0 3|crm3.0", required = true)
    private Long crmType;
    /**
     * 初期积分结算截止日, 仅第一次保存全局配置时生效
     */
    @ApiModelProperty(value = "初期积分结算截止日, 仅第一次保存全局配置时生效")
    private LocalDate firstIssueEndTime;
    /**
     * 账单结算日,正整数
     */
    @NotNull
    @Min(0)
    @ApiModelProperty(value = "账单结算日,正整数", required = true)
    private Integer statementDate;

    public Long getGroupId() {
        return groupId;
    }

    public void setGroupId(Long groupId) {
        this.groupId = groupId;
    }

    public Long getBonusPoolId() {
        return bonusPoolId;
    }

    public void setBonusPoolId(Long bonusPoolId) {
        this.bonusPoolId = bonusPoolId;
    }

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public BigDecimal getBonusValue() {
        return bonusValue;
    }

    public void setBonusValue(BigDecimal bonusValue) {
        this.bonusValue = bonusValue;
    }

    public Long getCrmType() {
        return crmType;
    }

    public void setCrmType(Long crmType) {
        this.crmType = crmType;
    }

    public LocalDate getFirstIssueEndTime() {
        return firstIssueEndTime;
    }

    public void setFirstIssueEndTime(LocalDate firstIssueEndTime) {
        this.firstIssueEndTime = firstIssueEndTime;
    }

    public Integer getStatementDate() {
        return statementDate;
    }

    public void setStatementDate(Integer statementDate) {
        this.statementDate = statementDate;
    }
}
