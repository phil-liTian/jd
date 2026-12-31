package com.jd.mallcoo.crm.mp.contract.response.dto;

import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;

/**
 * @author YUANCHENGMAN
 * @date 2020-11-13
 */
public class ReturnConsumeStatusDTO {
    /**
     * 退货退积分逻辑状态，2107=需要补积分差值
     */
    @ApiModelProperty("退货退积分逻辑状态，2107=需要补积分差值")
    private int code;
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
    @ApiModelProperty("退积分异常提示")
    private String bonusErrMsg;

    public int getCode() {
        return code;
    }

    public void setCode(int code) {
        this.code = code;
    }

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
}
