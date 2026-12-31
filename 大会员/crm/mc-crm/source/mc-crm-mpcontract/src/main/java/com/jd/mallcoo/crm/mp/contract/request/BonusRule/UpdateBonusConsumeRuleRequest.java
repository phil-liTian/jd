package com.jd.mallcoo.crm.mp.contract.request.BonusRule;

import com.jd.mallcoo.crm.mp.contract.response.dto.BonusRule.RuleItemDTO;
import com.jd.mallcoo.crm.pojo.json.CategoryDouble;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotNull;
import java.time.LocalDateTime;
import java.util.List;

/**
 * 编辑消费积分规则接口入参DTO
 *
 * @author gelian
 * @date 2020/9/9 20:11
 */
@ApiModel(value = "编辑消费积分规则接口入参DTO")
public class UpdateBonusConsumeRuleRequest {
    /**
     * 主键
     */
    @ApiModelProperty(value = "主键", required = false)
    private Long id;

    /**
     * 集团id
     */
    @NotNull
    @Min(1)
    @ApiModelProperty(value = "集团id", required = true)
    private Long groupId;

    /**
     * 项目id
     */
    @NotNull
    @Min(1)
    @ApiModelProperty(value = "项目id", required = true)
    private Long projectId;

    /**
     * 规则名称
     */
    @NotNull
    @ApiModelProperty(value = "规则名称", required = true)
    private String ruleName;

    /**
     * 规则层级
     */
    @NotNull
    @Min(1)
    @ApiModelProperty(value = "规则层级", required = true)
    private Integer ruleLevel;

    /**
     * 生效日期
     */
    @NotNull
    @ApiModelProperty(value = "生效日期", required = true)
     private LocalDateTime effectiveTime;

    /**
     * 换算规则是否为简易模式 0:否|1:是
     */
    @NotNull
    @ApiModelProperty(value = "换算规则是否为简易模式 0:否|1:是", required = true)
    private Boolean isSimpleRuleMode;

    /**
     * 积分计算方式
     */
    @NotNull
    @ApiModelProperty(value = "积分计算方式", required = true)
    private Integer computingMode;

    /**
     * 会员卡类型（如金卡、银卡等）
     */
    @NotNull
    @ApiModelProperty(value = "会员卡类型（如金卡、银卡等）", required = true)
    private List<CardBonusRuleDTO> cardBonusRules;

    /**
     * 业态Id集合
     */
    @ApiModelProperty(value = "业态Id集合", required = false)
    private List<Long> categoryIds;

    /**
     * 业态Id集合，支持选择二级业态
     */
    @ApiModelProperty(value = "业态Id集合，支持选择二级业态", required = false)
    private List<CategoryDouble> categoryDoubles;

    /**
     * 商户Id集合
     */
    @ApiModelProperty(value = "商户Id集合", required = false)
    private List<Long> shopIds;

    /**
     * 积分规则明细
     */
    @NotNull
    @ApiModelProperty(value = "积分规则明细", required = true)
    private List<RuleItemDTO> ruleItems;

    /**
     * 描述
     */
    @ApiModelProperty(value = "描述", required = false)
    private String desc;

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

    public Integer getComputingMode() {
        return this.computingMode;
    }

    public void setComputingMode(Integer computingMode) {
        this.computingMode = computingMode;
    }

    public List<CardBonusRuleDTO> getCardBonusRules() {
        return this.cardBonusRules;
    }

    public void setCardBonusRules(List<CardBonusRuleDTO> cardBonusRules) {
        this.cardBonusRules = cardBonusRules;
    }

    public List<Long> getCategoryIds() {
        return this.categoryIds;
    }

    public void setCategoryIds(List<Long> categoryIds) {
        this.categoryIds = categoryIds;
    }

    public List<CategoryDouble> getCategoryDoubles() {
        return categoryDoubles;
    }

    public void setCategoryDoubles(List<CategoryDouble> categoryDoubles) {
        this.categoryDoubles = categoryDoubles;
    }

    public List<Long> getShopIds() {
        return this.shopIds;
    }

    public void setShopIds(List<Long> shopIds) {
        this.shopIds = shopIds;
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

    public Boolean getIsSimpleRuleMode() {
        return this.isSimpleRuleMode;
    }

    public void setIsSimpleRuleMode(Boolean simpleRuleMode) {
        this.isSimpleRuleMode = simpleRuleMode;
    }
}
