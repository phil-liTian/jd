package com.jd.mallcoo.crm.mp.domain;

/**
 * @author gelian
 * @date 2020/9/10 19:01
 */
public class BonusActivityRulePageParam extends PageParam {
    /**
     * 集团id
     */
    private Long groupId;

    /**
     * 项目id
     */
    private Long projectId;

    /**
     * 会员等级Id
     * 注：在mysql中是json，必须要是 String 类型查询，不然会报错
     */
    private String cardConfig;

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

    /**
     * 业态Id
     */
    private Long categoryId;

    /**
     * 商户Id
     */
    private Long shopId;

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

    public String getCardConfig() {
        return this.cardConfig;
    }

    public void setCardConfig(String cardConfig) {
        this.cardConfig = cardConfig;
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
