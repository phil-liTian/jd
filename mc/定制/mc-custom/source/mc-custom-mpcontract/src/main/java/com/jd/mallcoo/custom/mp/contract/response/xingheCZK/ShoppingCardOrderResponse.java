package com.jd.mallcoo.custom.mp.contract.response.xingheCZK;

import com.alibaba.excel.annotation.ExcelIgnore;
import com.alibaba.excel.annotation.ExcelProperty;
import com.alibaba.excel.annotation.format.DateTimeFormat;
import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.mp.contract.base.ShopInfoV3Dto;
import com.jd.mallcoo.custom.mp.contract.dto.OperateLog;
import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;
import java.util.stream.Collectors;

public class ShoppingCardOrderResponse {

    @ApiModelProperty(value = "ID")
    @ExcelIgnore
    private Long id;

    @ApiModelProperty(value = "订单编号")
    @ExcelProperty("订单编号")
    private String orderNo;


    /**
     * 提货卡活动 ID
     */
    @ApiModelProperty(value = "提货卡活动ID")
    @ExcelIgnore
    private long cardActivityID;
    /**
     * 提货卡活动
     */
    @ApiModelProperty(value = "提货卡活动编号")
    @ExcelIgnore
    private String cardActivityNo;

    /**
     * 提货卡活动名称
     */
    @ApiModelProperty(value = "提货卡活动名称")
    @ExcelProperty("提货卡活动")
    private String cardActivityTitle;

    /**
     * 提货卡商品ID，星河关联唯一值
     */
    @ApiModelProperty(value = "提货卡商品ID")
    @ExcelProperty("提货卡商品ID")
    private String cardProductID;

    /**
     * 提货卡活动名称
     */
    @ApiModelProperty(value = "提货卡名称")
    @ExcelProperty("提货卡名称")
    private String cardName;

    /**
     * 猫酷会员卡号
     */
    @ApiModelProperty(value = "猫酷会员卡号")
    @ExcelProperty("猫酷会员卡号")
    private String cardNo;

    /**
     * 会员手机号
     */
    @ApiModelProperty(value = "会员手机号")
    @ExcelProperty("会员手机号")
    private String mobile;

    @ApiModelProperty("会员卡级信息")
    @ExcelIgnore
    private Integer cardTypeID;

    @ApiModelProperty(value = "会员卡级信息")
    @ExcelIgnore
    private long cardLevel;

    @ApiModelProperty(value = "会员卡级信息")
    @ExcelProperty("会员卡等级")
    private String cardTitle;

    @ExcelProperty("购卡项目")
    private String mallName;

    /**
     * 交易类型
     * 0：主卡充值 - 优惠充值
     * 1：COCO提货卡
     * 2：品类提货卡
     * 3:主卡充值 - 赠金
     */
    @ApiModelProperty(value = "交易类型")
    @ExcelIgnore
    private Integer cardType;
    @ExcelProperty("交易类型")
    private String cardTypeStr;

    /**
     * 购买卡面额
     */
    @ApiModelProperty(value = "购买卡面额")
    @ExcelProperty("充值/购卡面额")
    private BigDecimal displayAmount;

    /**
     * 张数
     */
    @ApiModelProperty(value = "张数")
    @ExcelProperty("购卡张数/充值次数")
    private Integer num;

    /**
     * 订单金额
     */
    @ApiModelProperty(value = "订单金额")
    @ExcelProperty("订单总金额")
    private BigDecimal orderAmount;

    /**
     * 实付金额
     */
    @ApiModelProperty(value = "实付金额")
    @ExcelProperty("实付金额")
    private BigDecimal payAmount;

    /**
     * 充值优惠金额 = （赠金优惠  或者  优惠价优惠）
     */
    @ApiModelProperty(value = "充值优惠金额")
    @ExcelProperty("充值优惠金额")
    private BigDecimal rechargePromotion;

    /**
     * 购卡 优惠金额
     * 赠金 = 折扣优惠
     */
    @ApiModelProperty(value = "购卡优惠金额")
    @ExcelProperty("购卡优惠金额")
    private BigDecimal purchasePromotion;

