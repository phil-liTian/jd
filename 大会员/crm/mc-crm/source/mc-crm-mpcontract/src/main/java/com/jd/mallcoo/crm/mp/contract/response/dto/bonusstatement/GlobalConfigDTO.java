package com.jd.mallcoo.crm.mp.contract.response.dto.bonusstatement;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;

/**
 * @author zhongjianxian
 * @date 2023-03-14
 */
@ApiModel("全局配置Dto")
public class GlobalConfigDTO {
    /**
     * 集团ID
     */
    @ApiModelProperty("集团ID")
    private Long groupId;
    /**
     * 会员池ID
     */
    @ApiModelProperty("会员池ID")
    private Long bonusPoolId;
    /**
     * 项目ID
     */
    @ApiModelProperty("项目ID")
    private Long projectId;
    /**
     * 主键id
     */
    @ApiModelProperty("主键id")
    private Long id;
    /**
     * 积分价值,一积分价值多少元，不支持输入负数，小数位支持到5位
     */
    @ApiModelProperty("积分价值,一积分价值多少元，不支持输入负数，小数位支持到5位")
    private BigDecimal bonusValue;
    /**
     * CRM类型 2|crm2.0 3|crm3.0
     */
    @ApiModelProperty(" CRM类型 2|crm2.0 3|crm3.0")
    private Integer crmType;
    /**
     * 账单结算日,正整数
     */
    @ApiModelProperty("账单结算日,正整数")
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

    public Integer getCrmType() {
        return crmType;
    }

    public void setCrmType(Integer crmType) {
        this.crmType = crmType;
    }

    public Integer getStatementDate() {
        return statementDate;
    }

    public void setStatementDate(Integer statementDate) {
        this.statementDate = statementDate;
    }
}
