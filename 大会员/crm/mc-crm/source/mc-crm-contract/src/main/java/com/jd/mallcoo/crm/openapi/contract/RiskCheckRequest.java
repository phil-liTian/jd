package com.jd.mallcoo.crm.openapi.contract;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.framework.validators.annotation.InList;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotNull;
import java.math.BigDecimal;
import java.time.LocalDateTime;

@ApiModel
public class RiskCheckRequest {
    /**
     * 行为发生时间
     */
    @ApiModelProperty(value = "行为发生时间")
    private LocalDateTime actionTime;
    /**
     * 消费金额
     */
    @ApiModelProperty(value = "消费金额")
    private BigDecimal amount;
    /**
     * 积分
     */
    @ApiModelProperty(value = "积分")
    private BigDecimal bonus;

    /**
     * 积分动作
     */
    @ApiModelProperty(value = "积分动作")
    private Integer bonusAction;
    /**
     * 渠道
     */
    @ApiModelProperty(value = "渠道")
    private Integer consBonusOrigin;
    /**
     * 集团id
     */
    @NotNull
    @Min(1)
    @ApiModelProperty(value = "集团id", required = true)
    private Long groupId;
    /**
     * 是否超上限
     */
    @ApiModelProperty(value = "是否超上限")
    @JsonProperty("isBonusLimit")
    private Boolean isBonusLimit;
    /**
     * 项目id
     */
    @NotNull
    @Min(1)
    @ApiModelProperty(value = "项目id", required = true)
    private Long projectId;
    /**
     * 商户Id
     */
    @ApiModelProperty(value = "商户id")
    private Long shopId;
    /**
     * 一级业态ID
     */
    @ApiModelProperty(value = "一级业态ID")
    private Integer categoryId;
    /**
     * 用户行为 1：开卡，2：消费，3：增加积分（其他），4：使用积分
     */
    @NotNull
    @InList(value = {1, 2, 3, 4})
    @ApiModelProperty(value = "用户行为 1：开卡，2：消费，3：增加积分（其他），4：使用积分", required = true)
    private Integer userAction;
    /**
     * 用户id
     */
    @NotNull
    @Min(1)
    @ApiModelProperty(value = "用户id", required = true)
    private Long userId;

    /**
     * 超上限异常积分处理方式： 0：未配置（不单独处理），1：消费积0分 其他驳回，2：进审核列表
     */
    @ApiModelProperty(value = "超上限异常积分处理方式： 0：未配置（不单独处理），1：消费积0分 其他驳回，2：进审核列表", required = false)
    private Integer limitBonusRiskSetting;

    /**
     * 消费积分超上限条件设置-以优先级最高的规则中积分额度上限进行剩余积分额度赋分：1代表是，0代表否
     */
    @ApiModelProperty(value = "消费积分超上限条件设置-以优先级最高的规则中积分额度上限进行剩余积分额度赋分：1代表是，0代表否", required = false)
    private Integer consBonusLimitSetting;

    /**
     * 手机号码
     */
    @ApiModelProperty(value = "手机号码", required = false)
    private String mobile;

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public Integer getConsBonusLimitSetting() {
        return consBonusLimitSetting;
    }

    public void setConsBonusLimitSetting(Integer consBonusLimitSetting) {
        this.consBonusLimitSetting = consBonusLimitSetting;
    }

    public LocalDateTime getActionTime() {
        return actionTime;
    }

    public void setActionTime(LocalDateTime actionTime) {
        this.actionTime = actionTime;
    }

    public BigDecimal getAmount() {
        return amount;
    }

    public void setAmount(BigDecimal amount) {
        this.amount = amount;
    }

    public BigDecimal getBonus() {
        return bonus;
    }

    public void setBonus(BigDecimal bonus) {
        this.bonus = bonus;
    }

    public Integer getConsBonusOrigin() {
        return consBonusOrigin;
    }

    public void setConsBonusOrigin(Integer consBonusOrigin) {
        this.consBonusOrigin = consBonusOrigin;
    }

    public Long getGroupId() {
        return groupId;
    }

    public void setGroupId(Long groupId) {
        this.groupId = groupId;
    }

    public Boolean getBonusLimit() {
        return isBonusLimit;
    }

    public void setBonusLimit(Boolean bonusLimit) {
        isBonusLimit = bonusLimit;
    }

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }

    public Long getShopId() {
        return shopId;
    }

    public void setShopId(Long shopId) {
        this.shopId = shopId;
    }

    public Integer getUserAction() {
        return userAction;
    }

    public void setUserAction(Integer userAction) {
        this.userAction = userAction;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public Integer getBonusAction() {
        return bonusAction;
    }

    public void setBonusAction(Integer bonusAction) {
        this.bonusAction = bonusAction;
    }

    public Integer getCategoryId() {
        return categoryId;
    }

    public void setCategoryId(Integer categoryId) {
        this.categoryId = categoryId;
    }

    public Integer getLimitBonusRiskSetting() {
        return limitBonusRiskSetting;
    }

    public void setLimitBonusRiskSetting(Integer limitBonusRiskSetting) {
        this.limitBonusRiskSetting = limitBonusRiskSetting;
    }
}
