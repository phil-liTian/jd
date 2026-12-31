package com.jd.mallcoo.crm.mp.contract.request.BonusRule;

import com.jd.mallcoo.crm.mp.contract.request.PageBaseRequest;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotNull;

/**
 * 获取对应项目的消费积分活动规则列表，支持分页 接口入参DTO
 *
 * @author gelian
 * @date 2020/9/10 17:28
 */
@ApiModel(value = "获取对应项目的消费积分活动规则列表，支持分页 接口入参DTO")
public class GetBonusActivityRulePageRequest extends PageBaseRequest {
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
     * 会员卡等级Id
     */
    @ApiModelProperty(value = "会员卡等级Id", required = true)
    private Long cardConfig;

    /**
     * 规则编号
     */
    @ApiModelProperty(value = "规则编号", required = true)
    private Long id;

    /**
     * 规则名称
     */
    @ApiModelProperty(value = "规则名称", required = true)
    private String ruleName;

    /**
     * 状态
     */
    @ApiModelProperty(value = "状态", required = true)
    private Integer bizStatus;

    /**
     * 规则层级
     */
    @ApiModelProperty(value = "规则层级", required = true)
    private Integer ruleLevel;

    /**
     * 业态Id
     */
    @ApiModelProperty(value = "业态Id", required = true)
    private Long categoryId;

    /**
     * 商户Id
     */
    @ApiModelProperty(value = "商户Id", required = true)
    private Long shopId;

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

    public Long getCardConfig() {
        return cardConfig;
    }

    public void setCardConfig(Long cardConfig) {
        this.cardConfig = cardConfig;
    }

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public String getRuleName() {
        return ruleName;
    }

    public void setRuleName(String ruleName) {
        this.ruleName = ruleName;
    }

    public Integer getBizStatus() {
        return bizStatus;
    }

    public void setBizStatus(Integer bizStatus) {
        this.bizStatus = bizStatus;
    }

    public Integer getRuleLevel() {
        return ruleLevel;
    }

    public void setRuleLevel(Integer ruleLevel) {
        this.ruleLevel = ruleLevel;
    }

    public Long getCategoryId() {
        return categoryId;
    }

    public void setCategoryId(Long categoryId) {
        this.categoryId = categoryId;
    }

    public Long getShopId() {
        return shopId;
    }

    public void setShopId(Long shopId) {
        this.shopId = shopId;
    }
}
