package com.jd.mallcoo.custom.contract.response.xingheCZK;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.contract.base.ShopInfoV3Dto;
import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;

public class GetStoredCardDetailResponse {
    //卡类型 区分 是充值 还是购买

    @ApiModelProperty(value = "卡余额")
    private String totalAmount;

    @ApiModelProperty(value = "卡名称")
    private String cardName;

    @ApiModelProperty(value = "活动标题")
    private String cardTitle;

    @ApiModelProperty(value = "活动副标题")
    private String cardSubTitle;

//    @ApiModelProperty(value = "卡使用有效期")
//    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
//    private LocalDateTime useStartTime;
//
//    @ApiModelProperty(value = "卡使用有效期")
//    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
//    private  LocalDateTime useEndTime;

    @ApiModelProperty(value = "卡号")
    private String cardNo;

    @ApiModelProperty(value = "提货卡活动ID")
    private String cardActivityID;

    @ApiModelProperty(value = "提货卡活动编码")
    private String cardActivityNo;

    @ApiModelProperty(value = "提货卡商品ID")
    private String cardProductID;

    @ApiModelProperty(value = "客服电话")
    private String serviceTel;


    @ApiModelProperty(value = "提货卡使用规则")
    private String usageRules;

    @ApiModelProperty(value = "卡详情 底部文案")
    private String bottomTip;

    @ApiModelProperty(value = "电子卡包协议说明")
    private String agreementDescription;

    @ApiModelProperty(value = "适用商户")
    private List<ShopInfoV3Dto> shopInfoList;

    /**
     * 提货卡面额(元）=  赠金 + 售价【实际到账金额】
     */
    @ApiModelProperty(value = "提货卡面额")
    private BigDecimal displayAmount;

    /**
     * 膨胀金
     */
    @ApiModelProperty(value = "赠金")
    private BigDecimal expansionAmount;

    /**
     * 提货卡售价(元）
     */
    @ApiModelProperty(value = "提货卡售价")
    private BigDecimal salesAmount;

    /**
     * 卡购买有效期（活动时间）
     */
    @ApiModelProperty(value = "卡购买有效期")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime startTime;
    /**
     * 卡购买有效期
     */
    @ApiModelProperty(value = "卡购买有效期")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime endTime;

    /**
     * 总库存(张）StoreCount- 售出数量SalesCount
     */
    @ApiModelProperty(value = "库存")
    private Integer count;

    @ApiModelProperty(value = "售出数量+起售数量")
    private Integer salesCount;

    /**
     * 每人限购 0;不限制
     */
    @ApiModelProperty(value = "每人限购")
    private Integer limitCount;

    /**
     * 卡样图片地址
     */
    @ApiModelProperty(value = "卡样图片地址")
    private String cardImage;
    /**
     * 卡样图片地址
     */
    @ApiModelProperty(value = "卡样详情图片地址")
    private String cardDetailImage;

    /**
     * 提货卡类型
     * 0: 主卡
     * 1: COCO提货卡
     * 2: 品类提货卡
     */
    @ApiModelProperty(value = "提货卡类型： * 0: 主卡 * 1: COCO提货卡 * 2: 品类提货卡")
    private Integer cardType;

    @ApiModelProperty(value = "是否可赠送")
    private boolean hasPresent;

    @ApiModelProperty(value = "上下架状态")
    private Integer status;


    //region 新增配置
    @ApiModelProperty(value = "标签名称")
    private String tagName;

    @ApiModelProperty(value = "起售数量")
    private Integer startingQuantity;

    /**
     * 每人每月限购 0;不限制
     */
    @ApiModelProperty(value = "每人每月限购")
    private Integer monthLimitCount;
    //endregion


    public Integer getMonthLimitCount() {
        return monthLimitCount;
    }

    public void setMonthLimitCount(Integer monthLimitCount) {
        this.monthLimitCount = monthLimitCount;
    }

    public Integer getSalesCount() {
        return salesCount;
    }

    public void setSalesCount(Integer salesCount) {
        this.salesCount = salesCount;
    }

    public String getTagName() {
        return tagName;
    }

    public void setTagName(String tagName) {
        this.tagName = tagName;
    }

    public Integer getStartingQuantity() {
        return startingQuantity;
    }