    /**
     * 权益抵扣
     */
    @ApiModelProperty(value = "权益抵扣")
    @ExcelProperty("充值/购卡权益抵扣金额")
    private BigDecimal deductionAmount;

    @ExcelIgnore
    private Integer type;
    @ExcelProperty("抵扣类型")
    private String typeStr;


    //region 抵扣明细
    // 券模板编号、券名称、券数量、抵扣的积分值
    @ApiModelProperty(value = "积分值")
    @ExcelProperty("抵扣积分值")
    private Double bonus;

    @ApiModelProperty(value = "规则ID")
//    @ExcelProperty("券规则ID")
    @ExcelIgnore
    private String ruleID;

    @ApiModelProperty(value = "券规则编号")
//    @ExcelProperty("券规则编号")
    @ExcelIgnore
    private String ruleNo;

    @ApiModelProperty(value = "名称")
    @ExcelProperty("券名称")
    private String name;

    @ApiModelProperty(value = "抵扣券数量")
    @ExcelProperty("抵扣券数量")
    private Integer count;
    //endregion



    /**
     * 支付方式 支付渠道 PayTypeEnum
     */
    @ApiModelProperty(value = "支付渠道")
    @ExcelIgnore
    private Integer payChannel;

    @ApiModelProperty(value = "支付方式")
    @ExcelProperty("支付方式")
    private String payChannelStr;

    /**
     * 交易单号 支付单ID
     */
    @ApiModelProperty(value = "交易单号 支付单ID")
    @ExcelProperty("支付单ID")
    private String payOrderID;

    /**
     * 支付平台交易号
     */
    @ApiModelProperty(value = "支付平台交易号")
    @ExcelProperty("支付平台交易号")
    private String paymentPlatformTradeNo;

    /**
     * UserID
     */
    @ApiModelProperty(value = "UserID")
    @ExcelIgnore
    private long userID;


    /**
     * 赠金 = 折扣优惠
     */
    @ApiModelProperty(value = "折扣优惠")
    @ExcelIgnore
    private BigDecimal expansionAmount;

    /**
     * 提货卡售价(元）
     */
    @ApiModelProperty(value = "提货卡售价(元）")
    @ExcelIgnore
    private BigDecimal salesAmount;

    /**
     * 支付时间
     */
    @ApiModelProperty(value = "支付时间")
    @DateTimeFormat("yyyy-MM-dd HH:mm:ss")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @ExcelIgnore
    private LocalDateTime payTime;
    @ExcelProperty("支付时间")
    private String payTimeStr;

    /**
     * 支付状态 PayStatusEnum
     * 0, "待支付"
     * 1, "超时取消"
     * 2, "缴费失败"
     * 3, "缴费成功"
     * 4, "缴费成功，制卡失败" （退款状态 只针对缴费成功 制卡失败，自动退款）;
     * 5, "退款成功"
     * 6, "退款失败"
     * 7, "处理中" //制卡接口超时
     */
    @ApiModelProperty(value = "支付状态")
    @ExcelIgnore
    private Integer orderStatus;
    @ExcelProperty("支付状态")
    private String orderStatusStr;

    /**
     * 创建时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @ApiModelProperty(value = "创建时间", required = true)
    @ExcelIgnore
    private LocalDateTime createTime;


    @ExcelIgnore
    private List<CardInfoModel> cardInfoList;
    @ApiModelProperty(value = "提货卡卡号")
    @ExcelProperty("提货卡卡号")
    private String storeCardCodes;


    /**
     * 日志
     */
    @ApiModelProperty(value = "Logs")
    @ExcelIgnore
    private List<OperateLog>  logs;

    /**
     * 适用商户
     * 订单信息，新增字段
     */
    @ApiModelProperty(value = "ShopInfoList")
    @ExcelIgnore
    private List<ShopInfoV3Dto> shopInfoList;

