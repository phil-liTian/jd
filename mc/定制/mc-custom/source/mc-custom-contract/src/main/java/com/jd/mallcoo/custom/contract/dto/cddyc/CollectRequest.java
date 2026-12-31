package com.jd.mallcoo.custom.contract.dto.cddyc;

import java.util.List;

public class CollectRequest {
    /**
     * 收银员编号
     */
    private String cashierId;
    /**
     * 备注
     */
    private String comments;
    /**
     * 商品列表
     */
    private List<Product> itemList;
    /**
     * 商场编号
     */
    private String mall;
    /**
     * 会员手机号
     */
    private String mobile;
    /**
     * 订单号
     */
    private String orderId;
    /**
     * 支付信息
     */
    private List<Pay> payList;
    /**
     * 店铺编号
     */
    private String store;
    /**
     * 收银机编号
     */
    private String tillId;
    /**
     * 订单日期
     */
    private String tradeDate;
    /**
     * 订单时间
     */
    private String tradeTime;
    /**
     * 录入订单时间
     */
    private String uploadTime;
    /**
     * 订单总金额
     */
    private Double totalAmt;
    /**
     * 订单类型
     */
    private String type;
    /**
     * 交易次数
     */
    private Integer count;
    /**
     * 店铺验证秘钥
     */
    private String checkCode;
    /**
     * 关联原订单号
     */
    private String refOrderId;
    /**
     * 来源
     */
    private String source;
    /**
     * 扩展字段
     */
    private String extend;
    /**
     * 会员卡号
     */
    private String memberNo;

    public String getCashierId() {
        return cashierId;
    }

    public void setCashierId(String cashierId) {
        this.cashierId = cashierId;
    }

    public List<Product> getItemList() {
        return itemList;
    }

    public void setItemList(List<Product> itemList) {
        this.itemList = itemList;
    }

    public String getMall() {
        return mall;
    }

    public void setMall(String mall) {
        this.mall = mall;
    }

    public String getOrderId() {
        return orderId;
    }

    public void setOrderId(String orderId) {
        this.orderId = orderId;
    }

    public List<Pay> getPayList() {
        return payList;
    }

    public void setPayList(List<Pay> payList) {
        this.payList = payList;
    }

    public String getStore() {
        return store;
    }

    public void setStore(String store) {
        this.store = store;
    }

    public String getTillId() {
        return tillId;
    }

    public void setTillId(String tillId) {
        this.tillId = tillId;
    }

    public String getTradeDate() {
        return tradeDate;
    }

    public void setTradeDate(String tradeDate) {
        this.tradeDate = tradeDate;
    }

    public String getTradeTime() {
        return tradeTime;
    }

    public void setTradeTime(String tradeTime) {
        this.tradeTime = tradeTime;
    }

    public Double getTotalAmt() {
        return totalAmt;
    }

    public void setTotalAmt(Double totalAmt) {
        this.totalAmt = totalAmt;
    }

    public String getSource() {
        return source;
    }

    public void setSource(String source) {
        this.source = source;
    }
}