    public void setStartingQuantity(Integer startingQuantity) {
        this.startingQuantity = startingQuantity;
    }


    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public boolean isHasPresent() {
        return hasPresent;
    }

    public void setHasPresent(boolean hasPresent) {
        this.hasPresent = hasPresent;
    }

    public String getCardTitle() {
        return cardTitle;
    }

    public void setCardTitle(String cardTitle) {
        this.cardTitle = cardTitle;
    }

    public String getCardSubTitle() {
        return cardSubTitle;
    }

    public void setCardSubTitle(String cardSubTitle) {
        this.cardSubTitle = cardSubTitle;
    }

//    public LocalDateTime getUseStartTime() {
//        return useStartTime;
//    }
//
//    public void setUseStartTime(LocalDateTime useStartTime) {
//        this.useStartTime = useStartTime;
//    }
//
//    public LocalDateTime getUseEndTime() {
//        return useEndTime;
//    }
//
//    public void setUseEndTime(LocalDateTime useEndTime) {
//        this.useEndTime = useEndTime;
//    }

    public String getCardActivityID() {
        return cardActivityID;
    }

    public void setCardActivityID(String cardActivityID) {
        this.cardActivityID = cardActivityID;
    }

    public String getCardActivityNo() {
        return cardActivityNo;
    }

    public void setCardActivityNo(String cardActivityNo) {
        this.cardActivityNo = cardActivityNo;
    }

    public String getCardProductID() {
        return cardProductID;
    }

    public void setCardProductID(String cardProductID) {
        this.cardProductID = cardProductID;
    }

    public String getServiceTel() {
        return serviceTel;
    }

    public void setServiceTel(String serviceTel) {
        this.serviceTel = serviceTel;
    }

    public String getUsageRules() {
        return usageRules;
    }

    public void setUsageRules(String usageRules) {
        this.usageRules = usageRules;
    }

    public String getBottomTip() {
        return bottomTip;
    }

    public void setBottomTip(String bottomTip) {
        this.bottomTip = bottomTip;
    }

    public String getAgreementDescription() {
        return agreementDescription;
    }

    public void setAgreementDescription(String agreementDescription) {
        this.agreementDescription = agreementDescription;
    }

    public List<ShopInfoV3Dto> getShopInfoList() {
        return shopInfoList;
    }

    public void setShopInfoList(List<ShopInfoV3Dto> shopInfoList) {
        this.shopInfoList = shopInfoList;
    }

    public String getCardName() {
        return cardName;
    }

    public void setCardName(String cardName) {
        this.cardName = cardName;
    }

    public BigDecimal getDisplayAmount() {
        return displayAmount;
    }

    public void setDisplayAmount(BigDecimal displayAmount) {
        this.displayAmount = displayAmount;
    }

    public BigDecimal getExpansionAmount() {
        return expansionAmount;
    }

    public void setExpansionAmount(BigDecimal expansionAmount) {
        this.expansionAmount = expansionAmount;
    }

    public BigDecimal getSalesAmount() {
        return salesAmount;
    }

    public void setSalesAmount(BigDecimal salesAmount) {
        this.salesAmount = salesAmount;
    }

    public LocalDateTime getStartTime() {
        return startTime;
    }

    public void setStartTime(LocalDateTime startTime) {
        this.startTime = startTime;
    }

    public LocalDateTime getEndTime() {
        return endTime;
    }

    public void setEndTime(LocalDateTime endTime) {
        this.endTime = endTime;
    }

    public Integer getCount() {
        return count;
    }

    public void setCount(Integer count) {
        this.count = count;
    }

    public Integer getLimitCount() {
        return limitCount;
    }

    public void setLimitCount(Integer limitCount) {
        this.limitCount = limitCount;
    }

    public String getCardImage() {
        return cardImage;
    }

    public void setCardImage(String cardImage) {
        this.cardImage = cardImage;
    }

    public String getCardDetailImage() {
        return cardDetailImage;
    }

    public void setCardDetailImage(String cardDetailImage) {
        this.cardDetailImage = cardDetailImage;
    }

    public Integer getCardType() {
        return cardType;
    }

    public void setCardType(Integer cardType) {
        this.cardType = cardType;
    }


    public String getTotalAmount() {
        return totalAmount;
    }

    public void setTotalAmount(String totalAmount) {
        this.totalAmount = totalAmount;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }
}
