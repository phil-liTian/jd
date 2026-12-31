package com.jd.mallcoo.custom.contract.response.xingheCZK;

import java.util.List;

public class CardTransInformationRes {
    /**
     * 卡交易列表结构体
     */
    private List<CardTxn> cardTxns;

    /**
     * 应答信息结构体
     */
    private CodeMsg codeMsg;

    /**
     * 总数量
     */
    private String total;

    // getters and setters...


    public List<CardTxn> getCardTxns() {
        return cardTxns;
    }

    public void setCardTxns(List<CardTxn> cardTxns) {
        this.cardTxns = cardTxns;
    }

    public CodeMsg getCodeMsg() {
        return codeMsg;
    }

    public void setCodeMsg(CodeMsg codeMsg) {
        this.codeMsg = codeMsg;
    }

    public String getTotal() {
        return total;
    }

    public void setTotal(String total) {
        this.total = total;
    }

    public static class CardTxn {
        /**
         * 交易对应的卡号
         */
        private String cardNo;

        /**
         * 公司名称
         */
        private String corporateName;

        /**
         * 公司号
         */
        private String corporateNo;

        /**
         * 交易渠道
         */
        private String inputChannel;

        /**
         * 交易渠道名称
         */
        private String inputChannelName;

        /**
         * 俱乐部代码
         */
        private String loyaltyClub;

        /**
         * 俱乐部名称
         */
        private String loyaltyClubDesc;

        /**
         * 门店号
         */
        private String merchantNo;

        /**
         * 门店名称
         */
        private String merchantName;

        /**
         * 终端号
         */
        private String termNo;

        /**
         * 交易类型
         */
        private String txnCode;

        /**
         * 交易日期
         */
        private String txnDate;

        /**
         * 交易id，银商后台交易唯一流水号
         */
        private String txnId;

        /**
         * 交易类型名称
         */
        private String txnName;

        /**
         * 交易时间，hhmmss
         */
        private String txnTime;

        /**
         * 上调金额
         */
        private String adjustAmount;

        /**
         * 上调金额点数表示，单位为分
         */
        private String adjustPoints;

        /**
         * 下调金额
         */
        private String downAmount;

        /**
         * 下调金额点数
         */
        private String downPoints;

        /**
         * 余额金额
         */
        private String balanceAmount;

        /**
         * 余额点数表示，单位为分
         */
        private String balancePoints;

        /**
         * 交易金额
         */
        private String txnAmount;

        /**
         * 交易金额点数表示，单位为分
         */
        private String txnPoints;

        /**
         * 转出金额
         */
        private String transferAmount;

        /**
         * 转出金额点数表示，单位为分
         */
        private String transferPoints;

        /**
         * 转入金额
         */
        private String earnAmount;

        /**
         * 转入金额点数表示，单位为分
         */
        private String earnPoints;

        /**
         * 消费金额
         */
        private String redeemAmount;

        /**
         * 消费金额点数表示，单位为分
         */
        private String redeemPoints;

        // getters and setters...

        public String getCardNo() {
            return cardNo;
        }

        public void setCardNo(String cardNo) {
            this.cardNo = cardNo;
        }

        public String getCorporateName() {
            return corporateName;
        }

        public void setCorporateName(String corporateName) {
            this.corporateName = corporateName;
        }

        public String getCorporateNo() {
            return corporateNo;
        }

        public void setCorporateNo(String corporateNo) {
            this.corporateNo = corporateNo;
        }

        public String getInputChannel() {
            return inputChannel;
        }

        public void setInputChannel(String inputChannel) {
            this.inputChannel = inputChannel;
        }

        public String getInputChannelName() {
            return inputChannelName;
        }

        public void setInputChannelName(String inputChannelName) {
            this.inputChannelName = inputChannelName;
        }

        public String getLoyaltyClub() {
            return loyaltyClub;
        }

        public void setLoyaltyClub(String loyaltyClub) {
            this.loyaltyClub = loyaltyClub;
        }