    @ApiModelProperty(value = "申请发票编号")
    @ExcelIgnore
    private String invoiceNo;
    /**
     * 1:预下单成功
     * -1：预下单超时
     * -4：申请失败
     * 2：开票中
     * 3：开票成功
     * -3：开票失败
     */
    @ApiModelProperty(value = "开票状态")
    @ExcelIgnore
    private Integer invoiceStatus;
    @ExcelProperty("开票状态")
    private String invoiceStatusStr;

    @ExcelIgnore
    private Integer deductionStatus;

    @ExcelIgnore
    private Integer rewardStatus;

    public String getRuleNo() {
        return ruleNo;
    }

    public void setRuleNo(String ruleNo) {
        this.ruleNo = ruleNo;
    }

    public Double getBonus() {
        return bonus;
    }

    public void setBonus(Double bonus) {
        this.bonus = bonus;
    }

    public String getRuleID() {
        return ruleID;
    }

    public void setRuleID(String ruleID) {
        this.ruleID = ruleID;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public Integer getCount() {
        return count;
    }

    public void setCount(Integer count) {
        this.count = count;
    }

    public BigDecimal getOrderAmount() {
        return orderAmount;
    }

    public void setOrderAmount(BigDecimal orderAmount) {
        this.orderAmount = orderAmount;
    }

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public String getMallName() {
        return mallName;
    }

    public void setMallName(String mallName) {
        this.mallName = mallName;
    }

    public String getCardActivityTitle() {
        return cardActivityTitle;
    }

    public void setCardActivityTitle(String cardActivityTitle) {
        this.cardActivityTitle = cardActivityTitle;
    }

    public BigDecimal getSalesAmount() {
        return salesAmount;
    }

    public void setSalesAmount(BigDecimal salesAmount) {
        this.salesAmount = salesAmount;
    }

    public BigDecimal getRechargePromotion() {
        return rechargePromotion;
    }

    public void setRechargePromotion(BigDecimal rechargePromotion) {
        this.rechargePromotion = rechargePromotion;
    }

    public BigDecimal getPurchasePromotion() {
        return purchasePromotion;
    }

    public void setPurchasePromotion(BigDecimal purchasePromotion) {
        this.purchasePromotion = purchasePromotion;
    }

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        String typeStr = "";
        if(type != null){
            switch(type){
                case 1:
                    typeStr = "积分抵扣";
                    break;
                case 2:
                    typeStr = "优惠券抵扣";
                    break;
                case 3:
                    typeStr = "积分&券抵扣";
                    break;
                default:
                    break;
            }
        }
        this.typeStr = typeStr;
        this.type = type;
    }

    public String getTypeStr() {
        return typeStr;
    }

    public void setTypeStr(String typeStr) {
        this.typeStr = typeStr;
    }

    public BigDecimal getDeductionAmount() {
        return deductionAmount;
    }

    public void setDeductionAmount(BigDecimal deductionAmount) {
        this.deductionAmount = deductionAmount;
    }

    public Integer getDeductionStatus() {
        return deductionStatus;
    }

    public void setDeductionStatus(Integer deductionStatus) {
        this.deductionStatus = deductionStatus;
    }

    public Integer getRewardStatus() {
        return rewardStatus;
    }

    public void setRewardStatus(Integer rewardStatus) {
        this.rewardStatus = rewardStatus;
    }

    public String getPayTimeStr() {
        return payTimeStr;
    }

