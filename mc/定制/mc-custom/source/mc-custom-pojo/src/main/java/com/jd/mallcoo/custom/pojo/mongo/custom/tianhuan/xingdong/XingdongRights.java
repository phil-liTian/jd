package com.jd.mallcoo.custom.pojo.mongo.custom.tianhuan.xingdong;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 型动计划权益管理实体类
 * @author liuxiaoqing45
 * @date 2026-01-07
 */
@Document(collection = "THXingdongRights")
public class XingdongRights extends BaseMallIdEntity {

    /**
     * 权益名称
     */
    @Field("Name")
    private String name;
    /**
     * 分类ID
     */
    @Field("CategoryId")
    private Long categoryId;
    /**
     * 分类名称
     */
    @Field("CategoryName")
    private String categoryName;

    /**
     * 权重（用于排序）
     */
    @Field("Rank")
    private long rank;

    /**
     * 权益状态 1:启用 2:禁用
     */
    @Field("Status")
    private int status;

    /**
     * 权益描述
     */
    @Field("Description")
    private String description;

    /**
     * 权益介绍（富文本）
     */
    @Field("Introduction")
    private String introduction;

    /**
     * 权益图标
     */
    @Field("Icon")
    private String icon;

    /**
     * 券ID
     */
    @Field("CouponId")
    private long couponId;
    /**
     * 券名称
     */
    @Field("CouponNo")
    private String couponNo;
    /**
     * 券名称
     */
    @Field("CouponName")
    private String couponName;
    /**
     * 猫酷券Type
     */
    @Field("CouponType")
    private  Integer couponType;
    /**
     * 猫酷券的投放ID
     */
    @Field("CouponPutId")
    private long couponPutId;

    /**
     * 库存数量
     */
    @Field("StockCount")
    private long stockCount;

    /**
     * 可用库存
     */
    @Field("UsableCount")
    private long usableCount;

    /**
     * 投放时间
     */
    @Field("PutInTime")
    private LocalDateTime putInTime;

    /**
     * 月份
     */
    @Field("MonthInterval")
    private  int monthInterval;

    /**
     * 上限
     */
    @Field("MonthlyLimit")
    private  int monthlyLimit;
    ///**
    // * 发券数量
    // */
    //@Field("SendCouponCount")
    //private  int sendCouponCount;

    /**
     * 是否显示 true:显示 false:隐藏
     * 当非本等级的用户查看时，是否可见此权益
     */
    @Field("IsShow")
    private boolean hasShow;

    /**
     * 领取提示文案
     */
    @Field("ReceiveTip")
    private String receiveTip;

    /**
     * 类型
     * 1.全民惠券
     * 2.猫酷券
     */
    @Field("Type")
    private int type;

    public Integer getCouponType() {
        return couponType;
    }

    public void setCouponType(Integer couponType) {
        this.couponType = couponType;
    }

    public long getCouponPutId() {
        return couponPutId;
    }

    public void setCouponPutId(long couponPutId) {
        this.couponPutId = couponPutId;
    }

    public String getCouponNo() {
        return couponNo;
    }

    public void setCouponNo(String couponNo) {
        this.couponNo = couponNo;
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

    public int getType() {
        return type;
    }

    public void setType(int type) {
        this.type = type;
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

    public Long getCategoryId() {
        return categoryId;
    }

    public void setCategoryId(Long categoryId) {
        this.categoryId = categoryId;
    }

    public LocalDateTime getPutInTime() {
        return putInTime;
    }

    public void setPutInTime(LocalDateTime putInTime) {
        this.putInTime = putInTime;
    }

    public int getMonthInterval() {
        return monthInterval;
    }

    public void setMonthInterval(int monthInterval) {
        this.monthInterval = monthInterval;
    }

    public int getMonthlyLimit() {
        return monthlyLimit;
    }

    public void setMonthlyLimit(int monthlyLimit) {
        this.monthlyLimit = monthlyLimit;
    }

    //public int getSendCouponCount() {
    //    return sendCouponCount;
    //}
    //
    //public void setSendCouponCount(int sendCouponCount) {
    //    this.sendCouponCount = sendCouponCount;
    //}

    public String getReceiveTip() {
        return receiveTip;
    }

    public void setReceiveTip(String receiveTip) {
        this.receiveTip = receiveTip;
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
}