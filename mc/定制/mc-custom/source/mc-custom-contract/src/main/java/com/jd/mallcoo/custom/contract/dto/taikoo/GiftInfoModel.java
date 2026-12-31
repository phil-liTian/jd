package com.jd.mallcoo.custom.contract.dto.taikoo;


import com.fasterxml.jackson.annotation.JsonFormat;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @Author penghaiqing3
 * @Date 2025/1/13 14:44
 * @Desc TODO
 */
public class GiftInfoModel {
    /**
     * 礼品id
     */
    private long id;

    /**
     * 兑换配置编号
     */
    private String settingNo;

    /**
     * 积分兑券规则名称
     */
    private String settingName;

    /**
     * 一级分类id
     */
    private Long categoryId;

    /**
     * 一级分类名称
     */
    private String categoryName;

    /**
     * 二级分类Id
     */
    private Long subCategoryId;

    /**
     * 二级分类名称
     */
    private String subCategoryName;

    /**
     * 库存数量
     */
    private int stockCount;

    /**
     * 兑换数量限制
     */
    private int exLimit;

    /**
     * 前端展示开始时间
     */
    private LocalDateTime showStartTime;

    /**
     * 前端展示结束时间
     */
    private LocalDateTime showEndTime;

    /**
     * 兑换开始时间
     */
    private LocalDateTime exchangeStartTime;

    /**
     * 兑换展示结束时间
     */
    private LocalDateTime exchangeEndTime;

    /**
     * 支持退款
     */
    private boolean refundable = true;

    /**
     * 列表图
     */
    private String listPic;

    /**
     * 权重
     */
    private int weight;

    //region 2025年2月18日新增需求
    /**
     * 样式标签
     */
    private List<String> styleTags;

    /**
     * 是否支持邮寄
     */
    private Boolean isPostage;

    /**
     * 是否支持折扣价
     */
    private Boolean isDiscount;

    /**
     * 折扣价开始时间
     */
    private LocalDateTime discountStartTime;

    /**
     * 折扣价结束时间
     */
    private LocalDateTime discountEndTime;

    /**
     * 分组编码
     */
    private String groupCode;

    /**
     * 使用券类型 0：猫酷券 1:第三方券
     */
    private int useCouponType = 0;
    //endregion

    //region 2025年3月12日
    /**
     * 邮箱(支持邮寄需要录入)
     */
    private String email;

    /**
     * 分组备注
     */
    private String groupRemark;
    //endregion

    public String getSettingNo() {
        return settingNo;
    }

    public void setSettingNo(String settingNo) {
        this.settingNo = settingNo;
    }

    public String getSettingName() {
        return settingName;
    }

    public void setSettingName(String settingName) {
        this.settingName = settingName;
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

    public Long getSubCategoryId() {
        return subCategoryId;
    }

    public void setSubCategoryId(Long subCategoryId) {
        this.subCategoryId = subCategoryId;
    }

    public String getSubCategoryName() {
        return subCategoryName;
    }

    public void setSubCategoryName(String subCategoryName) {
        this.subCategoryName = subCategoryName;
    }

    public int getStockCount() {
        return stockCount;
    }

    public void setStockCount(int stockCount) {
        this.stockCount = stockCount;
    }

    public int getExLimit() {
        return exLimit;
    }

    public void setExLimit(int exLimit) {
        this.exLimit = exLimit;
    }

    public LocalDateTime getShowStartTime() {
        return showStartTime;
    }

    public void setShowStartTime(LocalDateTime showStartTime) {
        this.showStartTime = showStartTime;
    }

    public LocalDateTime getShowEndTime() {
        return showEndTime;
    }

    public void setShowEndTime(LocalDateTime showEndTime) {
        this.showEndTime = showEndTime;
    }

    public LocalDateTime getExchangeStartTime() {
        return exchangeStartTime;
    }

    public void setExchangeStartTime(LocalDateTime exchangeStartTime) {
        this.exchangeStartTime = exchangeStartTime;
    }

    public LocalDateTime getExchangeEndTime() {
        return exchangeEndTime;
    }

    public void setExchangeEndTime(LocalDateTime exchangeEndTime) {
        this.exchangeEndTime = exchangeEndTime;
    }

    public boolean isRefundable() {
        return refundable;
    }

    public void setRefundable(boolean refundable) {
        this.refundable = refundable;
    }

    public String getListPic() {
        return listPic;
    }

    public void setListPic(String listPic) {
        this.listPic = listPic;
    }

    public int getWeight() {
        return weight;
    }

    public void setWeight(int weight) {
        this.weight = weight;
    }

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public List<String> getStyleTags() {
        return styleTags;
    }

    public void setStyleTags(List<String> styleTags) {
        this.styleTags = styleTags;
    }

    public Boolean getPostage() {
        return isPostage;
    }

    public void setPostage(Boolean postage) {
        isPostage = postage;
    }

    public Boolean getDiscount() {
        return isDiscount;
    }

    public void setDiscount(Boolean discount) {
        isDiscount = discount;
    }

    public LocalDateTime getDiscountStartTime() {
        return discountStartTime;
    }

    public void setDiscountStartTime(LocalDateTime discountStartTime) {
        this.discountStartTime = discountStartTime;
    }

    public LocalDateTime getDiscountEndTime() {
        return discountEndTime;
    }

    public void setDiscountEndTime(LocalDateTime discountEndTime) {
        this.discountEndTime = discountEndTime;
    }

    public String getGroupCode() {
        return groupCode;
    }

    public void setGroupCode(String groupCode) {
        this.groupCode = groupCode;
    }

    public String getEmail() {
        return email;
    }

    public void setEmail(String email) {
        this.email = email;
    }

    public String getGroupRemark() {
        return groupRemark;
    }

    public void setGroupRemark(String groupRemark) {
        this.groupRemark = groupRemark;
    }

    public int getUseCouponType() {
        return useCouponType;
    }

    public void setUseCouponType(int useCouponType) {
        this.useCouponType = useCouponType;
    }
}
