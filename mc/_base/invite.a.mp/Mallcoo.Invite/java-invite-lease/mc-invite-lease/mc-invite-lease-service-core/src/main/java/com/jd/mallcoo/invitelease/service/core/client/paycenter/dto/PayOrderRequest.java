package com.jd.mallcoo.invitelease.service.core.client.paycenter.dto;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.HashMap;

public class PayOrderRequest {

    public PayOrderRequest(){

    }
    public PayOrderRequest(String orderNo, BigDecimal amount, long mallId, String orderDes, long userId, int expireMintues,
                           int payTarget, String returnUrl) {
        this.orderNo = orderNo;
        this.amount = amount;
        this.mallId = mallId;
        this.orderDes = orderDes;
        this.userId = userId;
        this.expireMintues = expireMintues;
        this.payTarget = payTarget;
        this.returnUrl = returnUrl;
        this.createTime = LocalDateTime.now();
    }
    public PayOrderRequest(String orderNo, Double payAmount, Long mallid, String orderDes, Long userID, int expireMintues, int payTarget, String returnUrl) {
        this.orderNo = orderNo;
        this.amount = BigDecimal.valueOf(payAmount);
        this.mallId = mallid;
        this.orderDes = orderDes;
        this.userId = userID;
        this.expireMintues = expireMintues;
        this.payTarget = payTarget;
        this.returnUrl = returnUrl;
        this.createTime = LocalDateTime.now();
    }

    public PayOrderRequest(String orderNo, BigDecimal bigDecimal) {
        this.orderNo = orderNo;
        this.amount = bigDecimal;
    }

    /**
     * 订单编号
     */
    private String orderNo;

    /**
     * 支付金额
     */
    private BigDecimal amount;

    /**
     * 集团ID
     */
    private long projectId;

    /**
     * 商场ID
     */
    private long mallId;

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
     * 扩展字段，比如停车的时长等信息序列化后的字符串
     */
    private String extendStr;

    /**
     * 折扣信息
     */
    private HashMap<String, BigDecimal> discountList;

    /**
     * 订单详细信息，可包含如团购ID等信息
     */
    private HashMap<String, String> body;

    /**
     * 支付账号路由规则
     */
    private HashMap<String, String> routeParam;

    /**
     * 订单类型
     */
    private String orderType;

    /**
     * 车场扩展（车场专用）
     */
    private ParkingExtenssion parkingExtend;

    /**
     * 是否仅支持平安付
     */
    private boolean allowPaPayOnly;

    /**
     * 商品类型
     */
    private int goodsType;

    /**
     * 支付场景
     */
    private int tradeScene;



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

    public long getProjectId() {
        return projectId;
    }

    public void setProjectId(long projectId) {
        this.projectId = projectId;
    }

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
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

    public String getExtendStr() {
        return extendStr;
    }

    public void setExtendStr(String extendStr) {
        this.extendStr = extendStr;
    }

    public HashMap<String, BigDecimal> getDiscountList() {
        return discountList;
    }

    public void setDiscountList(HashMap<String, BigDecimal> discountList) {
        this.discountList = discountList;
    }

    public HashMap<String, String> getBody() {
        return body;
    }

    public void setBody(HashMap<String, String> body) {
        this.body = body;
    }

    public HashMap<String, String> getRouteParam() {
        return routeParam;
    }

    public void setRouteParam(HashMap<String, String> routeParam) {
        this.routeParam = routeParam;
    }

    public String getOrderType() {
        return orderType;
    }

    public void setOrderType(String orderType) {
        this.orderType = orderType;
    }

    public ParkingExtenssion getParkingExtend() {
        return parkingExtend;
    }

    public void setParkingExtend(ParkingExtenssion parkingExtend) {
        this.parkingExtend = parkingExtend;
    }

    public boolean isAllowPaPayOnly() {
        return allowPaPayOnly;
    }

    public void setAllowPaPayOnly(boolean allowPaPayOnly) {
        this.allowPaPayOnly = allowPaPayOnly;
    }

    public int getGoodsType() {
        return goodsType;
    }

    public void setGoodsType(int goodsType) {
        this.goodsType = goodsType;
    }

    public int getTradeScene() {
        return tradeScene;
    }

    public void setTradeScene(int tradeScene) {
        this.tradeScene = tradeScene;
    }

}
