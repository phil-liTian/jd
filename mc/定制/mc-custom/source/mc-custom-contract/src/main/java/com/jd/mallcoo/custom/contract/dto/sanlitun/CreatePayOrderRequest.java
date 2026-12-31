package com.jd.mallcoo.custom.contract.dto.sanlitun;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @author jiangzhiwei15
 */
public class CreatePayOrderRequest extends BaseMallIDRequest {
    /**
     * 合并订单号，业务保证唯一
     */
    private String combineOrderNo;



    /**
     * 总订单金额
     */
    private Double totalAmount;
    /**
     * 支付单列表
     */
    private List<SubPaymentOrder> paymentOrderList;
    /**
     * 订单描述
     */
    private String orderDes;
    /**
     * 过期时间，分钟为单位
     */
    private Integer expireMinutes;
    /**
     * 跳转地址
     */
    private String returnUrl;
    /**
     * 创建时间
     */
    private LocalDateTime createTime;

    public String getCombineOrderNo() {
        return combineOrderNo;
    }

    public void setCombineOrderNo(String combineOrderNo) {
        this.combineOrderNo = combineOrderNo;
    }

    public Double getTotalAmount() {
        return totalAmount;
    }

    public void setTotalAmount(Double totalAmount) {
        this.totalAmount = totalAmount;
    }

    public List<SubPaymentOrder> getPaymentOrderList() {
        return paymentOrderList;
    }

    public void setPaymentOrderList(List<SubPaymentOrder> paymentOrderList) {
        this.paymentOrderList = paymentOrderList;
    }

    public String getOrderDes() {
        return orderDes;
    }

    public void setOrderDes(String orderDes) {
        this.orderDes = orderDes;
    }

    public Integer getExpireMinutes() {
        return expireMinutes;
    }

    public void setExpireMinutes(Integer expireMinutes) {
        this.expireMinutes = expireMinutes;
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

    @Override
    public String validate() {
        if(expireMinutes==null){
            return "过期时间错误";
        }
        return null;

    }

    /**
     * 订单
     */
    public static class SubPaymentOrder{
        /**
         * 商户订单编号
         */
        private String orderNo;

        /**
         * 商户ID,注意此商户一定要有过进件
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
