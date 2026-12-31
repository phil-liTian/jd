package com.jd.mallcoo.crm.message.api;

import com.fasterxml.jackson.annotation.JsonProperty;

import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * 积分清零提醒 API 消息
 *
 * @author yuanchengman
 * @date 2021-07-30
 */
public class BonusClearRemindApiMsg extends BaseApiMsg {
    /**
     * 手机号
     */
    @JsonProperty("Mobile")
    private String mobile;

    /**
     * 过期时间当天将要过期的积分总值
     */
    @JsonProperty("CurExpireScore")
    private Integer currentExpireBonus;

    /**
     * 在过期时间前要过期的总积分
     */
    @JsonProperty("TotalExpireScore")
    private Integer totalExpireBonus;

    /**
     * 过期时间
     */
    @JsonProperty("ExpireTime")
    private LocalDateTime expireTime;

    /**
     * 发送时间
     */
    @JsonProperty("SendTime")
    private LocalDateTime sendTime;

    /**
     * 当前用户可用积分
     */
    @JsonProperty("UsableBonus")
    private BigDecimal usableBonus;

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public Integer getCurrentExpireBonus() {
        return currentExpireBonus;
    }

    public void setCurrentExpireBonus(Integer currentExpireBonus) {
        this.currentExpireBonus = currentExpireBonus;
    }

    public Integer getTotalExpireBonus() {
        return totalExpireBonus;
    }

    public void setTotalExpireBonus(Integer totalExpireBonus) {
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
