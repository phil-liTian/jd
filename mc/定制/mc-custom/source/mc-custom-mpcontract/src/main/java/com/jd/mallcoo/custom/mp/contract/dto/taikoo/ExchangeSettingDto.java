package com.jd.mallcoo.custom.mp.contract.dto.taikoo;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.mp.contract.base.BaseDto;
import com.jd.mallcoo.custom.mp.contract.response.taikoo.ExchangeLimitDto;
import com.jd.mallcoo.custom.mp.contract.response.taikoo.TglCouponInformationModel;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @Author penghaiqing3
 * @Date 2024/12/31 15:34
 * @Desc
 */
public class ExchangeSettingDto extends BaseDto {

    /**
     * 配置编号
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
     * 二级分类Id
     */
    private Long subCategoryId;

    /**
     * 一级分类名称
     */
    private String categoryName;

    /**
     * 二级分类名称
     */
    private String subCategoryName;

    /**
     * 前端是否展示
     */
    private boolean show = true;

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
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime showStartTime;

    /**
     * 前端展示结束时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime showEndTime;

    /**
     * 兑换开始时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime exchangeStartTime;

    /**
     * 兑换展示结束时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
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
     * 详情图
     */
    private List<String> detailPics;

    /**
     * 积分兑券规则
     */
    private String exchangeRule;

    /**
     * 权重
     */
    private int weight;

    /**
     * 投放券信息
     */
    private List<TglCouponInformationModel> coupons;

    /**
     * 兑换限制
     */
    private List<ExchangeLimitDto> exchangeLimit;

    //region 2025年2月18日新增需求
    /**
     * 样式标签
     */
    private  List<String> styleTags;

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
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime discountStartTime;

    /**
     * 折扣价结束时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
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

    public Long getSubCategoryId() {
        return subCategoryId;
    }

    public void setSubCategoryId(Long subCategoryId) {
        this.subCategoryId = subCategoryId;
    }

    public boolean isShow() {
        return show;
    }

    public void setShow(boolean show) {
        this.show = show;
    }

    public int getStockCount() {
        return stockCount;
    }

    public void setStockCount(int stockCount) {
        this.stockCount = stockCount;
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

    public List<String> getDetailPics() {
        return detailPics;
    }

    public void setDetailPics(List<String> detailPics) {
        this.detailPics = detailPics;
    }

    public String getExchangeRule() {
        return exchangeRule;
    }

    public void setExchangeRule(String exchangeRule) {
        this.exchangeRule = exchangeRule;
    }

    public int getWeight() {
        return weight;
    }

    public void setWeight(int weight) {
        this.weight = weight;
    }

    public List<TglCouponInformationModel> getCoupons() {
        return coupons;
    }

    public void setCoupons(List<TglCouponInformationModel> coupons) {
        this.coupons = coupons;
    }

    public List<ExchangeLimitDto> getExchangeLimit() {
        return exchangeLimit;
    }

    public void setExchangeLimit(List<ExchangeLimitDto> exchangeLimit) {
        this.exchangeLimit = exchangeLimit;
    }

    public String getSettingNo() {
        return settingNo;
    }

    public void setSettingNo(String settingNo) {
        this.settingNo = settingNo;
    }

    public String getCategoryName() {
        return categoryName;
    }

    public void setCategoryName(String categoryName) {
        this.categoryName = categoryName;
    }

    public int getExLimit() {
        return exLimit;
    }

    public void setExLimit(int exLimit) {
        this.exLimit = exLimit;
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

    public int getUseCouponType() {
        return useCouponType;
    }

    public void setUseCouponType(int useCouponType) {
        this.useCouponType = useCouponType;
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

    public String getSubCategoryName() {
        return subCategoryName;
    }

    public void setSubCategoryName(String subCategoryName) {
        this.subCategoryName = subCategoryName;
    }
}
