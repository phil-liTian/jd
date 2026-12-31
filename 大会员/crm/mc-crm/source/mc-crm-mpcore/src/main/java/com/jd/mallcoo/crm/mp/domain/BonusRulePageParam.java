package com.jd.mallcoo.crm.mp.domain;

import java.util.List;

/**
 * @author gelian
 * @date 2020/9/8 16:32
 */
public class BonusRulePageParam extends PageParam{
    /**
     * 集团id
     */
    private Long groupId;

    /**
     * 项目id
     */
    private Long projectId;

    /**
     * 规则层级
     */
    private Integer ruleLevel;

    /**
     * 业态Id
     */
    private String categoryId;

    /**
     * 子业态Id
     */
    private String subCategoryId;

    /**
     * 商户Id集合
     */
    private List<String> shopIds;

    /**
     * 会员等级Id
     */
    private Long cardConfigId;

    /**
     * 规则名称
     */
    private String ruleName;

    /**
     * 规则编号（主键）
     */
    private Long id;

    /**
     * 逻辑状态 0:未设置|1:正常|2:冻结
     */
    private Integer bizStatus;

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

    public Integer getRuleLevel() {
        return this.ruleLevel;
    }

    public void setRuleLevel(Integer ruleLevel) {
        this.ruleLevel = ruleLevel;
    }

    public String getCategoryId() {
        return this.categoryId;
    }

    public void setCategoryId(String categoryId) {
        this.categoryId = categoryId;
    }

    public String getSubCategoryId() {
        return subCategoryId;
    }

    public void setSubCategoryId(String subCategoryId) {
        this.subCategoryId = subCategoryId;
    }

    public List<String> getShopIds() {
        return shopIds;
    }

    public void setShopIds(List<String> shopIds) {
        this.shopIds = shopIds;
    }

    public String getRuleName() {
        return this.ruleName;
    }

    public void setRuleName(String ruleName) {
        this.ruleName = ruleName;
    }

    public Long getId() {
        return this.id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public Integer getBizStatus() {
        return this.bizStatus;
    }

    public void setBizStatus(Integer bizStatus) {
        this.bizStatus = bizStatus;
    }

    public Long getCardConfigId() {
        return this.cardConfigId;
    }

    public void setCardConfigId(Long cardConfigId) {
        this.cardConfigId = cardConfigId;
    }
}
