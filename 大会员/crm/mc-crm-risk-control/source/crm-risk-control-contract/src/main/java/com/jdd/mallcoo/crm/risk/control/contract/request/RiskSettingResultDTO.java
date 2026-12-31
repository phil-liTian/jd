package com.jdd.mallcoo.crm.risk.control.contract.request;

import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;
import java.util.List;

public class RiskSettingResultDTO {
    /**
     * 主键
     */
    @ApiModelProperty(value="主键")
    private Long id;

    /**
     * 集团ID
     */
    @ApiModelProperty(value="集团ID")
    private Long groupId;

    /**
     * 超上限积分处理方式 0：未配置，1：消费积0分 其他驳回，2：进审核列表
     */
    @ApiModelProperty(value="超上限积分处理方式 0：未配置，1：消费积0分 其他驳回，2：进审核列表")
    private Integer bonusLimitSetting;

    /**
     * 异常积分处理方式 0：未配置，1：消费积0分 其他驳回，2：进审核列表
     */
    @ApiModelProperty(value="异常积分处理方式 0：未配置，1：消费积0分 其他驳回，2：进审核列表")
    private Integer bonusRiskSetting;

    /**
     * 黑名单限制规则 0：未设置，1：禁止开卡，2：禁止增加积分（消费），3：禁止增加积分（其他），4：禁止使用积分，5：积分需要审核
     */
    @ApiModelProperty(value="黑名单限制规则 0：未设置，1：禁止开卡，2：禁止增加积分（消费），3：禁止增加积分（其他），4：禁止使用积分，5：积分需要审核")
    private List<Integer> blackRuleList;

    /**
     * 黑名单用户直接驳回规则 0：未设置，1：异常积分规则&积分上限规则
     */
    @ApiModelProperty(value="黑名单用户直接驳回规则 0：未设置，1：异常积分规则&积分上限规则")
    private List<Integer> blackRefuseRuleList;

    /**
     * 白名单不受限规则 0：未设置，1：异常积分规则&积分上限规则，2：异常用户规则
     */
    @ApiModelProperty(value="白名单不受限规则 0：未设置，1：异常积分规则&积分上限规则，2：异常用户规则")
    private List<Integer> whiteRuleList;

    /**
     * 项目ID
     */
    @ApiModelProperty(value="项目ID")
    private Long projectId;


    /**
     * 允许项目使用独立配置/使用项目独立配置：1代表是，0代表否
     */
    @ApiModelProperty(value="允许项目使用独立配置/使用项目独立配置：1代表是，0代表否")
    private Integer projectAloneSetting;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public Long getGroupId() {
        return groupId;
    }

    public void setGroupId(Long groupId) {
        this.groupId = groupId;
    }

    public Integer getBonusLimitSetting() {
        return bonusLimitSetting;
    }

    public void setBonusLimitSetting(Integer bonusLimitSetting) {
        this.bonusLimitSetting = bonusLimitSetting;
    }

    public Integer getBonusRiskSetting() {
        return bonusRiskSetting;
    }

    public void setBonusRiskSetting(Integer bonusRiskSetting) {
        this.bonusRiskSetting = bonusRiskSetting;
    }

    public List<Integer> getBlackRuleList() {
        return blackRuleList;
    }

    public void setBlackRuleList(List<Integer> blackRuleList) {
        this.blackRuleList = blackRuleList;
    }

    public List<Integer> getBlackRefuseRuleList() {
        return blackRefuseRuleList;
    }

    public void setBlackRefuseRuleList(List<Integer> blackRefuseRuleList) {
        this.blackRefuseRuleList = blackRefuseRuleList;
    }

    public List<Integer> getWhiteRuleList() {
        return whiteRuleList;
    }

    public void setWhiteRuleList(List<Integer> whiteRuleList) {
        this.whiteRuleList = whiteRuleList;
    }

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }

    public Integer getProjectAloneSetting() {
        return projectAloneSetting;
    }

    public void setProjectAloneSetting(Integer projectAloneSetting) {
        this.projectAloneSetting = projectAloneSetting;
    }
}
