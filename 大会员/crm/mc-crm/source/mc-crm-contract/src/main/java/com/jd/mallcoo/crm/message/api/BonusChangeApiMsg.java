package com.jd.mallcoo.crm.message.api;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.crm.common.encode.UrlEncode;

import java.time.LocalDateTime;

/**
 * 积分变更 API 消息
 *
 * @author yuanchengman
 * @date 2021-07-30
 */
public class BonusChangeApiMsg extends BaseApiMsg {
    /**
     * 手机号
     */
    @JsonProperty("Mobile")
    private String mobile;

    /**
     * 会员卡号
     */
    @JsonProperty("MallCardNo")
    private String cardNo;

    /**
     * 当前积分
     */
    @JsonProperty("CurScore")
    private Integer currentBonus;

    /**
     * 变更积分（加积分传正整数，减积分传负整数）
     */
    @JsonProperty("ChangeScore")
    private Integer changeBonus;

    /**
     * 变更时间，格式：yyyy-MM-dd HH:mm:ss
     */
    @JsonProperty("ChangeTime")
    private LocalDateTime changeTime;

    /**
     * 积分事件
     */
    @JsonProperty("ScoreEvent")
    private Integer bonusEvent;

    /**
     * 发送时间
     */
    @JsonProperty("SendTime")
    private LocalDateTime sendTime;

    /**
     * 备注
     */
    @JsonProperty("ChangeRemark")
    @UrlEncode
    private String remark;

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

    public Integer getCurrentBonus() {
        return currentBonus;
    }

    public void setCurrentBonus(Integer currentBonus) {
        this.currentBonus = currentBonus;
    }

    public Integer getChangeBonus() {
        return changeBonus;
    }

    public void setChangeBonus(Integer changeBonus) {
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
