package com.jd.mallcoo.crm.mp.contract.response.dto.BonusRule;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;

/**
 * 消费积分活动规则标准DTO
 *
 * @author gelian
 * @date 2020/9/10 17:33
 */
@ApiModel(value = "消费积分活动规则标准DTO")
public class BonusActivityRuleDTO {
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
     * 积分池ID
     */
    @ApiModelProperty(value = "积分池ID")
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
     * 开始日期
     */
    @ApiModelProperty(value = "开始日期")
    private LocalDateTime startTime;

    /**
     * 结束日期
     */
    @ApiModelProperty(value = "结束日期")
    private LocalDateTime endTime;

    /**
     * 是否叠加 0:否|1:是
     */
    @ApiModelProperty(value = "是否叠加 0:否|1:是")
    private Boolean enjoyAlone;

    /**
     * 倍率
     */
    @ApiModelProperty(value = "倍率")
    private BigDecimal multiple;

    /**
     * 会员卡类型（如金卡、银卡等）
     */
    @ApiModelProperty(value = "会员卡类型（如金卡、银卡等）")
    public List<MccRuleDTO> cardBonusRules;

    /**
     * 业态集合
     */
    @ApiModelProperty(value = "业态集合")
    private List<BarShopMallCategoryDTO> categories;

    /**
     * 商户集合
     */
    @ApiModelProperty(value = "商户集合")
    private List<BarShopMallCategoryDTO> shops;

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
     * 逻辑状态 0:未设置|1:正常|2:冻结|
     */
    @ApiModelProperty(value = "逻辑状态")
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

    public LocalDateTime getStartTime() {
        return this.startTime;
    }

    public void setStartTime(LocalDateTime startTime) {
        this.startTime = startTime;
    }

    public LocalDateTime getEndTime() {
        return this.endTime;
    }

    public void setEndTime(LocalDateTime endTime) {
        this.endTime = endTime;
    }

    public Boolean getEnjoyAlone() {
        return this.enjoyAlone;
    }

    public void setEnjoyAlone(Boolean enjoyAlone) {
        this.enjoyAlone = enjoyAlone;
    }

    public BigDecimal getMultiple() {
        return this.multiple;
    }

    public void setMultiple(BigDecimal multiple) {
        this.multiple = multiple;
    }

    public List<MccRuleDTO> getCardBonusRules() {
        return this.cardBonusRules;
    }

    public void setCardBonusRules(List<MccRuleDTO> cardBonusRules) {
        this.cardBonusRules = cardBonusRules;
    }

    public List<BarShopMallCategoryDTO> getShops() {
        return this.shops;
    }

    public void setShops(List<BarShopMallCategoryDTO> shops) {
        this.shops = shops;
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

    public List<BarShopMallCategoryDTO> getCategories() {
        return this.categories;
    }

    public void setCategories(List<BarShopMallCategoryDTO> categories) {
        this.categories = categories;
    }
}