    public void setPayTimeStr(String payTimeStr) {
        this.payTimeStr = payTimeStr;
    }

    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
    }

    public long getCardActivityID() {
        return cardActivityID;
    }

    public void setCardActivityID(long cardActivityID) {
        this.cardActivityID = cardActivityID;
    }

    public String getCardActivityNo() {
        return cardActivityNo;
    }

    public void setCardActivityNo(String cardActivityNo) {
        this.cardActivityNo = cardActivityNo;
    }

    public String getCardProductID() {
        return cardProductID;
    }

    public void setCardProductID(String cardProductID) {
        this.cardProductID = cardProductID;
    }

    public String getCardName() {
        return cardName;
    }

    public void setCardName(String cardName) {
        this.cardName = cardName;
    }

    public Integer getCardType() {
        return cardType;
    }

    public void setCardType(Integer cardType) {
        String cardTypeStr = "";
        if(cardType != null){
            switch(cardType){
                case 0:
                case 3:
//                    cardTypeStr = "充值-优惠充值";
                    cardTypeStr = "电子主卡充值";
                    break;
                case 1:
                    cardTypeStr = "通用提货卡";
                    break;
                case 2:
                    cardTypeStr = "品类提货卡";
                    break;
//                case 3:
//                    cardTypeStr = "充值-赠金";
//                    break;
                default:
                    break;
            }
        }
        this.cardTypeStr = cardTypeStr;
        this.cardType = cardType;
    }

    public String getCardTypeStr() {
        return cardTypeStr;
    }

    public void setCardTypeStr(String cardTypeStr) {
        this.cardTypeStr = cardTypeStr;
    }

    public String getPayOrderID() {
        return payOrderID;
    }

    public void setPayOrderID(String payOrderID) {
        this.payOrderID = payOrderID;
    }

    public String getPaymentPlatformTradeNo() {
        return paymentPlatformTradeNo;
    }

    public void setPaymentPlatformTradeNo(String paymentPlatformTradeNo) {
        this.paymentPlatformTradeNo = paymentPlatformTradeNo;
    }

    public long getUserID() {
        return userID;
    }

    public void setUserID(long userID) {
        this.userID = userID;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getCardTitle() {
        return cardTitle;
    }

    public void setCardTitle(String cardTitle) {
        this.cardTitle = cardTitle;
    }

    public Integer getCardTypeID() {
        return cardTypeID;
    }

    public void setCardTypeID(Integer cardTypeID) {
        this.cardTypeID = cardTypeID;
    }

    public long getCardLevel() {
        return cardLevel;
    }

    public void setCardLevel(long cardLevel) {
        this.cardLevel = cardLevel;
    }

    public BigDecimal getDisplayAmount() {
        return displayAmount;
    }

    public void setDisplayAmount(BigDecimal displayAmount) {
        this.displayAmount = displayAmount;
    }

    public BigDecimal getExpansionAmount() {
        return expansionAmount;
    }

    public void setExpansionAmount(BigDecimal expansionAmount) {
        this.expansionAmount = expansionAmount;
    }

    public BigDecimal getPayAmount() {
        return payAmount;
    }

    public void setPayAmount(BigDecimal payAmount) {
        this.payAmount = payAmount;
    }

    public Integer getNum() {
        return num;
    }

    public void setNum(Integer num) {
        this.num = num;
    }

    public Integer getPayChannel() {
        return payChannel;
    }

    public void setPayChannel(Integer payChannel) {
        this.payChannel = payChannel;
    }

    public String getPayChannelStr() {
        return payChannelStr;
    }

    public void setPayChannelStr(String payChannelStr) {
        this.payChannelStr = payChannelStr;
    }

    public LocalDateTime getPayTime() {
        return payTime;
    }

    public void setPayTime(LocalDateTime payTime) {
        if(payTime != null){
            this.payTimeStr = DateTimeUtil.getLocalDateTimeToStr(payTime,"");
        }
        this.payTime = payTime;
    }

    public Integer getOrderStatus() {
        return orderStatus;
    }

    public void setOrderStatus(Integer orderStatus) {
        String orderStatusStr = "";
        if(orderStatus != null){
            switch(orderStatus){
                case 0:
                    orderStatusStr = "待支付";
                    break;
                case 3:
                    orderStatusStr = "支付成功";
                    break;
                case 4:
                    orderStatusStr = "充值/制卡失败";//""制卡失败";
                    break;
                case 1:
                case 2:
                    orderStatusStr = "已取消";
                    break;
                case 5:
                    orderStatusStr = "退款成功";
                    break;
                case 6:
                    orderStatusStr = "退款失败";
                    break;
                case 7:
                    orderStatusStr = "处理中";
                    break;
            }
        }
        this.orderStatusStr = orderStatusStr;
        this.orderStatus = orderStatus;
    }

    public String getInvoiceNo() {
        return invoiceNo;
    }

    public void setInvoiceNo(String invoiceNo) {
        this.invoiceNo = invoiceNo;
    }

    public Integer getInvoiceStatus() {
        return invoiceStatus;
    }

    public void setInvoiceStatus(Integer invoiceStatus) {
        String invoiceStatusStr = "";
        if(invoiceStatus != null){
            switch(invoiceStatus){
                case -4:
                    invoiceStatusStr = "申请失败";
                    break;
                case -3:
                    invoiceStatusStr = "开票失败";
                    break;
                case -1:
                    invoiceStatusStr = "预下单超时";
                    break;
                case 1:
                    invoiceStatusStr = "预下单成功";
                    break;
                case 2:
                    invoiceStatusStr = "开票中";
                    break;
                case 3:
                    invoiceStatusStr = "开票成功";
                    break;
            }
        }
        this.invoiceStatusStr = invoiceStatusStr;
        this.invoiceStatus = invoiceStatus;
    }

    public String getInvoiceStatusStr() {
        return invoiceStatusStr;
    }

    public void setInvoiceStatusStr(String invoiceStatusStr) {
        this.invoiceStatusStr = invoiceStatusStr;
    }

    public String getOrderStatusStr() {
        return orderStatusStr;
    }

    public void setOrderStatusStr(String orderStatusStr) {
        this.orderStatusStr = orderStatusStr;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public List<CardInfoModel> getCardInfoList() {
        return cardInfoList;
    }

    public void setCardInfoList(List<CardInfoModel> cardInfoList) {
        this.cardInfoList = cardInfoList;
        if(cardInfoList!=null&&cardInfoList.size()>0){
            this.storeCardCodes = cardInfoList.stream().map(e->e.getStoreCardNo()).collect(Collectors.joining("</br>"));
        }
    }

    public String getStoreCardCodes() {
        return storeCardCodes;
    }

    public void setStoreCardCodes(String storeCardCodes) {
        this.storeCardCodes = storeCardCodes;
    }

    public List<OperateLog> getLogs() {
        return logs;
    }

    public void setLogs(List<OperateLog> logs) {
        this.logs = logs;
    }

    public List<ShopInfoV3Dto> getShopInfoList() {
        return shopInfoList;
    }

    public void setShopInfoList(List<ShopInfoV3Dto> shopInfoList) {
        this.shopInfoList = shopInfoList;
    }

    /**
     * 提货卡信息
     */
    public static class CardInfoModel {

        /**
         * 制卡后，获得-提货卡号
         */
        @ApiModelProperty(value = "提货卡号")
        private String storeCardNo;

        /**
         * 退款状态
         * 2 退款中
         * 1 退款成功
         * 3 退款失败
         * 4 退卡成功
         */
        @ApiModelProperty(value = "退款状态")
        private int refundStatus;

        /**
         * 业务 退款单号
         */
        @ApiModelProperty(value = "退款单号")
        private String refundOrderNo;

        /**
         * 支付中心 退款ID
         */
        @ApiModelProperty(value = "退款ID")
        private String refundOrderID;

        public String getStoreCardNo() {
            return storeCardNo;
        }

        public void setStoreCardNo(String storeCardNo) {
            this.storeCardNo = storeCardNo;
        }

        public int getRefundStatus() {
            return refundStatus;
        }

        public void setRefundStatus(int refundStatus) {
            this.refundStatus = refundStatus;
        }

        public String getRefundOrderNo() {
            return refundOrderNo;
        }

        public void setRefundOrderNo(String refundOrderNo) {
            this.refundOrderNo = refundOrderNo;
        }

        public String getRefundOrderID() {
            return refundOrderID;
        }

        public void setRefundOrderID(String refundOrderID) {
            this.refundOrderID = refundOrderID;
        }
    }

}
