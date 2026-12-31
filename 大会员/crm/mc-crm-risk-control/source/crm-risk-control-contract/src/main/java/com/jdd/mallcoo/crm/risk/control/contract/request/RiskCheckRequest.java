package com.jdd.mallcoo.crm.risk.control.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.framework.validators.annotation.InList;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotNull;
import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * @author yuanchengman
 * @date 2020-12-15
 */
@ApiModel
public class RiskCheckRequest {
    /**
     * 用户id
     */
    @NotNull
    @ApiModelProperty(value = "用户id", required = true)
    private Long userId;
    /**
     * 用户行为 1：开卡，2：增加积分（消费），3：增加积分（其他），4：使用积分
     */
    @NotNull
    @InList(value = {1, 2, 3, 4})
    @ApiModelProperty(value = "用户行为 1：开卡，2：消费，3：增加积分（其他），4：使用积分", required = true)
    private Integer userAction;
    /**
     * 集团id
     */
    @NotNull
    @ApiModelProperty(value = "集团id", required = true)
    private Long groupId;
    /**
     * 项目id
     */
    @NotNull
    @ApiModelProperty(value = "项目id", required = true)
    private Long projectId;
    /**
     * 商户id
     */
    @ApiModelProperty(value = "商户id", required = false)
    private Long shopId;
    /**
     * 消费积分
     */
    @ApiModelProperty(value = "消费积分", required = false)
    private BigDecimal bonus;
    /**
     * 消费金额
     */
    @ApiModelProperty(value = "消费金额", required = false)
    private BigDecimal amount;
    /**
     * 行为发生时间
     */
    @ApiModelProperty(value = "行为发生时间", required = false)
    private LocalDateTime actionTime;
    /**
     * 渠道
     */
    @ApiModelProperty(value = "渠道", required = false)
    private Integer consBonusOrigin;
    /**
     * 是否超上限
     */
    @JsonProperty("isBonusLimit")
    @ApiModelProperty(value = "是否超上限", required = false)
    private Boolean bonusLimit;
    /**
     * 积分动作
     */
    @ApiModelProperty(value = "积分动作", required = false)
    private Integer bonusAction;
    /**
     * 业态id
     */
    @ApiModelProperty(value = "业态id", required = false)
    private Long categoryId;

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

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public Integer getUserAction() {
        return userAction;
    }

    public void setUserAction(Integer userAction) {
        this.userAction = userAction;
    }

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

    public Long getShopId() {
        return shopId;
    }

    public void setShopId(Long shopId) {
        this.shopId = shopId;
    }

    public BigDecimal getBonus() {
        return bonus;
    }

    public void setBonus(BigDecimal bonus) {
        this.bonus = bonus;
    }

    public BigDecimal getAmount() {
        return amount;
    }

    public void setAmount(BigDecimal amount) {
        this.amount = amount;
    }

    public LocalDateTime getActionTime() {
        return actionTime;
    }

    public void setActionTime(LocalDateTime actionTime) {
        this.actionTime = actionTime;
    }

    public Integer getConsBonusOrigin() {
        return consBonusOrigin;
    }

    public void setConsBonusOrigin(Integer consBonusOrigin) {
        this.consBonusOrigin = consBonusOrigin;
    }

    public Boolean getBonusLimit() {
        return bonusLimit;
    }

    public void setBonusLimit(Boolean bonusLimit) {
        this.bonusLimit = bonusLimit;
    }

    public Integer getBonusAction() {
        return bonusAction;
    }

    public void setBonusAction(Integer bonusAction) {
        this.bonusAction = bonusAction;
    }

    public Long getCategoryId() {
        return categoryId;
    }

    public void setCategoryId(Long categoryId) {
        this.categoryId = categoryId;
    }

    public Integer getLimitBonusRiskSetting() {
        return limitBonusRiskSetting;
    }

    public void setLimitBonusRiskSetting(Integer limitBonusRiskSetting) {
        this.limitBonusRiskSetting = limitBonusRiskSetting;
    }
}
