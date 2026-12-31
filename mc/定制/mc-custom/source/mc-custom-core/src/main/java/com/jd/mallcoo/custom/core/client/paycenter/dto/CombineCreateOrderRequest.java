package com.jd.mallcoo.custom.core.client.paycenter.dto;

import lombok.Data;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.HashMap;
import java.util.List;

/**
 * @author jiangzhiwei15
 */
public class CombineCreateOrderRequest {
    /**
     * 订单编号
     */
    private String combineOrderNo;

    /**
     * 订单号冗余，todo:这个接口会去掉，需要等支付中心修改
     */
    private String orderNo;

    /**
     * 总订单金额，todo:这个接口会去掉，需要等支付中心修改
     */
    private Double amount;

    /**
     * 商场ID
     */
    private Long mallId;

    /**
     * 支付总金额
     */
    private Double totalAmount;


    /**
     * 订单标题
     */
    private String orderDes;

    /**
     * 交易发起人
     */
    private long userId;

    /**
     * 过期时间（分钟）
     */
    private int expireMintues;

    /**
     * 应用类型（交易中心）
     */
    private int payTarget;

    /**
     * 支付成功时跳转的Url
     */
    private String returnUrl;

    /**
     * 交易创建时间
     */
    private LocalDateTime createTime;

    /**
     * 订单详细信息，可包含如团购ID等信息
     */
    private HashMap<String, String> body;


    /**
     * 支付单列表
     */
    private List<SubPaymentOrder> paymentOrderList;

    public String getCombineOrderNo() {
        return combineOrderNo;
    }

    public void setCombineOrderNo(String combineOrderNo) {
        this.combineOrderNo = combineOrderNo;
    }

    public Long getMallId() {
        return mallId;
    }

    public void setMallId(Long mallId) {
        this.mallId = mallId;
    }

    public Double getTotalAmount() {
        return totalAmount;
    }

    public void setTotalAmount(Double totalAmount) {
        this.totalAmount = totalAmount;
    }

    public String getOrderDes() {
        return orderDes;
    }

    public void setOrderDes(String orderDes) {
        this.orderDes = orderDes;
    }

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public int getExpireMintues() {
        return expireMintues;
    }

    public void setExpireMintues(int expireMintues) {
        this.expireMintues = expireMintues;
    }

    public int getPayTarget() {
        return payTarget;
    }

    public void setPayTarget(int payTarget) {
        this.payTarget = payTarget;
    }

    public String getReturnUrl() {
        return returnUrl;
    }

    public void setReturnUrl(String returnUrl) {
        this.returnUrl = returnUrl;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public HashMap<String, String> getBody() {
        return body;
    }

    public void setBody(HashMap<String, String> body) {
        this.body = body;
    }

    public List<SubPaymentOrder> getPaymentOrderList() {
        return paymentOrderList;
    }

    public void setPaymentOrderList(List<SubPaymentOrder> paymentOrderList) {
        this.paymentOrderList = paymentOrderList;
    }

    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
    }

    public Double getAmount() {
        return amount;
    }

    public void setAmount(Double amount) {
        this.amount = amount;
    }

    /**
     * 订单
     */
    public static class SubPaymentOrder {
        /**
         * 商户订单编号
         */
        private String orderNo;

        /**
         * 商户ID，支持通过shopid自动定位到商户号
         */
        private Long shopId;

        /**
         * 支付金额
         */
        private Double amount;

        /**
         * 订单标题
         */
        private String orderDes;

        /**
         * 分账相关描述
         */
        private SharingDataExtend sharingDataExtend;

        /**
         * 分账信息
         */
        public static class SharingDataExtend {

            /// <summary>
            /// 分账信息
            /// </summary>
            private List<SharingData> sharingData;

            /**
             * 是否要冻结
             */
            private  Boolean needFreeze;

            /**
             * 是否要分账
             */
            private Boolean needShare;

            public Boolean getNeedFreeze() {
                return needFreeze;
            }

            public void setNeedFreeze(Boolean needFreeze) {
                this.needFreeze = needFreeze;
            }

            public Boolean getNeedShare() {
                return needShare;
            }

            public void setNeedShare(Boolean needShare) {
                this.needShare = needShare;
            }

            public List<SharingData> getSharingData() {
                return sharingData;
            }

            public void setSharingData(List<SharingData> sharingData) {
                this.sharingData = sharingData;
            }
        }

        public static  class SharingData{}


        public SharingDataExtend getSharingDataExtend() {
            return sharingDataExtend;
        }

        public void setSharingDataExtend(SharingDataExtend sharingDataExtend) {
            this.sharingDataExtend = sharingDataExtend;
        }

        public String getOrderNo() {
            return orderNo;
        }

        public void setOrderNo(String orderNo) {
            this.orderNo = orderNo;
        }

        public Long getShopId() {
            return shopId;
        }

        public void setShopId(Long shopId) {
            this.shopId = shopId;
        }

        public Double getAmount() {
            return amount;
        }

        public void setAmount(Double amount) {
            this.amount = amount;
        }

        public String getOrderDes() {
            return orderDes;
        }

        public void setOrderDes(String orderDes) {
            this.orderDes = orderDes;
        }
    }

}
