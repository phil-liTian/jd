package com.jd.mallcoo.custom.contract.response.xingheCZK;
import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;


public class GetShoppingCardModel {

    /*ID*/
    @ApiModelProperty(value = "ID")
    private Long id;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    /**
     * 提货卡活动编码
     */
    @ApiModelProperty(value = "提货卡活动编码")
    private String cardActivityNo;

    /**
     * 提货卡商品ID，星河关联唯一值
     */
    @ApiModelProperty(value = "提货卡商品ID")
    private String cardProductID;

    /**
     * 卡名称
     */
    @ApiModelProperty(value = "卡名称")
    private String cardName;

    @ApiModelProperty(value = "活动标题")
    private String cardTitle;

    @ApiModelProperty(value = "活动副标题")
    private String cardSubTitle;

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
     * 1: COCO提货卡
     * 2: 品类提货卡
     */
    @ApiModelProperty(value = "提货卡类型")
    private Integer cardType;


    /**
     * 提货卡面额(元）=  赠金 + 售价【实际到账金额】
     */
    @ApiModelProperty(value = "提货卡面额")
    private BigDecimal displayAmount;

    @ApiModelProperty(value = "提货卡面额")
    private Double displayAmountAsDouble;

    public Double getDisplayAmountAsDouble() {
        return displayAmountAsDouble;
    }

    public void setDisplayAmountAsDouble(Double displayAmountAsDouble) {
        this.displayAmountAsDouble = displayAmountAsDouble;
    }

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

    public String getCardName() {
        return cardName;
    }

    public void setCardName(String cardName) {
        this.cardName = cardName;
    }

    public String getCardImage() {
        return cardImage;
    }

    public void setCardImage(String cardImage) {
        this.cardImage = cardImage;
    }

    public Integer getCardType() {
        return cardType;
    }

    public void setCardType(Integer cardType) {
        this.cardType = cardType;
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

    public String getCardDetailImage() {
        return cardDetailImage;
    }

    public void setCardDetailImage(String cardDetailImage) {
        this.cardDetailImage = cardDetailImage;
    }
}
