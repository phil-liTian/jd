package com.jdd.mallcoo.risk.control.mp.contract.response.dto;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;
import java.util.List;

@ApiModel
public class RiskBlacklistRuleDTO {
    @ApiModelProperty(value = "规则ID")
    private Long ruleId;

    /**
     * 集团id
     */
    @ApiModelProperty(value = "集团id")
    private Long groupId;

    /**
     * 项目id
     */
    @ApiModelProperty(value = "项目id")
    private Long projectId;

    /**
     * 项目名称
     */
    @ApiModelProperty(value = "项目名称")
    private String projectName;

    /**
     * 名称
     */
    @ApiModelProperty(value = "名称")
    private String ruleName;

    /**
     * 规则层级 1:代表集团，2:代表项目
     */
    @ApiModelProperty(value = "规则层级 1:代表集团，2:代表项目")
    private Integer ruleType;

    /**
     * 创建方： 1:代表集团，2:代表项目
     */
    @ApiModelProperty(value = "创建方： 1:代表集团，2:代表项目")
    private Integer createrType;

    /**
     * 黑名单限制规则 0：未设置，1：禁止开卡，2：禁止增加积分（消费），3：禁止增加积分（其他），4：禁止使用积分，5：积分需要审核
     */
    @ApiModelProperty(value = "黑名单限制规则 0：未设置，1：禁止开卡，2：禁止增加积分（消费），3：禁止增加积分（其他），4：禁止使用积分，5：积分需要审核")
    private Integer blackRuleList;

    /**
     * 开始时间
     */
    @ApiModelProperty(value = "开始时间")
    private LocalDateTime startTime;

    /**
     * 结束时间
     */
    @ApiModelProperty(value = "结束时间")
    private LocalDateTime endTime;

    /**
     * 限制标记 【类型为禁止开卡的时候-集团层适用】，1基于用户ID，2基于手机号码-可多选
     */
    @ApiModelProperty(value = "限制标记 【类型为禁止开卡的时候-集团层适用】，1基于用户ID，2基于手机号码-可多选")
    private List<Integer> limitMark;

    /**
     * 适用商户【类型为禁止增加积分（消费）-项目层下适用】 0未设置，1代表全部商户，2代表部分业态，3代表部分商户
     */
    @ApiModelProperty(value = "适用商户【类型为禁止增加积分（消费）-项目层下适用】 0未设置，1代表全部商户，2代表部分业态，3代表部分商户")
    private Integer applyShop;

    /**
     * 消费积分渠道 【类型为禁止增加积分（消费）-项目层下适用】
     */
    @ApiModelProperty(value = "消费积分渠道 【类型为禁止增加积分（消费）-项目层下适用】")
    private List<Integer> cboList;

    /**
     * 适用范围【类型为禁止增加积分（其他）-项目层下适用】 0未设置，1所有非消费加积分，2指定积分类型
     */
    @ApiModelProperty(value = "适用范围【类型为禁止增加积分（其他）-项目层下适用】 0未设置，1所有非消费加积分，2指定积分类型")
    private Integer applyRangeAddbonus;

    /**
     * 适用范围【禁止使用积分-项目层下适用】 0未设置，1所有积分类型，2指定积分类型
     */
    @ApiModelProperty(value = "适用范围【禁止使用积分-项目层下适用】 0未设置，1所有积分类型，2指定积分类型")
    private Integer applyRangeUsebonus;

    /**
     * 积分来源【积分需要审核-项目层下适用】，1消费积分，2其他积分
     */
    @ApiModelProperty(value = "积分来源【积分需要审核-项目层下适用】，1消费积分，2其他积分")
    private List<Integer> bonusSource;

    /**
     * 积分类型List
     */
    @ApiModelProperty(value = "积分类型List【禁止增加积分（其他）、禁止使用积分-项目层下适用】")
    private List<Integer> bonusActionList;

    /**
     * 项目集合
     */
    @ApiModelProperty(value = "项目集合")
    private List<Long> projectList;
    /**
     * 业态集合
     */
    @ApiModelProperty(value = "业态集合")
    private List<Long> categoryList;

