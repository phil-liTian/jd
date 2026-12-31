package com.jd.mallcoo.custom.contract.response.xingheCZK;

import java.util.List;

public class QueryOrderTxnResponse {

    private OrderTxn orderTxn;
    private List<OrderItemTxn> orderTxnList;

    public OrderTxn getOrderTxn() {
        return orderTxn;
    }

    public void setOrderTxn(OrderTxn orderTxn) {
        this.orderTxn = orderTxn;
    }

    public List<OrderItemTxn> getOrderTxnList() {
        return orderTxnList;
    }

    public void setOrderTxnList(List<OrderItemTxn> orderTxnList) {
        this.orderTxnList = orderTxnList;
    }

    public static class OrderTxn {
        private Long createTimestamp;
        private String createUser;
        private String motBuyerMobile;
        private String motChannel;
        private String motIssuerId;
        private String motMerId;
        private String motOrderId;
        private Integer motOrderNum;
        private String motOrderType;
        private String motPostingTime;
        private String motPromotionType;
        private String motStatus;
        private Integer motTotalAmount;
        private Integer motTotalPayAmount;
        private String motTranDate;
        private String motTranTime;
        private String motTxnId;
        private String motType;
        private String updateTimestamp;
        private String updateUser;

        public Long getCreateTimestamp() {
            return createTimestamp;
        }

        public void setCreateTimestamp(Long createTimestamp) {
            this.createTimestamp = createTimestamp;
        }

        public String getCreateUser() {
            return createUser;
        }

        public void setCreateUser(String createUser) {
            this.createUser = createUser;
        }

        public String getMotBuyerMobile() {
            return motBuyerMobile;
        }

        public void setMotBuyerMobile(String motBuyerMobile) {
            this.motBuyerMobile = motBuyerMobile;
        }

        public String getMotChannel() {
            return motChannel;
        }

        public void setMotChannel(String motChannel) {
            this.motChannel = motChannel;
        }

        public String getMotIssuerId() {
            return motIssuerId;
        }

        public void setMotIssuerId(String motIssuerId) {
            this.motIssuerId = motIssuerId;
        }

        public String getMotMerId() {
            return motMerId;
        }

        public void setMotMerId(String motMerId) {
            this.motMerId = motMerId;
        }

        public String getMotOrderId() {
            return motOrderId;
        }

        public void setMotOrderId(String motOrderId) {
            this.motOrderId = motOrderId;
        }

        public Integer getMotOrderNum() {
            return motOrderNum;
        }

        public void setMotOrderNum(Integer motOrderNum) {
            this.motOrderNum = motOrderNum;
        }

        public String getMotOrderType() {
            return motOrderType;
        }

        public void setMotOrderType(String motOrderType) {
            this.motOrderType = motOrderType;
        }

        public String getMotPostingTime() {
            return motPostingTime;
        }

        public void setMotPostingTime(String motPostingTime) {
            this.motPostingTime = motPostingTime;
        }

        public String getMotPromotionType() {
            return motPromotionType;
        }

        public void setMotPromotionType(String motPromotionType) {
            this.motPromotionType = motPromotionType;
        }

        public String getMotStatus() {
            return motStatus;
        }

        public void setMotStatus(String motStatus) {
            this.motStatus = motStatus;
        }

        public Integer getMotTotalAmount() {
            return motTotalAmount;
        }

        public void setMotTotalAmount(Integer motTotalAmount) {
            this.motTotalAmount = motTotalAmount;
        }

        public Integer getMotTotalPayAmount() {
            return motTotalPayAmount;
        }

        public void setMotTotalPayAmount(Integer motTotalPayAmount) {
            this.motTotalPayAmount = motTotalPayAmount;
        }

        public String getMotTranDate() {
            return motTranDate;
        }

        public void setMotTranDate(String motTranDate) {
            this.motTranDate = motTranDate;
        }

        public String getMotTranTime() {
            return motTranTime;
        }

        public void setMotTranTime(String motTranTime) {
            this.motTranTime = motTranTime;
        }

        public String getMotTxnId() {
            return motTxnId;
        }

        public void setMotTxnId(String motTxnId) {
            this.motTxnId = motTxnId;
        }

        public String getMotType() {
            return motType;
        }

        public void setMotType(String motType) {
            this.motType = motType;
        }

        public String getUpdateTimestamp() {
            return updateTimestamp;
        }

        public void setUpdateTimestamp(String updateTimestamp) {
            this.updateTimestamp = updateTimestamp;
        }

        public String getUpdateUser() {
            return updateUser;
        }

        public void setUpdateUser(String updateUser) {
            this.updateUser = updateUser;
        }
    }

    public static class OrderItemTxn {
        private String createTime;
        private String motdAmount;
        private String motdCardNo;
        private String motdDetailTxnSeq;
        private String motdLmsTxnId;
        private String motdPayAmount;
        private String motdProductId;
        private String motdPromotionAmount;
        private String motdTxnId;

        public String getCreateTime() {
            return createTime;
        }

        public void setCreateTime(String createTime) {
            this.createTime = createTime;
        }

        public String getMotdAmount() {
            return motdAmount;
        }

        public void setMotdAmount(String motdAmount) {
            this.motdAmount = motdAmount;
        }

        public String getMotdCardNo() {
            return motdCardNo;
        }

        public void setMotdCardNo(String motdCardNo) {
            this.motdCardNo = motdCardNo;
        }

        public String getMotdDetailTxnSeq() {
            return motdDetailTxnSeq;
        }

        public void setMotdDetailTxnSeq(String motdDetailTxnSeq) {
            this.motdDetailTxnSeq = motdDetailTxnSeq;
        }

        public String getMotdLmsTxnId() {
            return motdLmsTxnId;
        }

        public void setMotdLmsTxnId(String motdLmsTxnId) {
            this.motdLmsTxnId = motdLmsTxnId;
        }

        public String getMotdPayAmount() {
            return motdPayAmount;
        }

        public void setMotdPayAmount(String motdPayAmount) {
            this.motdPayAmount = motdPayAmount;
        }

        public String getMotdProductId() {
            return motdProductId;
        }

        public void setMotdProductId(String motdProductId) {
            this.motdProductId = motdProductId;
        }

        public String getMotdPromotionAmount() {
            return motdPromotionAmount;
        }

        public void setMotdPromotionAmount(String motdPromotionAmount) {
            this.motdPromotionAmount = motdPromotionAmount;
        }

        public String getMotdTxnId() {
            return motdTxnId;
        }

        public void setMotdTxnId(String motdTxnId) {
            this.motdTxnId = motdTxnId;
        }
    }
}
