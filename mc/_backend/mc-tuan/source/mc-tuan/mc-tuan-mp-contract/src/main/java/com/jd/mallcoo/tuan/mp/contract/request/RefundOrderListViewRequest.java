package com.jd.mallcoo.tuan.mp.contract.request;

public class RefundOrderListViewRequest {
    private String beginCreateTime;
    private String endCreateTime;
    private String beginRefundTime;
    private String endRefundTime;
    private String id;
    private String tuanId;
    private String orderRefundStatus;
    private String payType;
    private String keyword;
    private String orderName;
    private String tuanType;
    private String orderId;
    private String sf;
    private String sd;
    private String jsFunc;
    private String scoreRefundStatus;
    private Long mallID;
    private int pageIndex = 1;
    private int pageSize = 10;

    // Getters and Setters
    public String getBeginCreateTime() {
        return beginCreateTime;
    }

    public void setBeginCreateTime(String beginCreateTime) {
        this.beginCreateTime = beginCreateTime;
    }

    public String getEndCreateTime() {
        return endCreateTime;
    }

    public void setEndCreateTime(String endCreateTime) {
        this.endCreateTime = endCreateTime;
    }

    public String getBeginRefundTime() {
        return beginRefundTime;
    }

    public void setBeginRefundTime(String beginRefundTime) {
        this.beginRefundTime = beginRefundTime;
    }

    public String getEndRefundTime() {
        return endRefundTime;
    }

    public void setEndRefundTime(String endRefundTime) {
        this.endRefundTime = endRefundTime;
    }

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }

    public String getTuanId() {
        return tuanId;
    }

    public void setTuanId(String tuanId) {
        this.tuanId = tuanId;
    }

    public String getOrderRefundStatus() {
        return orderRefundStatus;
    }

    public void setOrderRefundStatus(String orderRefundStatus) {
        this.orderRefundStatus = orderRefundStatus;
    }

    public String getPayType() {
        return payType;
    }

    public void setPayType(String payType) {
        this.payType = payType;
    }

    public String getKeyword() {
        return keyword;
    }

    public void setKeyword(String keyword) {
        this.keyword = keyword;
    }

    public String getOrderName() {
        return orderName;
    }

    public void setOrderName(String orderName) {
        this.orderName = orderName;
    }

    public String getTuanType() {
        return tuanType;
    }

    public void setTuanType(String tuanType) {
        this.tuanType = tuanType;
    }

    public String getOrderId() {
        return orderId;
    }

    public void setOrderId(String orderId) {
        this.orderId = orderId;
    }

    public String getSf() {
        return sf;
    }

    public void setSf(String sf) {
        this.sf = sf;
    }

    public String getSd() {
        return sd;
    }

    public void setSd(String sd) {
        this.sd = sd;
    }

    public String getJsFunc() {
        return jsFunc;
    }

    public void setJsFunc(String jsFunc) {
        this.jsFunc = jsFunc;
    }

    public String getScoreRefundStatus() {
        return scoreRefundStatus;
    }

    public void setScoreRefundStatus(String scoreRefundStatus) {
        this.scoreRefundStatus = scoreRefundStatus;
    }

    public int getPageIndex() {
        return pageIndex;
    }

    public void setPageIndex(int pageIndex) {
        this.pageIndex = pageIndex;
    }

    public int getPageSize() {
        return pageSize;
    }

    public void setPageSize(int pageSize) {
        this.pageSize = pageSize;
    }

    public Long getMallID() {
        return mallID;
    }

    public void setMallID(Long mallID) {
        this.mallID = mallID;
    }
}