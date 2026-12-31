package com.jd.mallcoo.custom.contract.dto.tianhuan.xingdong;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2026-01-14
 * 权益信息
 */
public class XingdongRightsDto {
    /**
     * 权益Id
     */
    @JsonProperty("Id")
    @ApiModelProperty(value = "权益Id", name = "Id")
    private long id;

    /**
     * 权益名称
     */
    @JsonProperty("Name")
    @ApiModelProperty(value = "权益名称", name = "Name")
    private String name;

    /**
     * 分类ID
     */
    @JsonProperty("CategoryId")
    @ApiModelProperty(value = "分类ID", name = "CategoryId")
    private Long categoryId;

    /**
     * 分类名称
     */
    @JsonProperty("CategoryName")
    @ApiModelProperty(value = "分类名称", name = "CategoryName")
    private String categoryName;

    /**
     * 权重（用于排序）
     */
    @JsonProperty("Rank")
    @ApiModelProperty(value = "权重（用于排序）", name = "Rank")
    private long rank;

    /**
     * 权益状态 1:启用 2:禁用
     */
    @JsonProperty("Status")
    @ApiModelProperty(value = "权益状态 1:启用 2:禁用", name = "Status")
    private int status;

    /**
     * 权益描述
     */
    @JsonProperty("Description")
    @ApiModelProperty(value = "权益描述", name = "Description")
    private String description;

    /**
     * 权益介绍（富文本）
     */
    @JsonProperty("Introduction")
    @ApiModelProperty(value = "权益介绍（富文本）", name = "Introduction")
    private String introduction;

    /**
     * 权益图标
     */
    @JsonProperty("Icon")
    @ApiModelProperty(value = "权益图标", name = "Icon")
    private String icon;

    /**
     * 券ID
     */
    @JsonProperty("CouponId")
    @ApiModelProperty(value = "券ID", name = "CouponId")
    private long couponId;

    /**
     * 券名称
     */
    @JsonProperty("CouponName")
    @ApiModelProperty(value = "券名称", name = "CouponName")
    private String couponName;

    /**
     * 库存数量
     */
    @JsonProperty("StockCount")
    @ApiModelProperty(value = "库存数量", name = "StockCount")
    private long stockCount;

    /**
     * 可用库存
     */
    @JsonProperty("UsableCount")
    @ApiModelProperty(value = "可用库存", name = "UsableCount")
    private long usableCount;

    /**
     * 投放时间
     */
    @JsonProperty("PutInTime")
    @ApiModelProperty(value = "投放时间", name = "PutInTime")
    private LocalDateTime putInTime;

    /**
     * 鱼粉
     */
    @JsonProperty("MonthlyLimit")
    @ApiModelProperty(value = "每月限制", name = "MonthlyLimit")
    private int monthlyLimit;


    /**
     * 鱼粉
     */
    @JsonProperty("MonthInterval")
    @ApiModelProperty(value = "每月限制", name = "MonthInterval")
    private int monthInterval;

    /**
     * 是否显示 true:显示 false:隐藏
     * 当非本等级的用户查看时，是否可见此权益
     */
    @JsonProperty("IsShow")
    @ApiModelProperty(value = "是否显示 true:显示 false:隐藏", name = "IsShow")
    private boolean hasShow;

    /**
     * 类型
     * 1.全民惠券
     * 2.猫酷券
     */
    @JsonProperty("Type")
    @ApiModelProperty(value = "类型 1.全民惠券 2.猫酷券", name = "Type")
    private int type;

    /**
     * 本周期内是否领取过
     */
    @JsonProperty("ReceiveCount")
    @ApiModelProperty(value = "本周期内是否领取过", name = "ReceiveCount")
    private long receiveCount;

    public int getMonthInterval() {
        return monthInterval;
    }

    public void setMonthInterval(int monthInterval) {
        this.monthInterval = monthInterval;
    }

    public long getReceiveCount() {
        return receiveCount;
    }

    public void setReceiveCount(long receiveCount) {
        this.receiveCount = receiveCount;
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

    public Long getCategoryId() {
        return categoryId;
    }

    public void setCategoryId(Long categoryId) {
        this.categoryId = categoryId;
    }

    public String getCategoryName() {
        return categoryName;
    }

    public void setCategoryName(String categoryName) {
        this.categoryName = categoryName;
    }

    public long getRank() {
        return rank;
    }

    public void setRank(long rank) {
        this.rank = rank;
    }

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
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

    public boolean isHasShow() {
        return hasShow;
    }

    public void setHasShow(boolean hasShow) {
        this.hasShow = hasShow;
    }

    public int getType() {
        return type;
    }

    public void setType(int type) {
        this.type = type;
    }

    /**
     * 领取提示文案
     */
    @JsonProperty("ReceiveTip")
    @ApiModelProperty(value = "领取提示文案", name = "ReceiveTip")
    private String receiveTip;

    /**
     * 进度状态（0：未达标，1：已达标，2：等级不符合）
     */
    @JsonProperty("ProgressStatus")
    @ApiModelProperty(value = "进度状态（0：未达标，1：已达标，2：等级不符合）", name = "ProgressStatus")
    private int progressStatus;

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

    public int getProgressStatus() {
        return progressStatus;
    }

    public void setProgressStatus(int progressStatus) {
        this.progressStatus = progressStatus;
    }
}