package com.jd.mallcoo.crm.mp.contract.request.BonusRule;

import com.jd.mallcoo.crm.mp.contract.request.PageBaseRequest;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotNull;
import java.util.List;

/**
 * 获取对应项目的消费积分规则列表，支持分页 接口入参DTO
 *
 * @author gelian
 * @date 2020/9/8 16:34
 */
@ApiModel(value = "获取对应项目的消费积分规则列表，支持分页 接口入参DTO")
public class GetBonusRulePageRequest extends PageBaseRequest {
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
     * 会员等级Id
     */
    @ApiModelProperty(value = "会员等级Id", required = false)
    private Long cardConfigId;

    /**
     * 规则名称
     */
    @ApiModelProperty(value = "规则名称", required = false)
    private String ruleName;

    /**
     * 规则编号（主键）
     */
    @ApiModelProperty(value = "规则编号（主键）", required = false)
    private Long id;

    /**
     * 规则层级
     */
    @ApiModelProperty(value = "规则层级", required = false)
    private Integer ruleLevel;

    /**
     * 业态Id
     */
    @ApiModelProperty(value = "业态Id", required = false)
    private Long categoryId;

    /**
     * 子业态Id
     */
    @ApiModelProperty(value = "子业态Id", required = false)
    private Long subCategoryId;

    /**
     * 商户Id集合
     */
    @ApiModelProperty(value = "商户Id集合")
    private List<Long> shopIds;

    /**
     * 逻辑状态 0:未设置|1:正常|2:冻结
     */
    @ApiModelProperty(value = "逻辑状态 0:未设置|1:正常|2:冻结", required = false)
    private Integer bizStatus;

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

    public Long getCardConfigId() {
        return cardConfigId;
    }

    public void setCardConfigId(Long cardConfigId) {
        this.cardConfigId = cardConfigId;
    }

    public String getRuleName() {
        return ruleName;
    }

    public void setRuleName(String ruleName) {
        this.ruleName = ruleName;
    }

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public Integer getBizStatus() {
        return bizStatus;
    }

    public void setBizStatus(Integer bizStatus) {
        this.bizStatus = bizStatus;
    }

    public Integer getRuleLevel() {
        return this.ruleLevel;
    }

    public void setRuleLevel(Integer ruleLevel) {
        this.ruleLevel = ruleLevel;
    }

    public Long getCategoryId() {
        return this.categoryId;
    }

    public void setCategoryId(Long categoryId) {
        this.categoryId = categoryId;
    }

    public Long getSubCategoryId() {
        return subCategoryId;
    }

    public void setSubCategoryId(Long subCategoryId) {
        this.subCategoryId = subCategoryId;
    }

    public List<Long> getShopIds() {
        return shopIds;
    }

    public void setShopIds(List<Long> shopIds) {
        this.shopIds = shopIds;
    }
}
