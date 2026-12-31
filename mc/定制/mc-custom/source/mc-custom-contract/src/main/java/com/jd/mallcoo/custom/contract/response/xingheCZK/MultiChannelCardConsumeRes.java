package com.jd.mallcoo.custom.contract.response.xingheCZK;

import java.util.List;

public class MultiChannelCardConsumeRes {

    /**
     * 应答码
     */
    private String code;

    /**
     * 应答信息
     */
    private String msg;

    /**
     * 消费结果数据
     */
    private MultiCardAutoConsumeData multiCardAutoConsumeData;

    public String getCode() {
        return code;
    }

    public void setCode(String code) {
        this.code = code;
    }

    public String getMsg() {
        return msg;
    }

    public void setMsg(String msg) {
        this.msg = msg;
    }

    public MultiCardAutoConsumeData getMultiCardAutoConsumeData() {
        return multiCardAutoConsumeData;
    }

    public void setMultiCardAutoConsumeData(MultiCardAutoConsumeData multiCardAutoConsumeData) {
        this.multiCardAutoConsumeData = multiCardAutoConsumeData;
    }

    public static class MultiCardAutoConsumeData {
        /**
         * 应答码
         */
        private String code;

        /**
         * 应答信息
         */
        private String msg;

        /**
         * 平台流水号
         */
        private String motTxnId;

        /**
         * 分账优惠金额
         */
        private String splitDisAmount;

        /**
         * 消费卡明细
         */
        private List<DecreaseCardsPointsData> decreaseCardsPointsData;

        // getters and setters

        public String getCode() {
            return code;
        }

        public void setCode(String code) {
            this.code = code;
        }

        public String getMsg() {
            return msg;
        }

        public void setMsg(String msg) {
            this.msg = msg;
        }

        public String getMotTxnId() {
            return motTxnId;
        }

        public void setMotTxnId(String motTxnId) {
            this.motTxnId = motTxnId;
        }

        public String getSplitDisAmount() {
            return splitDisAmount;
        }

        public void setSplitDisAmount(String splitDisAmount) {
            this.splitDisAmount = splitDisAmount;
        }

        public List<DecreaseCardsPointsData> getDecreaseCardsPointsData() {
            return decreaseCardsPointsData;
        }

        public void setDecreaseCardsPointsData(List<DecreaseCardsPointsData> decreaseCardsPointsData) {
            this.decreaseCardsPointsData = decreaseCardsPointsData;
        }
    }

    public static class DecreaseCardsPointsData {
        /**
         * 余额（分）
         */
        private String balancePoints;

        /**
         * 订单号
         */
        private String billNo;

        /**
         * 卡号
         */
        private String cardNo;

        /**
         * 有效期 (年年月月)
         */
        private String expiryDate;

        /**
         * 消费金额（分）
         */
        private String points;

        /**
         * 终端号
         */
        private String terminal;

        /**
         * 交易日期
         */
        private String txndate;

        /**
         * 交易时间
         */
        private String txntime;

        /**
         * 流水号
         */
        private String txnid;

        // getters and setters


        public String getBalancePoints() {
            return balancePoints;
        }

        public void setBalancePoints(String balancePoints) {
            this.balancePoints = balancePoints;
        }

        public String getBillNo() {
            return billNo;
        }

        public void setBillNo(String billNo) {
            this.billNo = billNo;
        }

        public String getCardNo() {
            return cardNo;
        }

        public void setCardNo(String cardNo) {
            this.cardNo = cardNo;
        }

        public String getExpiryDate() {
            return expiryDate;
        }

        public void setExpiryDate(String expiryDate) {
            this.expiryDate = expiryDate;
        }

        public String getPoints() {
            return points;
        }

        public void setPoints(String points) {
            this.points = points;
        }

        public String getTerminal() {
            return terminal;
        }

        public void setTerminal(String terminal) {
            this.terminal = terminal;
        }

        public String getTxndate() {
            return txndate;
        }

        public void setTxndate(String txndate) {
            this.txndate = txndate;
        }

        public String getTxntime() {
            return txntime;
        }

        public void setTxntime(String txntime) {
            this.txntime = txntime;
        }

        public String getTxnid() {
            return txnid;
        }

        public void setTxnid(String txnid) {
            this.txnid = txnid;
        }
    }
}
