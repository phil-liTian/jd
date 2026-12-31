package com.jd.mallcoo.crm.message.mq;

import com.jd.mallcoo.crm.common.converter.AuditStatusEnumValueConverter;
import com.jd.mallcoo.crm.common.converter.EnumValueConvert;

import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * 积分审核 MQ 事件
 *
 * @author yuanchengman
 * @date 2021-07-30
 */
public class BonusAuditMqEvent extends BaseMqMsg {
    /**
     * 用户id
     */
    private Long userId;

    /**
     * 用户外部编号
     */
    private String userRefId;

    /**
     * 积分单号
     */
    private String refId;

    /**
     * 积分类型
     */
    private Integer bonusAction;

    /**
     * 最终获得积分值
     */
    private BigDecimal bonus;

    /**
     * 会员当前可用积分值
     */
    private BigDecimal currentBonus;

    /**
     * 审核状态
     */
    @EnumValueConvert(AuditStatusEnumValueConverter.class)
    private Integer auditStatus;

    /**
     * 审核时间
     */
    private LocalDateTime auditTime;

    /**
     * 备注
     */
    private String remark;

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public String getUserRefId() {
        return userRefId;
    }

    public void setUserRefId(String userRefId) {
        this.userRefId = userRefId;
    }

    public String getRefId() {
        return refId;
    }

    public void setRefId(String refId) {
        this.refId = refId;
    }

    public Integer getBonusAction() {
        return bonusAction;
    }

    public void setBonusAction(Integer bonusAction) {
        this.bonusAction = bonusAction;
    }

    public BigDecimal getBonus() {
        return bonus;
    }

    public void setBonus(BigDecimal bonus) {
        this.bonus = bonus;
    }

    public BigDecimal getCurrentBonus() {
        return currentBonus;
    }

    public void setCurrentBonus(BigDecimal currentBonus) {
        this.currentBonus = currentBonus;
    }

    public Integer getAuditStatus() {
        return auditStatus;
    }

    public void setAuditStatus(Integer auditStatus) {
        this.auditStatus = auditStatus;
    }

    public LocalDateTime getAuditTime() {
        return auditTime;
    }

    public void setAuditTime(LocalDateTime auditTime) {
        this.auditTime = auditTime;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }
}
