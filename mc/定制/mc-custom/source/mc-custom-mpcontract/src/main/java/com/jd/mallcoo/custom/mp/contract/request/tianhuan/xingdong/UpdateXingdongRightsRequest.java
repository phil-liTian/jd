package com.jd.mallcoo.custom.mp.contract.request.tianhuan.xingdong;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;

import java.time.LocalDateTime;

public class UpdateXingdongRightsRequest extends BaseMallIDRequest {
    /**
     * 权益ID
     */
    @JsonProperty("Id")
    private long id;

    /**
     * 权益名称
     */
    @JsonProperty("Name")
    private String name;
    /**
     * 分类ID
     */
    @JsonProperty("CategoryId")
    private Long categoryId;

    /**
     * 分类名称
     */
    @JsonProperty("CategoryName")
    private String categoryName;

    /**
     * 券ID
     */
    @JsonProperty("CouponId")
    private long couponId;

    /**
     * 券ID
     */
    @JsonProperty("CouponNo")
    private String couponNo;
    /**
     * 券ID
     */
    @JsonProperty("CouponName")
    private String couponName;

    /**
     * 排序
     */
    @JsonProperty("Rank")
    private int rank;

    /**
     * 描述
     */
    @JsonProperty("Description")
    private String description;

    /**
     * 权益介绍（富文本）
     */
    @JsonProperty("Introduction")
    private String introduction;

    /**
     * 领取提示文案
     */
    @JsonProperty("ReceiveTip")
    private String receiveTip;

    /**
     * 图标
     */
    @JsonProperty("Icon")
    private String icon;

    /**
     * 库存数量
     */
    @JsonProperty("StockCount")
    private long stockCount;

    /**
     * 可用数量
     */
    @JsonProperty("UsableCount")
    private long usableCount;

    /**
     * 投放时间
     */
    @JsonProperty("PutInTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime putInTime;

    /**
     * 月份
     */
    @JsonProperty("MonthInterval")
    private  int monthInterval;

    /**
     * 上限
     */
    @JsonProperty("MonthlyLimit")
    private  int monthlyLimit;

    /**
     * 状态 0:禁用 1:启用
     */
    @JsonProperty("Status")
    private int status;

    /**
     * 是否显示 0:否 1:是
     */
    @JsonProperty("IsShow")
    private boolean hasShow;

    public String getCouponNo() {
        return couponNo;
    }

    public void setCouponNo(String couponNo) {
        this.couponNo = couponNo;
    }

    public LocalDateTime getPutInTime() {
        return putInTime;
    }

    public void setPutInTime(LocalDateTime putInTime) {
        this.putInTime = putInTime;
    }

    public int getMonthlyLimit() {
        return monthlyLimit;
    }

    public void setMonthlyLimit(int monthlyLimit) {
        this.monthlyLimit = monthlyLimit;
    }

    public int getMonthInterval() {
        return monthInterval;
    }

    public void setMonthInterval(int monthInterval) {
        this.monthInterval = monthInterval;
    }

    public long getCouponId() {
        return couponId;
    }

    public void setCouponId(long couponId) {
        this.couponId = couponId;
    }

    public String getCouponName() {
        return couponName;
    }

    public void setCouponName(String couponName) {
        this.couponName = couponName;
    }

    public Long getCategoryId() {
        return categoryId;
    }

    public void setCategoryId(Long categoryId) {
        this.categoryId = categoryId;
    }

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getCategoryName() {
        return categoryName;
    }

    public void setCategoryName(String categoryName) {
        this.categoryName = categoryName;
    }

    public int getRank() {
        return rank;
    }

    public void setRank(int rank) {
        this.rank = rank;
    }

    public String getDescription() {
        return description;
    }

    public void setDescription(String description) {
        this.description = description;
    }

    public String getIcon() {
        return icon;
    }

    public void setIcon(String icon) {
        this.icon = icon;
    }

    public long getStockCount() {
        return stockCount;
    }

    public void setStockCount(long stockCount) {
        this.stockCount = stockCount;
    }

    public long getUsableCount() {
        return usableCount;
    }

    public void setUsableCount(long usableCount) {
        this.usableCount = usableCount;
    }

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }

    public boolean isHasShow() {
        return hasShow;
    }

    public void setHasShow(boolean hasShow) {
        this.hasShow = hasShow;
    }

    public String getIntroduction() {
        return introduction;
    }

    public void setIntroduction(String introduction) {
        this.introduction = introduction;
    }

    public String getReceiveTip() {
        return receiveTip;
    }

    public void setReceiveTip(String receiveTip) {
        this.receiveTip = receiveTip;
    }
}