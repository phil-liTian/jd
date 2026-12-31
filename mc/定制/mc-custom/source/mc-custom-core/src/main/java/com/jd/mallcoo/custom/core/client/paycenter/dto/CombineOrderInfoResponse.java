package com.jd.mallcoo.custom.core.client.paycenter.dto;

import com.jd.mallcoo.custom.contract.dto.sanlitun.CombineOrderInfoResult;
import com.jd.mallcoo.custom.contract.dto.sanlitun.CombineOrderPayParamsResult;
import lombok.Data;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.HashMap;
import java.util.List;

/**
 * 查询订单信息
 * @author jiangzhiwei15
 */
public class CombineOrderInfoResponse {
    /**
     * 支付单ID
     */
    private String payOrderId;
    /**
     * 订单号
     */
    private String orderNo;

    /**
     * 金额
     */
    private BigDecimal amount;
    /**
     * 支付状态
     */
    private Integer state;
    /**
     * 订单类型
     */
    private String orderType;
    /**
     * 订单标题
     */
    private String orderTitle;
    /**
     * 第三方支付单号
     */
    private String transactionId;
    /**
     * 支付渠道
     */
    private String payChannel;
    /**
     * 退款单号列表
     */
    private List<String> refundList;
    /**
     * 过期时间秒数
     */
    private int expireSeconds;

    /**
     * 支付时间
     */
    private String paymentTime;
    /**
     * 订单的信息，比如数量、单价等
     */
    private HashMap<String, String> orderInfo;

    /**
     * 当前商场支持的支付渠道
     */
    private List<CombineOrderInfoResult.SupportPayChannel> supportPayChannels;

    /**
     * 支付成功后跳转的页面
     */
    private String returnUrl;
    /**
     * 订单所属用户ID
     */
    private Long userId;

    /**
     * 系统时间
     */
    private String serviceTime;

    /**
     * 过期时间
     */
    private String expireTime;

    public String getPayOrderId() {
        return payOrderId;
    }

    public void setPayOrderId(String payOrderId) {
        this.payOrderId = payOrderId;
    }

    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
    }

    public BigDecimal getAmount() {
        return amount;
    }

    public void setAmount(BigDecimal amount) {
        this.amount = amount;
    }

    public Integer getState() {
        return state;
    }

    public void setState(Integer state) {
        this.state = state;
    }

    public String getOrderType() {
        return orderType;
    }

    public void setOrderType(String orderType) {
        this.orderType = orderType;
    }

    public String getOrderTitle() {
        return orderTitle;
    }

    public void setOrderTitle(String orderTitle) {
        this.orderTitle = orderTitle;
    }

    public String getTransactionId() {
        return transactionId;
    }

    public void setTransactionId(String transactionId) {
        this.transactionId = transactionId;
    }

    public String getPayChannel() {
        return payChannel;
    }

    public void setPayChannel(String payChannel) {
        this.payChannel = payChannel;
    }

    public List<String> getRefundList() {
        return refundList;
    }

    public void setRefundList(List<String> refundList) {
        this.refundList = refundList;
    }

    public int getExpireSeconds() {
        return expireSeconds;
    }

    public void setExpireSeconds(int expireSeconds) {
        this.expireSeconds = expireSeconds;
    }



    public HashMap<String, String> getOrderInfo() {
        return orderInfo;
    }

    public void setOrderInfo(HashMap<String, String> orderInfo) {
        this.orderInfo = orderInfo;
    }

    public List<CombineOrderInfoResult.SupportPayChannel> getSupportPayChannels() {
        return supportPayChannels;
    }

    public void setSupportPayChannels(List<CombineOrderInfoResult.SupportPayChannel> supportPayChannels) {
        this.supportPayChannels = supportPayChannels;
    }

    public String getReturnUrl() {
        return returnUrl;
    }

    public void setReturnUrl(String returnUrl) {
        this.returnUrl = returnUrl;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public String getPaymentTime() {
        return paymentTime;
    }

    public void setPaymentTime(String paymentTime) {
        this.paymentTime = paymentTime;
    }

    public String getServiceTime() {
        return serviceTime;
    }

    public void setServiceTime(String serviceTime) {
        this.serviceTime = serviceTime;
    }

    public String getExpireTime() {
        return expireTime;
    }

    public void setExpireTime(String expireTime) {
        this.expireTime = expireTime;
    }

    @Data
    public static class SupportPayChannel {
        /**
         * 显示的支付渠道名称
         */
        private String channelName;
        /**
         * 支付渠道图标地址
         */
        private String iconUrl;
        /**
         * 支付渠道描述
         */
        private String description;
        /**
         * 支付渠道
         */
        private Integer channel;
        /**
         * 是否显示描述
         */
        private Boolean showDescription;
        /**
         * 排序
         */
        private Integer sort;

        /**
         * 是否支持这个渠道
         */
        private Boolean isSupport;

        /**
         * 不支持支付渠道名称
         */
        private String notSupportReason;

        public String getChannelName() {
            return channelName;
        }

        public void setChannelName(String channelName) {
            this.channelName = channelName;
        }

        public String getIconUrl() {
            return iconUrl;
        }

        public void setIconUrl(String iconUrl) {
            this.iconUrl = iconUrl;
        }

        public String getDescription() {
            return description;
        }

        public void setDescription(String description) {
            this.description = description;
        }

        public Integer getChannel() {
            return channel;
        }

        public void setChannel(Integer channel) {
            this.channel = channel;
        }

        public Boolean getShowDescription() {
            return showDescription;
        }

        public void setShowDescription(Boolean showDescription) {
            this.showDescription = showDescription;
        }

        public Integer getSort() {
            return sort;
        }

        public void setSort(Integer sort) {
            this.sort = sort;
        }

        public Boolean getSupport() {
            return isSupport;
        }

        public void setSupport(Boolean support) {
            isSupport = support;
        }

        public String getNotSupportReason() {
            return notSupportReason;
        }

        public void setNotSupportReason(String notSupportReason) {
            this.notSupportReason = notSupportReason;
        }
    }
}
