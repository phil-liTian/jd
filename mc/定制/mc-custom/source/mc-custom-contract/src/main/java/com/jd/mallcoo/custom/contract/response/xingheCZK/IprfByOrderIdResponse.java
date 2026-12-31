package com.jd.mallcoo.custom.contract.response.xingheCZK;

/**
 * 订单号退货接口
 */
public class IprfByOrderIdResponse {
    /**
     * 卡号
     */
    private String cardNo;
    /**
     * 商户流水号
     */
    private String resId;
    /**
     * 退货金额
     */
    private String txnAmount;
    /**
     * 退货后余额
     */
    private String afterBalance;


    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public String getResId() {
        return resId;
    }

    public void setResId(String resId) {
        this.resId = resId;
    }

    public String getTxnAmount() {
        return txnAmount;
    }

    public void setTxnAmount(String txnAmount) {
        this.txnAmount = txnAmount;
    }

    public String getAfterBalance() {
        return afterBalance;
    }

    public void setAfterBalance(String afterBalance) {
        this.afterBalance = afterBalance;
    }
}
