package com.jdd.mallcoo.risk.control.mp.contract.request;

import com.jd.mallcoo.framework.validators.annotation.InList;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotBlank;
import javax.validation.constraints.NotNull;
import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-12-02
 */
@ApiModel
public class RiskBonusRuleInsertRequest {
    /**
     * 集团ID
     */
    @NotNull
    @ApiModelProperty(value = "集团ID", required = true)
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
     * 规则名称
     */
    @NotBlank
    @ApiModelProperty(value = "规则名称", required = true)
    private String ruleName;

    /**
     * 规则开始时间
     */
    @NotNull
    @ApiModelProperty(value = "规则开始时间", required = true)
    private LocalDateTime startTime;

    /**
     * 规则结束时间
     */
    @NotNull
    @ApiModelProperty(value = "规则结束时间", required = true)
    private LocalDateTime endTime;

    /**
     * 规则类型 0：未设置，1：单笔消费金额，2：单笔积分，3：疑似重复积分
     */
    @NotNull
    @InList(value = {1, 2, 3})
    @ApiModelProperty(value = "规则类型 1：单笔消费金额，2：单笔积分，3：疑似重复积分", required = true)
    private Integer ruleType;

    /**
     * 是否适用全部商户 0：未设置，1：否，2：是
     */
    @NotNull
    @InList(value = {1, 2})
    @ApiModelProperty(value = "是否适用全部商户 1：否，2：是", required = true)
    private Integer isAllShop;

    /**
     * 适用商户集合 当不适用全部商户时，此字段配置部分可适用商户
     */
    @ApiModelProperty(value = "适用商户集合 当不适用全部商户时，此字段配置部分可适用商户")
    private List<Long> shopList;

    /**
     * 适用业态集合
     */
    @ApiModelProperty(value = "适用业态集合")
    private List<Long> categoryList;

    /**
     * 适用范围：消费积分渠道
     */
    @ApiModelProperty(value = "适用范围：消费积分渠道")
    private List<Integer> consBonusOriginList;

    /**
     * 异常阀值 金额阀值或积分阀值或疑似重复积分间隔时间（分）
     */
    @NotNull
    @ApiModelProperty(value = "异常阀值 金额阀值、积分阀值、疑似重复积分间隔时间（分）", required = true)
    private BigDecimal abnormalValue;

    /**
     * 异常积分处理方式： 0：未配置（不单独处理），1：消费积0分 其他驳回，2：进审核列表
     */
    @ApiModelProperty(value ="异常积分处理方式： 0：未配置（不单独处理），1：消费积0分 其他驳回，2：进审核列表")
    private Integer bonusRiskSetting;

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

    public Integer getRuleType() {
        return ruleType;
    }

    public void setRuleType(Integer ruleType) {
        this.ruleType = ruleType;
    }

    public Integer getIsAllShop() {
        return isAllShop;
    }

    public void setIsAllShop(Integer isAllShop) {
        this.isAllShop = isAllShop;
    }

    public List<Long> getShopList() {
        return shopList;
    }

    public void setShopList(List<Long> shopList) {
        this.shopList = shopList;
    }

    public List<Long> getCategoryList() {
        return categoryList;
    }

    public void setCategoryList(List<Long> categoryList) {
        this.categoryList = categoryList;
    }

    public BigDecimal getAbnormalValue() {
        return abnormalValue;
    }

    public void setAbnormalValue(BigDecimal abnormalValue) {
        this.abnormalValue = abnormalValue;
    }

    public List<Integer> getConsBonusOriginList() {
        return consBonusOriginList;
    }

    public void setConsBonusOriginList(List<Integer> consBonusOriginList) {
        this.consBonusOriginList = consBonusOriginList;
    }

    public Integer getBonusRiskSetting() {
        return bonusRiskSetting;
    }

    public void setBonusRiskSetting(Integer bonusRiskSetting) {
        this.bonusRiskSetting = bonusRiskSetting;
    }
}
