package com.jd.mallcoo.custom.contract.dto.taikoo;

import java.time.LocalDateTime;

/**
 * @Author penghaiqing3
 * @Date 2025/3/13 11:34
 * @Desc 用户订单模型类，用于表示用户的礼品兑换订单信息
 */
public class UserOrderModel {
    /**
     * 礼品ID
     */
    private long giftId;

    /**
     * 礼品编号
     */
    private String giftNo;

    /**
     * 礼品名称
     */
    private String  giftName;

    /**
     * 类别ID
     */
    private long categoryId;

    /**
     * 类别名称
     */
    private String categoryName;

    /**
     * 子类别ID
     */
    private long subCategoryId;

    /**
     * 子类别名称
     */
    private String subCategoryName;

    /**
     * 组别代码
     */
    private String groupCode;

    /**
     * 使用优惠券类型
     */
    private int useCouponType;

    /**
     * 所属Code
     */
    private String relatedCode;

    /**
     * 关联名称
     */
    private String relatedName;

    /**
     * 兑换数量
     */
    private int exchangeCount;

    /**
     * 兑换时间
     */
    private LocalDateTime exchangeTime;

    /**
     * 支付积分
     */
    private int bonus;

    /**
     * 兑换状态
     */
    private int exchangeStatus;

    /**
     * 兑换状态描述
     */
    private String exchangeStatusDesc;

    /**
     * 订单编号
     */
    private String orderNo;

    /**
     * 业务单号
     */
    private String businessId;

    public long getGiftId() {
        return giftId;
    }

    public void setGiftId(long giftId) {
        this.giftId = giftId;
    }

    public String getGiftNo() {
        return giftNo;
    }

    public void setGiftNo(String giftNo) {
        this.giftNo = giftNo;
    }

    public String getGiftName() {
        return giftName;
    }

    public void setGiftName(String giftName) {
        this.giftName = giftName;
    }

    public long getCategoryId() {
        return categoryId;
    }

    public void setCategoryId(long categoryId) {
        this.categoryId = categoryId;
    }

    public String getCategoryName() {
        return categoryName;
    }

    public void setCategoryName(String categoryName) {
        this.categoryName = categoryName;
    }

    public long getSubCategoryId() {
        return subCategoryId;
    }

    public void setSubCategoryId(long subCategoryId) {
        this.subCategoryId = subCategoryId;
    }

    public String getSubCategoryName() {
        return subCategoryName;
    }

    public void setSubCategoryName(String subCategoryName) {
        this.subCategoryName = subCategoryName;
    }

    public String getGroupCode() {
        return groupCode;
    }

    public void setGroupCode(String groupCode) {
        this.groupCode = groupCode;
    }

    public int getUseCouponType() {
        return useCouponType;
    }

    public void setUseCouponType(int useCouponType) {
        this.useCouponType = useCouponType;
    }

    public String getRelatedCode() {
        return relatedCode;
    }

    public void setRelatedCode(String relatedCode) {
        this.relatedCode = relatedCode;
    }

    public String getRelatedName() {
        return relatedName;
    }

    public void setRelatedName(String relatedName) {
        this.relatedName = relatedName;
    }

    public int getExchangeCount() {
        return exchangeCount;
    }

    public void setExchangeCount(int exchangeCount) {
        this.exchangeCount = exchangeCount;
    }

    public LocalDateTime getExchangeTime() {
        return exchangeTime;
    }

    public void setExchangeTime(LocalDateTime exchangeTime) {
        this.exchangeTime = exchangeTime;
    }

    public int getBonus() {
        return bonus;
    }

    public void setBonus(int bonus) {
        this.bonus = bonus;
    }

    public int getExchangeStatus() {
        return exchangeStatus;
    }

    public void setExchangeStatus(int exchangeStatus) {
        this.exchangeStatus = exchangeStatus;
    }

    public String getExchangeStatusDesc() {
        return exchangeStatusDesc;
    }

    public void setExchangeStatusDesc(String exchangeStatusDesc) {
        this.exchangeStatusDesc = exchangeStatusDesc;
    }

    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
    }

    public String getBusinessId() {
        return businessId;
    }

    public void setBusinessId(String businessId) {
        this.businessId = businessId;
    }
}
