package com.jdd.mallcoo.risk.control.mp.contract.response.dto;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

/**
 * 风控基础设置
 *
 * @author YUANCHENGMAN
 * @date 2020-12-02
 */
@ApiModel
public class RiskSettingDTO extends DTOBase {
    /**
     * 集团ID
     */
    @ApiModelProperty(value = "集团ID")
    private Long groupId;

    /**
     * 超上限积分处理方式 0：未配置，1：消费积0分 其他驳回，2：进超上限审核列表
     */
    @ApiModelProperty(value = "超上限积分处理方式 0：未配置，1：消费积0分 其他驳回，2：进超上限审核列表")
    private Integer bonusLimitSetting;

    /**
     * 异常积分处理方式 0：未配置，1：消费积0分 其他驳回，2：进审核列表
     */
    @ApiModelProperty(value = "异常积分处理方式 0：未配置，1：消费积0分 其他驳回，2：进审核列表")
    private Integer bonusRiskSetting;

    /**
     * 黑名单限制规则 0：未设置，1：开卡，2：增加积分（消费），3：增加积分（其他），4：使用积分，5：积分需要审核
     */
    @ApiModelProperty(value = "黑名单限制规则 0：未设置，1：开卡，2：增加积分（消费），3：增加积分（其他），4：使用积分，5：积分需要审核")
    private List<Integer> blackRuleList;

    /**
     * 黑名单用户直接驳回规则 0：未设置，1：异常积分规则&积分上限规则
     */
    @ApiModelProperty(value = "黑名单用户直接驳回规则 0：未设置，1：异常积分规则&积分上限规则")
    private List<Integer> blackRefuseRuleList;

    /**
     * 白名单不受限规则 0：未设置，1：异常积分规则&积分上限规则，2：异常用户规则
     */
    @ApiModelProperty(value = "白名单不受限规则 0：未设置，1：异常积分规则&积分上限规则，2：异常用户规则")
    private List<Integer> whiteRuleList;

    /**
     * 允许项目使用独立配置/使用项目独立配置：1代表是，0代表否
     */
    @ApiModelProperty(value ="允许项目使用独立配置/使用项目独立配置：1代表是，0代表否")
    private Integer projectAloneSetting;

    /**
     * 允许项目使用独立配置/使用项目独立配置：1代表是，0代表否
     */
    @ApiModelProperty(value ="当项目层的时候，集团层是否允许项目使用独立配置：1代表是，0代表否")
    private Integer parentProjectAloneSetting;

    /**
     * 当项目层的时候,集团层异常积分处理方式 0：未配置，1：消费积0分 其他驳回，2：进审核列表
     */
    @ApiModelProperty(value = "当项目层的时候,集团层异常积分处理方式 0：未配置，1：消费积0分 其他驳回，2：进审核列表")
    private Integer parentBonusRiskSetting;

    /**
     * 消费积分超上限条件设置-以优先级最高的规则中积分额度上限进行剩余积分额度赋分：1代表是，0代表否
     */
    @ApiModelProperty(value = "消费积分超上限条件设置-以优先级最高的规则中积分额度上限进行剩余积分额度赋分：1代表是，0代表否")
    private Integer consBonusLimitSetting;

    /**
     * 消费积分超上限条件设置-以优先级最高的规则中积分额度上限进行剩余积分额度赋分：1代表是，0代表否
     */
    @ApiModelProperty(value = "当项目层的时候,集团层消费积分超上限条件设置-以优先级最高的规则中积分额度上限进行剩余积分额度赋分：1代表是，0代表否")
    private Integer parentConsBonusLimitSetting;

    /**
     * 允许项目添加限制子规则：1代表是，0代表否
     */
    @ApiModelProperty(value = "当项目层的时候允许项目使用独立配置：1代表是，0代表否")
    private Integer projectAddSubRules;

    /**
     * 允许项目添加限制子规则：1代表是，0代表否
     */
    @ApiModelProperty(value = "允许项目使用独立配置：1代表是，0代表否")
    private Integer parentProjectAddSubRules;

    public Integer getParentProjectAddSubRules() {
        return parentProjectAddSubRules;
    }

    public void setParentProjectAddSubRules(Integer parentProjectAddSubRules) {
        this.parentProjectAddSubRules = parentProjectAddSubRules;
    }

    public Integer getProjectAddSubRules() {
        return projectAddSubRules;
    }

    public void setProjectAddSubRules(Integer projectAddSubRules) {
        this.projectAddSubRules = projectAddSubRules;
    }

    public Integer getParentConsBonusLimitSetting() {
        return parentConsBonusLimitSetting;
    }

    public void setParentConsBonusLimitSetting(Integer parentConsBonusLimitSetting) {
        this.parentConsBonusLimitSetting = parentConsBonusLimitSetting;
    }

    public Integer getConsBonusLimitSetting() {
        return consBonusLimitSetting;
    }

    public void setConsBonusLimitSetting(Integer consBonusLimitSetting) {
        this.consBonusLimitSetting = consBonusLimitSetting;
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

    public Integer getProjectAloneSetting() {
        return projectAloneSetting;
    }

    public void setProjectAloneSetting(Integer projectAloneSetting) {
        this.projectAloneSetting = projectAloneSetting;
    }

    public Integer getParentProjectAloneSetting() {
        return parentProjectAloneSetting;
    }

    public void setParentProjectAloneSetting(Integer parentProjectAloneSetting) {
        this.parentProjectAloneSetting = parentProjectAloneSetting;
    }

    public Integer getParentBonusRiskSetting() {
        return parentBonusRiskSetting;
    }

    public void setParentBonusRiskSetting(Integer parentBonusRiskSetting) {
        this.parentBonusRiskSetting = parentBonusRiskSetting;
    }
}
