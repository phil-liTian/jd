package com.jd.mallcoo.custom.mp.contract.dto.tianhuan.xingdong;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;

import java.time.LocalDateTime;

/**
 * 型动计划权益DTO
 * @author liuxiaoqing45
 * @date 2026-01-08
 */
public class XingdongRightsDto {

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
     * 是否显示 true:显示 false:隐藏
     * 当非本等级的用户查看时，是否可见此权益
     */
    @JsonProperty("IsShow")
    private boolean hasShow;

    /**
     * 记录创建时间
     */
    @JsonProperty("CreateTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private LocalDateTime createTime;

    /**
     * 记录更新时间
     */
    @JsonProperty("UpdateTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private LocalDateTime updateTime;
    /**
     * 状态名称
     */
    @JsonProperty("StatusName")
    private String statusName;

    public String getCouponNo() {
        return couponNo;
    }

    public void setCouponNo(String couponNo) {
        this.couponNo = couponNo;
    }

    public boolean isHasShow() {
        return hasShow;
    }

    public void setHasShow(boolean hasShow) {
        this.hasShow = hasShow;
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

    public Long getCategoryId() {
        return categoryId;
    }

    public void setCategoryId(Long categoryId) {
        this.categoryId = categoryId;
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

    public String getStatusName() {
        if (this.status == 1) {
            return "正常";
        } else if (this.status == 2) {
            return "冻结";
        } else {
            return "";
        }
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public LocalDateTime getUpdateTime() {
        return updateTime;
    }

    public void setUpdateTime(LocalDateTime updateTime) {
        this.updateTime = updateTime;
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