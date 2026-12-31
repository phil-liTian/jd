package com.jd.mallcoo.crm.message.model;

import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * 积分清零提醒消息
 *
 * @author yuanchengman
 * @date 2021-07-30
 */
public class BonusClearRemindMsg extends BaseMsg {
    /**
     * 用户id
     */
    private Long userId;

    /**
     * 手机号
     */
    private String mobile;

    /**
     * 过期时间当天将要过期的积分总值
     */
    private BigDecimal currentExpireBonus;

    /**
     * 在过期时间前要过期的总积分
     */
    private BigDecimal totalExpireBonus;

    /**
     * 过期时间
     */
    private LocalDateTime expireTime;

    /**
     * 发送时间
     */
    private LocalDateTime sendTime;

    /**
     * 当前用户可用积分
     */
    private BigDecimal usableBonus;

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public BigDecimal getCurrentExpireBonus() {
        return currentExpireBonus;
    }

    public void setCurrentExpireBonus(BigDecimal currentExpireBonus) {
        this.currentExpireBonus = currentExpireBonus;
    }

    public BigDecimal getTotalExpireBonus() {
        return totalExpireBonus;
    }

    public void setTotalExpireBonus(BigDecimal totalExpireBonus) {
        this.totalExpireBonus = totalExpireBonus;
    }

    public LocalDateTime getExpireTime() {
        return expireTime;
    }

    public void setExpireTime(LocalDateTime expireTime) {
        this.expireTime = expireTime;
    }

    public LocalDateTime getSendTime() {
        return sendTime;
    }

    public void setSendTime(LocalDateTime sendTime) {
        this.sendTime = sendTime;
    }

    public BigDecimal getUsableBonus() {
        return usableBonus;
    }

    public void setUsableBonus(BigDecimal usableBonus) {
        this.usableBonus = usableBonus;
    }
}