    /**
     * 商户集合
     */
    @ApiModelProperty(value = "商户集合")
    private List<Long> shopList;

    /**
     * 状态：1正常，2冻结，3删除；
     */
    @ApiModelProperty(value = "状态：1正常，2冻结，3删除；")
    public Integer bizStatus;

    /**
     *
     */
    @ApiModelProperty(value = "商户集合-名称")
    public List<String> shopNameList;

    /**
     * 业态集合-名称
     */
    @ApiModelProperty(value = "业态集合-名称")
    public List<String> categoryNameList;

    public List<String> getCategoryNameList() {
        return categoryNameList;
    }

    public void setCategoryNameList(List<String> categoryNameList) {
        this.categoryNameList = categoryNameList;
    }

    public List<String> getShopNameList() {
        return shopNameList;
    }

    public void setShopNameList(List<String> shopNameList) {
        this.shopNameList = shopNameList;
    }

    public String getProjectName() {
        return projectName;
    }

    public void setProjectName(String projectName) {
        this.projectName = projectName;
    }

    public Integer getBizStatus() {
        return bizStatus;
    }

    public void setBizStatus(Integer bizStatus) {
        this.bizStatus = bizStatus;
    }

    public Long getRuleId() {
        return ruleId;
    }

    public void setRuleId(Long ruleId) {
        this.ruleId = ruleId;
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

    public Integer getRuleType() {
        return ruleType;
    }

    public void setRuleType(Integer ruleType) {
        this.ruleType = ruleType;
    }

    public Integer getCreaterType() {
        return createrType;
    }

    public void setCreaterType(Integer createrType) {
        this.createrType = createrType;
    }

    public Integer getBlackRuleList() {
        return blackRuleList;
    }

    public void setBlackRuleList(Integer blackRuleList) {
        this.blackRuleList = blackRuleList;
    }

    public LocalDateTime getStartTime() {
        return startTime;
    }

    public void setStartTime(LocalDateTime startTime) {
        this.startTime = startTime;
    }

    public LocalDateTime getEndTime() {
        return endTime;
    }

    public void setEndTime(LocalDateTime endTime) {
        this.endTime = endTime;
    }

    public List<Integer> getLimitMark() {
        return limitMark;
    }

    public void setLimitMark(List<Integer> limitMark) {
        this.limitMark = limitMark;
    }

    public Integer getApplyShop() {
        return applyShop;
    }

    public void setApplyShop(Integer applyShop) {
        this.applyShop = applyShop;
    }

    public List<Integer> getCboList() {
        return cboList;
    }

    public void setCboList(List<Integer> cboList) {
        this.cboList = cboList;
    }

    public Integer getApplyRangeAddbonus() {
        return applyRangeAddbonus;
    }

    public void setApplyRangeAddbonus(Integer applyRangeAddbonus) {
        this.applyRangeAddbonus = applyRangeAddbonus;
    }

    public Integer getApplyRangeUsebonus() {
        return applyRangeUsebonus;
    }

    public void setApplyRangeUsebonus(Integer applyRangeUsebonus) {
        this.applyRangeUsebonus = applyRangeUsebonus;
    }

    public List<Integer> getBonusSource() {
        return bonusSource;
    }

    public void setBonusSource(List<Integer> bonusSource) {
        this.bonusSource = bonusSource;
    }

    public List<Integer> getBonusActionList() {
        return bonusActionList;
    }

    public void setBonusActionList(List<Integer> bonusActionList) {
        this.bonusActionList = bonusActionList;
    }

    public List<Long> getProjectList() {
        return projectList;
    }

    public void setProjectList(List<Long> projectList) {
        this.projectList = projectList;
    }

    public List<Long> getCategoryList() {
        return categoryList;
    }

    public void setCategoryList(List<Long> categoryList) {
        this.categoryList = categoryList;
    }

    public List<Long> getShopList() {
        return shopList;
    }

    public void setShopList(List<Long> shopList) {
        this.shopList = shopList;
    }
}
