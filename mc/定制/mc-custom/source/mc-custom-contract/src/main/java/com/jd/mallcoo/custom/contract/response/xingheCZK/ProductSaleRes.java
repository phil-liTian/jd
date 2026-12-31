package com.jd.mallcoo.custom.contract.response.xingheCZK;

import java.util.List;

/**
 * 卡片售卖
 */
public class ProductSaleRes {
    private String billNo;
    private String buyChannel;
    private String buyerMobile;
    private String cardNum;
    private List<CardTransInfo> cardTransInfoArray;
    private String channel;
    private String custSeq;
    private String holderMobile;
    private String issuerId;
    private String merchantNo;
    private String orderPayAmount;
    private String pn;
    private String totalAmount;
    private String transType;
    private String userId;
    private boolean withoutMember;

    public String getBillNo() {
        return billNo;
    }

    public void setBillNo(String billNo) {
        this.billNo = billNo;
    }

    public String getBuyChannel() {
        return buyChannel;
    }

    public void setBuyChannel(String buyChannel) {
        this.buyChannel = buyChannel;
    }

    public String getBuyerMobile() {
        return buyerMobile;
    }

    public void setBuyerMobile(String buyerMobile) {
        this.buyerMobile = buyerMobile;
    }

    public String getCardNum() {
        return cardNum;
    }

    public void setCardNum(String cardNum) {
        this.cardNum = cardNum;
    }

    public List<CardTransInfo> getCardTransInfoArray() {
        return cardTransInfoArray;
    }

    public void setCardTransInfoArray(List<CardTransInfo> cardTransInfoArray) {
        this.cardTransInfoArray = cardTransInfoArray;
    }

    public String getChannel() {
        return channel;
    }

    public void setChannel(String channel) {
        this.channel = channel;
    }

    public String getCustSeq() {
        return custSeq;
    }

    public void setCustSeq(String custSeq) {
        this.custSeq = custSeq;
    }

    public String getHolderMobile() {
        return holderMobile;
    }

    public void setHolderMobile(String holderMobile) {
        this.holderMobile = holderMobile;
    }

    public String getIssuerId() {
        return issuerId;
    }

    public void setIssuerId(String issuerId) {
        this.issuerId = issuerId;
    }

    public String getMerchantNo() {
        return merchantNo;
    }

    public void setMerchantNo(String merchantNo) {
        this.merchantNo = merchantNo;
    }

    public String getOrderPayAmount() {
        return orderPayAmount;
    }

    public void setOrderPayAmount(String orderPayAmount) {
        this.orderPayAmount = orderPayAmount;
    }

    public String getPn() {
        return pn;
    }

    public void setPn(String pn) {
        this.pn = pn;
    }

    public String getTotalAmount() {
        return totalAmount;
    }

    public void setTotalAmount(String totalAmount) {
        this.totalAmount = totalAmount;
    }

    public String getTransType() {
        return transType;
    }

    public void setTransType(String transType) {
        this.transType = transType;
    }

    public String getUserId() {
        return userId;
    }

    public void setUserId(String userId) {
        this.userId = userId;
    }

    public boolean isWithoutMember() {
        return withoutMember;
    }

    public void setWithoutMember(boolean withoutMember) {
        this.withoutMember = withoutMember;
    }

    public static class CardTransInfo {
        private String amount;
        private String cardHolderMobile;
        private String cardNo;
        private String cardSeq;
        private String payAmount;
        private String productId;
        private int productNum;

        public String getAmount() {
            return amount;
        }

        public void setAmount(String amount) {
            this.amount = amount;
        }

        public String getCardHolderMobile() {
            return cardHolderMobile;
        }

        public void setCardHolderMobile(String cardHolderMobile) {
            this.cardHolderMobile = cardHolderMobile;
        }

        public String getCardNo() {
            return cardNo;
        }

        public void setCardNo(String cardNo) {
            this.cardNo = cardNo;
        }

        public String getCardSeq() {
            return cardSeq;
        }

        public void setCardSeq(String cardSeq) {
            this.cardSeq = cardSeq;
        }

        public String getPayAmount() {
            return payAmount;
        }

        public void setPayAmount(String payAmount) {
            this.payAmount = payAmount;
        }

        public String getProductId() {
            return productId;
        }

        public void setProductId(String productId) {
            this.productId = productId;
        }

        public int getProductNum() {
            return productNum;
        }

        public void setProductNum(int productNum) {
            this.productNum = productNum;
        }
    }
}
