package com.jd.mallcoo.crm.mp.contract.response.dto.BonusRule;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 消费积分规则标准DTO
 * @author gelian
 * @date 2020/9/8 16:44
 */
@ApiModel(value = "消费积分规则标准DTO")
public class BonusRuleDTO {
    /**
     * 主键
     */
    @ApiModelProperty(value = "主键")
    private Long id;

    /**
     * 集团ID
     */
    @ApiModelProperty(value = "集团ID")
    private Long groupId;

    /**
     * 积分池ID from businesspool id
     */
    @ApiModelProperty(value = "积分池ID from businesspool id")
    private Long bonusPoolId;

    /**
     * 项目ID
     */
    @ApiModelProperty(value = "项目ID")
    private Long projectId;

    /**
     * 规则名称
     */
    @ApiModelProperty(value = "规则名称")
    private String ruleName;

    /**
     * 规则层级
     */
    @ApiModelProperty(value = "规则层级")
    private Integer ruleLevel;

    /**
     * 生效日期
     */
    @ApiModelProperty(value = "生效日期")
    private LocalDateTime effectiveTime;

    /**
     * 换算规则是否为简易模式 0:否|1:是
     */
    @ApiModelProperty(value = "换算规则是否为简易模式 0:否|1:是")
    private Boolean isSimpleRuleMode;

    /**
     * 积分计算方式 0:未配置
     */
    @ApiModelProperty(value = "积分计算方式 0:未配置")
    private Integer computingMode;

    /**
     * 会员卡类型
     */
    @ApiModelProperty(value = "会员卡类型")
    private List<MccRuleDTO> cardBonusRules;

    /**
     * 业态ID集合
     */
    @ApiModelProperty(value = "业态ID集合")
    private List<CategorySimple2> categories;

    /**
     * 商户ID集合
     */
    @ApiModelProperty(value = "商户ID集合")
    private List<ShopSimple> shops;

    /**
     * 积分规则明细
     */
    @ApiModelProperty(value = "积分规则明细")
    private List<RuleItemDTO> ruleItems;

    /**
     * 描述
     */
    @ApiModelProperty(value = "描述")
    private String desc;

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

    /**
     * 逻辑状态 0:未设置|1:正常|2:冻结
     */
    @ApiModelProperty(value = "逻辑状态 0:未设置|1:正常|2:冻结")
    private Integer bizStatus;

    public Long getId() {
        return this.id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public Long getGroupId() {
        return this.groupId;
    }

    public void setGroupId(Long groupId) {
        this.groupId = groupId;
    }

    public Long getBonusPoolId() {
        return this.bonusPoolId;
    }

    public void setBonusPoolId(Long bonusPoolId) {
        this.bonusPoolId = bonusPoolId;
    }

    public Long getProjectId() {
        return this.projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }

    public String getRuleName() {
        return this.ruleName;
    }

    public void setRuleName(String ruleName) {
        this.ruleName = ruleName;
    }

    public Integer getRuleLevel() {
        return this.ruleLevel;
    }

    public void setRuleLevel(Integer ruleLevel) {
        this.ruleLevel = ruleLevel;
    }

    public LocalDateTime getEffectiveTime() {
        return this.effectiveTime;
    }

    public void setEffectiveTime(LocalDateTime effectiveTime) {
        this.effectiveTime = effectiveTime;
    }

    public Boolean getIsSimpleRuleMode() {
        return this.isSimpleRuleMode;
    }

    public void setIsSimpleRuleMode(Boolean simpleRuleMode) {
        this.isSimpleRuleMode = simpleRuleMode;
    }

    public Integer getComputingMode() {
        return this.computingMode;
    }

    public void setComputingMode(Integer computingMode) {
        this.computingMode = computingMode;
    }

    public List<MccRuleDTO> getCardBonusRules() {
        return this.cardBonusRules;
    }

    public void setCardBonusRules(List<MccRuleDTO> cardBonusRules) {
        this.cardBonusRules = cardBonusRules;
    }

    public List<CategorySimple2> getCategories() {
        return categories;
    }

    public void setCategories(List<CategorySimple2> categories) {
        this.categories = categories;
    }

    public List<ShopSimple> getShops() {
        return this.shops;
    }

    public void setShops(List<ShopSimple> shops) {
        this.shops = shops;
    }

    public List<RuleItemDTO> getRuleItems() {
        return this.ruleItems;
    }

    public void setRuleItems(List<RuleItemDTO> ruleItems) {
        this.ruleItems = ruleItems;
    }

    public String getDesc() {
        return this.desc;
    }

    public void setDesc(String desc) {
        this.desc = desc;
    }

    public String getUpdater() {
        return this.updater;
    }

    public void setUpdater(String updater) {
        this.updater = updater;
    }

    public LocalDateTime getUpdateTime() {
        return this.updateTime;
    }

    public void setUpdateTime(LocalDateTime updateTime) {
        this.updateTime = updateTime;
    }

    public Integer getBizStatus() {
        return this.bizStatus;
    }

    public void setBizStatus(Integer bizStatus) {
        this.bizStatus = bizStatus;
    }
}
