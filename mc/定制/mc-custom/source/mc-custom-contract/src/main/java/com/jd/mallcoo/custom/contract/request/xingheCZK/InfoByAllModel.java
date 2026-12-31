package com.jd.mallcoo.custom.contract.request.xingheCZK;

import com.fasterxml.jackson.annotation.JsonProperty;

import java.util.List;

public class InfoByAllModel {
    @JsonProperty("ibaData")
    private IbaData ibaData;

    public IbaData getIbaData() {
        return ibaData;
    }

    public void setIbaData(IbaData ibaData) {
        this.ibaData = ibaData;
    }

    public static class IbaData {
        @JsonProperty("cards")
        private List<Card> cards;

        @JsonProperty("codeMsg")
        private CodeMsg codeMsg;

        public List<Card> getCards() {
            return cards;
        }

        public void setCards(List<Card> cards) {
            this.cards = cards;
        }

        public CodeMsg getCodeMsg() {
            return codeMsg;
        }

        public void setCodeMsg(CodeMsg codeMsg) {
            this.codeMsg = codeMsg;
        }
    }

    public static class Card {
        @JsonProperty("activedDate")
        private String activedDate;
        @JsonProperty("addHotDate")
        private String addHotDate;
        @JsonProperty("balance")
        private String balance;
        @JsonProperty("cardNo")
        private String cardNo;
        @JsonProperty("deleteHotDate")
        private String deleteHotDate;
        @JsonProperty("expiredDate")
        private String expiredDate;
        @JsonProperty("hotReason")
        private String hotReason;
        @JsonProperty("hotReasonName")
        private String hotReasonName;
        @JsonProperty("issueDate")
        private String issueDate;
        @JsonProperty("issuerCreateUser")
        private String issuerCreateUser;
        @JsonProperty("loyaltyClub")
        private String loyaltyClub;
        @JsonProperty("loyaltyClubName")
        private String loyaltyClubName;
        @JsonProperty("pinRetry")
        private String pinRetry;
        @JsonProperty("status")
        private String status;
        @JsonProperty("statusName")
        private String statusName;

        // 添加对应字段的getter和setter方法

        public String getActivedDate() {
            return activedDate;
        }

        public void setActivedDate(String activedDate) {
            this.activedDate = activedDate;
        }

        public String getAddHotDate() {
            return addHotDate;
        }

        public void setAddHotDate(String addHotDate) {
            this.addHotDate = addHotDate;
        }

        public String getBalance() {
            return balance;
        }

        public void setBalance(String balance) {
            this.balance = balance;
        }

        public String getCardNo() {
            return cardNo;
        }

        public void setCardNo(String cardNo) {
            this.cardNo = cardNo;
        }

        public String getDeleteHotDate() {
            return deleteHotDate;
        }

        public void setDeleteHotDate(String deleteHotDate) {
            this.deleteHotDate = deleteHotDate;
        }

        public String getExpiredDate() {
            return expiredDate;
        }

        public void setExpiredDate(String expiredDate) {
            this.expiredDate = expiredDate;
        }

        public String getHotReason() {
            return hotReason;
        }

        public void setHotReason(String hotReason) {
            this.hotReason = hotReason;
        }

        public String getHotReasonName() {
            return hotReasonName;
        }

        public void setHotReasonName(String hotReasonName) {
            this.hotReasonName = hotReasonName;
        }

        public String getIssueDate() {
            return issueDate;
        }

        public void setIssueDate(String issueDate) {
            this.issueDate = issueDate;
        }

        public String getIssuerCreateUser() {
            return issuerCreateUser;
        }

        public void setIssuerCreateUser(String issuerCreateUser) {
            this.issuerCreateUser = issuerCreateUser;
        }

        public String getLoyaltyClub() {
            return loyaltyClub;
        }

        public void setLoyaltyClub(String loyaltyClub) {
            this.loyaltyClub = loyaltyClub;
        }

        public String getLoyaltyClubName() {
            return loyaltyClubName;
        }

        public void setLoyaltyClubName(String loyaltyClubName) {
            this.loyaltyClubName = loyaltyClubName;
        }

        public String getPinRetry() {
            return pinRetry;
        }

        public void setPinRetry(String pinRetry) {
            this.pinRetry = pinRetry;
        }

        public String getStatus() {
            return status;
        }

        public void setStatus(String status) {
            this.status = status;
        }

        public String getStatusName() {
            return statusName;
        }

        public void setStatusName(String statusName) {
            this.statusName = statusName;
        }
    }

    public static class CodeMsg {
        @JsonProperty("code")
        private String code;
        @JsonProperty("msg")
        private String msg;
        @JsonProperty("success")
        private boolean success;

        // 添加对应字段的getter和setter方法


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

        public boolean isSuccess() {
            return success;
        }

        public void setSuccess(boolean success) {
            this.success = success;
        }
    }
}
