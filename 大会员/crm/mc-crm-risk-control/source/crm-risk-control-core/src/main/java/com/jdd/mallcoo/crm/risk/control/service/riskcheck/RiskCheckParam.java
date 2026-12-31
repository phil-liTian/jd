package com.jdd.mallcoo.crm.risk.control.service.riskcheck;

import com.baomidou.mybatisplus.annotation.TableField;
import com.jdd.mallcoo.crm.risk.control.enums.UserActionEnum;
import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * 风控检查参数
 *
 * @author yuanchengman
 */
public class RiskCheckParam {
    /**
     * 用户id
     */
    private Long userId;
    /**
     * 用户行为
     */
    private UserActionEnum userAction;
    /**
     * 集团id
     */
    private Long groupId;
    /**
     * 项目id
     */
    private Long projectId;
    /**
     * 商户id
     */
    private Long shopId;
    /**
     * 消费积分
     */
    private BigDecimal bonus;
    /**
     * 消费金额
     */
    private BigDecimal amount;
    /**
     * 行为发生时间
     */
    private LocalDateTime actionTime;
    /**
     * 渠道
     */
    private Integer consBonusOrigin;
    /**
     * 是否超上限
     */
    private Boolean bonusLimit;
    /**
     * 积分动作
     */
    private Integer bonusAction;
    /**
     * 业态id
     */
    private Long categoryId;
    /**
     * 超上限异常积分处理方式： 0：未配置（不单独处理），1：消费积0分 其他驳回，2：进审核列表
     */
    private Integer limitBonusRiskSetting;

    /**
     * 异常积分处理方式： 0：未配置（不单独处理），1：消费积0分 其他驳回，2：进审核列表
     */
    private Integer bonusRiskSetting;

    /**
     * 消费积分超上限条件设置-以优先级最高的规则中积分额度上限进行剩余积分额度赋分：1代表是，0代表否
     */
    private Integer consBonusLimitSetting;

    /**
     * 手机号码
     */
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

    public UserActionEnum getUserAction() {
        return userAction;
    }

    public void setUserAction(UserActionEnum userAction) {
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

    public Integer getBonusRiskSetting() {
        return bonusRiskSetting;
    }

    public void setBonusRiskSetting(Integer bonusRiskSetting) {
        this.bonusRiskSetting = bonusRiskSetting;
    }

    public Integer getLimitBonusRiskSetting() {
        return limitBonusRiskSetting;
    }

    public void setLimitBonusRiskSetting(Integer limitBonusRiskSetting) {
        this.limitBonusRiskSetting = limitBonusRiskSetting;
    }
}