        public String getLoyaltyClubDesc() {
            return loyaltyClubDesc;
        }

        public void setLoyaltyClubDesc(String loyaltyClubDesc) {
            this.loyaltyClubDesc = loyaltyClubDesc;
        }

        public String getMerchantNo() {
            return merchantNo;
        }

        public void setMerchantNo(String merchantNo) {
            this.merchantNo = merchantNo;
        }

        public String getMerchantName() {
            return merchantName;
        }

        public void setMerchantName(String merchantName) {
            this.merchantName = merchantName;
        }

        public String getTermNo() {
            return termNo;
        }

        public void setTermNo(String termNo) {
            this.termNo = termNo;
        }

        public String getTxnCode() {
            return txnCode;
        }

        public void setTxnCode(String txnCode) {
            this.txnCode = txnCode;
        }

        public String getTxnDate() {
            return txnDate;
        }

        public void setTxnDate(String txnDate) {
            this.txnDate = txnDate;
        }

        public String getTxnId() {
            return txnId;
        }

        public void setTxnId(String txnId) {
            this.txnId = txnId;
        }

        public String getTxnName() {
            return txnName;
        }

        public void setTxnName(String txnName) {
            this.txnName = txnName;
        }

        public String getTxnTime() {
            return txnTime;
        }

        public void setTxnTime(String txnTime) {
            this.txnTime = txnTime;
        }

        public String getAdjustAmount() {
            return adjustAmount;
        }

        public void setAdjustAmount(String adjustAmount) {
            this.adjustAmount = adjustAmount;
        }

        public String getAdjustPoints() {
            return adjustPoints;
        }

        public void setAdjustPoints(String adjustPoints) {
            this.adjustPoints = adjustPoints;
        }

        public String getDownAmount() {
            return downAmount;
        }

        public void setDownAmount(String downAmount) {
            this.downAmount = downAmount;
        }

        public String getDownPoints() {
            return downPoints;
        }

        public void setDownPoints(String downPoints) {
            this.downPoints = downPoints;
        }

        public String getBalanceAmount() {
            return balanceAmount;
        }

        public void setBalanceAmount(String balanceAmount) {
            this.balanceAmount = balanceAmount;
        }

        public String getBalancePoints() {
            return balancePoints;
        }

        public void setBalancePoints(String balancePoints) {
            this.balancePoints = balancePoints;
        }

        public String getTxnAmount() {
            return txnAmount;
        }

        public void setTxnAmount(String txnAmount) {
            this.txnAmount = txnAmount;
        }

        public String getTxnPoints() {
            return txnPoints;
        }

        public void setTxnPoints(String txnPoints) {
            this.txnPoints = txnPoints;
        }

        public String getTransferAmount() {
            return transferAmount;
        }

        public void setTransferAmount(String transferAmount) {
            this.transferAmount = transferAmount;
        }

        public String getTransferPoints() {
            return transferPoints;
        }

        public void setTransferPoints(String transferPoints) {
            this.transferPoints = transferPoints;
        }

        public String getEarnAmount() {
            return earnAmount;
        }

        public void setEarnAmount(String earnAmount) {
            this.earnAmount = earnAmount;
        }

        public String getEarnPoints() {
            return earnPoints;
        }

        public void setEarnPoints(String earnPoints) {
            this.earnPoints = earnPoints;
        }

        public String getRedeemAmount() {
            return redeemAmount;
        }

        public void setRedeemAmount(String redeemAmount) {
            this.redeemAmount = redeemAmount;
        }

        public String getRedeemPoints() {
            return redeemPoints;
        }

        public void setRedeemPoints(String redeemPoints) {
            this.redeemPoints = redeemPoints;
        }
    }

    public static class CodeMsg {
        /**
         * 应答码
         */
        private String code;

        /**
         * 应答信息
         */
        private String msg;

        // getters and setters...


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
    }

}
