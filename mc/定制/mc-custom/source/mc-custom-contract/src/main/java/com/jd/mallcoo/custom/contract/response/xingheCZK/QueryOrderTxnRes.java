package com.jd.mallcoo.custom.contract.response.xingheCZK;

import java.util.List;

/**
 * 直接返回 json 卡内容，不是全部json 不用继承
 */
public class QueryOrderTxnRes {
    /**
     * 订单信息
     */
    private OrderTxn orderTxn;

    /**
     * 订单详情信息列表
     */
    private List<OrderTxnDetail> orderTxnList;

    public OrderTxn getOrderTxn() {
        return orderTxn;
    }

    public void setOrderTxn(OrderTxn orderTxn) {
        this.orderTxn = orderTxn;
    }

    public List<OrderTxnDetail> getOrderTxnList() {
        return orderTxnList;
    }

    public void setOrderTxnList(List<OrderTxnDetail> orderTxnList) {
        this.orderTxnList = orderTxnList;
    }

    public static class OrderTxn {
        /**
         * 创建时间
         */
        private long createTimestamp;

        /**
         * 创建用户
         */
        private String createUser;

        /**
         * 交易渠道
         */
        private String motChannel;

        /**
         * 客户序号
         */
        private String motCustSeq;

        /**
         * 折扣金额
         */
        private int motDiscountAmount;

        /**
         * 发卡机构号
         */
        private String motIssuerId;

        /**
         * 门店号
         */
        private String motMerId;

        /**
         * 是否需要取货通知
         */
        private String motNeedPickNotice;

        /**
         * 订单号
         */
        private String motOrderId;

        /**
         * 订单数量
         */
        private int motOrderNum;

        /**
         * 订单类型
         */
        private String motOrderType;

        /**
         * 支付渠道
         */
        private String motPayChannel;

        /**
         * 记账日期
         */
        private String motPostingTime;

        /**
         * 优惠类型
         */
        private String motPromotionType;

        /**
         * 订单状态
         */
        private String motStatus;

        /**
         * 订单金额
         */
        private int motTotalAmount;

        /**
         * 订单支付金额
         */
        private int motTotalPayAmount;

        /**
         * 交易日期
         */
        private String motTranDate;

        /**
         * 交易时间
         */
        private String motTranTime;

        /**
         * 交易流水号
         */
        private String motTxnId;

        /**
         * 账户类型
         */
        private String motType;

        /**
         * 显示支付金额
         */
        private int showPayAmount;

        /**
         * 更新时间
         */
        private long updateTimestamp;

        /**
         * 更新用户
         */
        private String updateUser;

        // getters and setters...


        public long getCreateTimestamp() {
            return createTimestamp;
        }

        public void setCreateTimestamp(long createTimestamp) {
            this.createTimestamp = createTimestamp;
        }

        public String getCreateUser() {
            return createUser;
        }

        public void setCreateUser(String createUser) {
            this.createUser = createUser;
        }

        public String getMotChannel() {
            return motChannel;
        }

        public void setMotChannel(String motChannel) {
            this.motChannel = motChannel;
        }

        public String getMotCustSeq() {
            return motCustSeq;
        }

        public void setMotCustSeq(String motCustSeq) {
            this.motCustSeq = motCustSeq;
        }

        public int getMotDiscountAmount() {
            return motDiscountAmount;
        }

        public void setMotDiscountAmount(int motDiscountAmount) {
            this.motDiscountAmount = motDiscountAmount;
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

        public String getMotNeedPickNotice() {
            return motNeedPickNotice;
        }

        public void setMotNeedPickNotice(String motNeedPickNotice) {
            this.motNeedPickNotice = motNeedPickNotice;
        }

        public String getMotOrderId() {
            return motOrderId;
        }

        public void setMotOrderId(String motOrderId) {
            this.motOrderId = motOrderId;
        }

        public int getMotOrderNum() {
            return motOrderNum;
        }

        public void setMotOrderNum(int motOrderNum) {
            this.motOrderNum = motOrderNum;
        }

        public String getMotOrderType() {
            return motOrderType;
        }

        public void setMotOrderType(String motOrderType) {
            this.motOrderType = motOrderType;
        }

        public String getMotPayChannel() {
            return motPayChannel;
        }

        public void setMotPayChannel(String motPayChannel) {
            this.motPayChannel = motPayChannel;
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

        public int getMotTotalAmount() {
            return motTotalAmount;
        }

        public void setMotTotalAmount(int motTotalAmount) {
            this.motTotalAmount = motTotalAmount;
        }

        public int getMotTotalPayAmount() {
            return motTotalPayAmount;
        }

        public void setMotTotalPayAmount(int motTotalPayAmount) {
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

        public int getShowPayAmount() {
            return showPayAmount;
        }

        public void setShowPayAmount(int showPayAmount) {
            this.showPayAmount = showPayAmount;
        }

        public long getUpdateTimestamp() {
            return updateTimestamp;
        }

        public void setUpdateTimestamp(long updateTimestamp) {
            this.updateTimestamp = updateTimestamp;
        }

        public String getUpdateUser() {
            return updateUser;
        }

        public void setUpdateUser(String updateUser) {
            this.updateUser = updateUser;
        }
    }

    public static class OrderTxnDetail {
        /**
         * 创建时间
         */
        private long createTime;

        /**
         * 金额
         */
        private long motdAmount;

        /**
         * 卡号
         */
        private String motdCardNo;

        /**
         * 交易明细
         */
        private String motdDetailTxnSeq;

        /**
         * 后台账务系统流水号
         */
        private String motdLmsTxnId;

        /**
         * 实际支付金额
         */
        private long motdPayAmount;

        /**
         * 卡商品编号
         */
        private String motdProductId;

        /**
         * 优惠金额
         */
        private long motdPromotionAmount;

        /**
         * 交易流水号
         */
        private String motdTxnId;

        // getters and setters...


        public long getCreateTime() {
            return createTime;
        }

        public void setCreateTime(long createTime) {
            this.createTime = createTime;
        }

        public long getMotdAmount() {
            return motdAmount;
        }

        public void setMotdAmount(long motdAmount) {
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

        public long getMotdPayAmount() {
            return motdPayAmount;
        }

        public void setMotdPayAmount(long motdPayAmount) {
            this.motdPayAmount = motdPayAmount;
        }

        public String getMotdProductId() {
            return motdProductId;
        }

        public void setMotdProductId(String motdProductId) {
            this.motdProductId = motdProductId;
        }

        public long getMotdPromotionAmount() {
            return motdPromotionAmount;
        }

        public void setMotdPromotionAmount(long motdPromotionAmount) {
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
