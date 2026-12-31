package com.jd.mallcoo.crm.contract.response.dto;

import java.math.BigDecimal;

/**
 * @author zzc
 */
public class ReturnConsumeDTO {
    /**
     * 整单异步处理状态
     */
    private int syncState;
    /**
     * 单据异常提示
     */
    private String errMsg;

    /**
     * 当前处理的退单ID
     */
    private long currentReturnId;

    /**
     * 积分异步处理状态
     */
    private int bonusSyncState;
    /**
     * 积分差值
     */
    private BigDecimal bonusDifference;
    /**
     * 退积分异常提示
     */
    private String bonusErrMsg;

    /**
     * 实际扣除积分
     */
    private BigDecimal realBonus;
    /**
     * 扣除消费积分(应扣积分)
     */
    private BigDecimal consumeBonus;

    /**
     * 当前卡级Id
     */
    private Long cardTypeId;

    public int getSyncState() {
        return syncState;
    }

    public void setSyncState(int syncState) {
        this.syncState = syncState;
    }

    public String getErrMsg() {
        return errMsg;
    }

    public void setErrMsg(String errMsg) {
        this.errMsg = errMsg;
    }

    public long getCurrentReturnId() {
        return currentReturnId;
    }

    public void setCurrentReturnId(long currentReturnId) {
        this.currentReturnId = currentReturnId;
    }

    public int getBonusSyncState() {
        return bonusSyncState;
    }

    public void setBonusSyncState(int bonusSyncState) {
        this.bonusSyncState = bonusSyncState;
    }

    public BigDecimal getBonusDifference() {
        return bonusDifference;
    }

    public void setBonusDifference(BigDecimal bonusDifference) {
        this.bonusDifference = bonusDifference;
    }

    public String getBonusErrMsg() {
        return bonusErrMsg;
    }

    public void setBonusErrMsg(String bonusErrMsg) {
        this.bonusErrMsg = bonusErrMsg;
    }

    public BigDecimal getRealBonus() {
        return realBonus;
    }

    public void setRealBonus(BigDecimal realBonus) {
        this.realBonus = realBonus;
    }

    public BigDecimal getConsumeBonus() {
        return consumeBonus;
    }

    public void setConsumeBonus(BigDecimal consumeBonus) {
        this.consumeBonus = consumeBonus;
    }

    public Long getCardTypeId() {
        return cardTypeId;
    }

    public void setCardTypeId(Long cardTypeId) {
        this.cardTypeId = cardTypeId;
    }
}
