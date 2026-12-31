package com.jd.mallcoo.crm.message.mq;

import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * 积分变更 MQ 消息
 *
 * @author yuanchengman
 * @date 2021-07-30
 */
public class BonusChangeMqMsg extends BaseMqMsg {
    /**
     * 用户id
     */
    private Long userId;

    /**
     * 用户外部编号
     */
    private String userRefId;

    /**
     * 手机号
     */
    private String mobile;

    /**
     * 会员卡号
     */
    private String cardNo;

    /**
     * 当前积分
     */
    private BigDecimal currentBonus;

    /**
     * 变更积分
     */
    private BigDecimal changeBonus;

    /**
     * 变更时间
     */
    private LocalDateTime changeTime;

    /**
     * 积分事件
     */
    private Integer bonusEvent;

    /**
     * 发送时间
     */
    private LocalDateTime sendTime;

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

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public BigDecimal getCurrentBonus() {
        return currentBonus;
    }

    public void setCurrentBonus(BigDecimal currentBonus) {
        this.currentBonus = currentBonus;
    }

    public BigDecimal getChangeBonus() {
        return changeBonus;
    }

    public void setChangeBonus(BigDecimal changeBonus) {
        this.changeBonus = changeBonus;
    }

    public LocalDateTime getChangeTime() {
        return changeTime;
    }

    public void setChangeTime(LocalDateTime changeTime) {
        this.changeTime = changeTime;
    }

    public Integer getBonusEvent() {
        return bonusEvent;
    }

    public void setBonusEvent(Integer bonusEvent) {
        this.bonusEvent = bonusEvent;
    }

    public LocalDateTime getSendTime() {
        return sendTime;
    }

    public void setSendTime(LocalDateTime sendTime) {
        this.sendTime = sendTime;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }
}
