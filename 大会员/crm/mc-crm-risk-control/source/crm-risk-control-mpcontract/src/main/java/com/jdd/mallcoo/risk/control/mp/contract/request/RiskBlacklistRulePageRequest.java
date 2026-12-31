package com.jdd.mallcoo.risk.control.mp.contract.request;

import com.jdd.mallcoo.risk.control.common.PageParam;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotNull;

@ApiModel
public class RiskBlacklistRulePageRequest extends PageParam {
    /**
     * 集团ID
     */
    @NotNull
    @Min(1)
    @ApiModelProperty(value = "集团ID")
    private Long groupId;

    /**
     * 项目ID
     */
    @ApiModelProperty(value = "项目ID")
    private Long projectId;

    /**
     * 筛选的时候选择的项目ID
     */
    @ApiModelProperty(value = "筛选的时候选择的项目ID")
    private Long selectProjectId;

    /**
     * 名称
     */
    @ApiModelProperty(value = "名称")
    private String ruleName;

    /**
     * 创建方： 1:代表集团，2:代表项目
     */
    @ApiModelProperty(value = "创建方： 1:代表集团，2:代表项目")
    private Integer createrType;
    /**
     * 规则层级 1:代表集团，2:代表项目
     */
    @ApiModelProperty(value = "规则层级 1:代表集团，2:代表项目")
    private Integer ruleType;

    /**
     * 黑名单限制规则 0：未设置，1：禁止开卡，2：禁止增加积分（消费），3：禁止增加积分（其他），4：禁止使用积分，5：积分需要审核
     */
    @ApiModelProperty(value = "黑名单限制规则 0：未设置，1：禁止开卡，2：禁止增加积分（消费），3：禁止增加积分（其他），4：禁止使用积分，5：积分需要审核")
    private Integer blackRuleList;

    /**
     * 逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除
     */
    @ApiModelProperty(value = "逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除")
    private Integer bizStatus;

    public Long getSelectProjectId() {
        return selectProjectId;
    }

    public void setSelectProjectId(Long selectProjectId) {
        this.selectProjectId = selectProjectId;
    }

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

    public String getRuleName() {
        return ruleName;
    }

    public void setRuleName(String ruleName) {
        this.ruleName = ruleName;
    }

    public Integer getCreaterType() {
        return createrType;
    }

    public void setCreaterType(Integer createrType) {
        this.createrType = createrType;
    }

    public Integer getRuleType() {
        return ruleType;
    }

    public void setRuleType(Integer ruleType) {
        this.ruleType = ruleType;
    }

    public Integer getBlackRuleList() {
        return blackRuleList;
    }

    public void setBlackRuleList(Integer blackRuleList) {
        this.blackRuleList = blackRuleList;
    }

    public Integer getBizStatus() {
        return bizStatus;
    }

    public void setBizStatus(Integer bizStatus) {
        this.bizStatus = bizStatus;
    }
}
