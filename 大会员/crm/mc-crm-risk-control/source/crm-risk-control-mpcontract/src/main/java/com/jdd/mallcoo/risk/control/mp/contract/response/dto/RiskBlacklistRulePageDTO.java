package com.jdd.mallcoo.risk.control.mp.contract.response.dto;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

@ApiModel
public class RiskBlacklistRulePageDTO {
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
     * 适用商户【类型为禁止增加积分（消费）-项目层下适用】 0未设置，1代表全部商户，2代表部分业态，3代表部分商户
     */
    @ApiModelProperty(value = "适用商户【类型为禁止增加积分（消费）-项目层下适用】 0未设置，1代表全部商户，2代表部分业态，3代表部分商户")
    private Integer applyShop;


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
     * 状态：1正常，2冻结，3删除；
     */
    @ApiModelProperty(value = "状态：1正常，2冻结，3删除；")
    private Integer bizStatus;


    /**
     * 创建人ID
     */
    @ApiModelProperty(value = "创建人ID")
    private Long createrId;

    /**
     * 创建人
     */
    @ApiModelProperty(value = "创建人")
    private String creater;

    /**
     * 创建时间
     */
    @ApiModelProperty(value = "创建时间")
    private LocalDateTime createTime;

    /**
     * 更新人ID
     */
    @ApiModelProperty(value = "更新人ID")
    private Long updaterId;

    /**
     * 更新人
     */
    @ApiModelProperty(value = "更新人")
    private String updater;

    /**
     * 更新时间
     */
    @ApiModelProperty(value = "更新时间")
    private LocalDateTime updateTime;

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

    public String getProjectName() {
        return projectName;
    }

    public void setProjectName(String projectName) {
        this.projectName = projectName;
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

    public Integer getApplyShop() {
        return applyShop;
    }

    public void setApplyShop(Integer applyShop) {
        this.applyShop = applyShop;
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

    public Integer getBizStatus() {
        return bizStatus;
    }

    public void setBizStatus(Integer bizStatus) {
        this.bizStatus = bizStatus;
    }

    public Long getCreaterId() {
        return createrId;
    }

    public void setCreaterId(Long createrId) {
        this.createrId = createrId;
    }

    public String getCreater() {
        return creater;
    }

    public void setCreater(String creater) {
        this.creater = creater;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public Long getUpdaterId() {
        return updaterId;
    }

    public void setUpdaterId(Long updaterId) {
        this.updaterId = updaterId;
    }

    public String getUpdater() {
        return updater;
    }

    public void setUpdater(String updater) {
        this.updater = updater;
    }

    public LocalDateTime getUpdateTime() {
        return updateTime;
    }

    public void setUpdateTime(LocalDateTime updateTime) {
        this.updateTime = updateTime;
    }
}
