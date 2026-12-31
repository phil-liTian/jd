package com.jd.mallcoo.crm.mp.contract.response.dto;

import com.jd.mallcoo.crm.mp.contract.response.dto.BonusRule.ShopSimple;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;
import java.util.List;

/**
 * 升降级条件简单信息
 *
 * @author YUANCHENGMAN
 * @date 2020-09-03
 */
@ApiModel("升降级条件简单信息")
public class GradeConditionSimpleDTO {
    /**
     * 主键
     */
    @ApiModelProperty(value = "主键")
    private Long id;

    /**
     * 集团ID from group id
     */
    @ApiModelProperty(value = "集团ID")
    private Long groupId;

    /**
     * 会员池ID from businesspool id
     */
    @ApiModelProperty(value = "会员池ID")
    private Long businessPoolId;

    /**
     * 升降级规则ID from gradechangerule id
     */
    @ApiModelProperty(value = "升降级规则ID")
    private Long gradeChangeRuleId;

    /**
     * 降级时间条件
     */
    @ApiModelProperty(value = "降级时间条件")
    private Integer degradeTimeCondition;

    /**
     * 升级时间条件
     */
    @ApiModelProperty(value = "升级时间条件")
    private Integer upgradeTimeCondition;

    /**
     * 降级条件
     */
    @ApiModelProperty(value = "降级条件")
    private Integer degradeCondition;

    /**
     * 升级条件
     */
    @ApiModelProperty(value = "升级条件")
    private Integer upgradeCondition;

    /**
     * 升级数值
     */
    @ApiModelProperty(value = "升级数值")
    private BigDecimal conditionValue;

    /**
     * 升降级时间年度条件
     */
    @ApiModelProperty(value = "升降级时间年度条件")
    private Integer gradetimeYearCondition;

    /**
     * 自定义-年月日，数值
     */
    @ApiModelProperty(value = "自定义-年月日，数值")
    private Integer customNumber;


    /**
     * 升级规则选择的商户id集合，为空代表全部商户
     */
    @ApiModelProperty(value = "升级规则选择的商户id集合，为空代表全部商户")
    private List<Long> shopIds;

    /**
     * 反选商户Id集合
     */
    @ApiModelProperty(value = "反选商户Id集合")
    private List<Long> notShopIds;

    /**
     * 项目Id集合
     */
    @ApiModelProperty(value = "项目Id集合")
    private List<Long> projectIds;

    /**
     * 反选项目Id集合
     */
    @ApiModelProperty(value = "反选项目Id集合")
    private List<Long> notProjectIds;

    /**
     * 当前项目中商户列表
     */
    @ApiModelProperty(value = "当前项目中商户列表")
    private List<ShopSimple> currentShops;

    public List<Long> getNotShopIds() {
        return notShopIds;
    }

    public void setNotShopIds(List<Long> notShopIds) {
        this.notShopIds = notShopIds;
    }

    public List<Long> getProjectIds() {
        return projectIds;
    }

    public void setProjectIds(List<Long> projectIds) {
        this.projectIds = projectIds;
    }

    public List<Long> getNotProjectIds() {
        return notProjectIds;
    }

    public void setNotProjectIds(List<Long> notProjectIds) {
        this.notProjectIds = notProjectIds;
    }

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

    public Long getBusinessPoolId() {
        return businessPoolId;
    }

    public void setBusinessPoolId(Long businessPoolId) {
        this.businessPoolId = businessPoolId;
    }

    public Long getGradeChangeRuleId() {
        return gradeChangeRuleId;
    }

    public void setGradeChangeRuleId(Long gradeChangeRuleId) {
        this.gradeChangeRuleId = gradeChangeRuleId;
    }

    public Integer getDegradeTimeCondition() {
        return degradeTimeCondition;
    }

    public void setDegradeTimeCondition(Integer degradeTimeCondition) {
        this.degradeTimeCondition = degradeTimeCondition;
    }

    public Integer getUpgradeTimeCondition() {
        return upgradeTimeCondition;
    }

    public void setUpgradeTimeCondition(Integer upgradeTimeCondition) {
        this.upgradeTimeCondition = upgradeTimeCondition;
    }

    public Integer getDegradeCondition() {
        return degradeCondition;
    }

    public void setDegradeCondition(Integer degradeCondition) {
        this.degradeCondition = degradeCondition;
    }

    public Integer getUpgradeCondition() {
        return upgradeCondition;
    }

    public void setUpgradeCondition(Integer upgradeCondition) {
        this.upgradeCondition = upgradeCondition;
    }

    public BigDecimal getConditionValue() {
        return conditionValue;
    }

    public void setConditionValue(BigDecimal conditionValue) {
        this.conditionValue = conditionValue;
    }

    public Integer getGradetimeYearCondition() {
        return gradetimeYearCondition;
    }

    public void setGradetimeYearCondition(Integer gradetimeYearCondition) {
        this.gradetimeYearCondition = gradetimeYearCondition;
    }

    public Integer getCustomNumber() {
        return customNumber;
    }

    public void setCustomNumber(Integer customNumber) {
        this.customNumber = customNumber;
    }

    public List<Long> getShopIds() {
        return shopIds;
    }

    public void setShopIds(List<Long> shopIds) {
        this.shopIds = shopIds;
    }

    public List<ShopSimple> getCurrentShops() {
        return currentShops;
    }

    public void setCurrentShops(List<ShopSimple> currentShops) {
        this.currentShops = currentShops;
    }
}

