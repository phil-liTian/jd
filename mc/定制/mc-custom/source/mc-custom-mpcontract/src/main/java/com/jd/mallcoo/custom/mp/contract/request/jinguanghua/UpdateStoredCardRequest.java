package com.jd.mallcoo.custom.mp.contract.request.jinguanghua;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.mp.contract.base.BaseDto;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.mp.contract.base.ShopInfoV2;
import com.jd.mallcoo.custom.mp.contract.response.jinguanghua.CardLevelAmountModel;
import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;

public class UpdateStoredCardRequest  extends BaseMallIDRequest {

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
     * 储值卡活动编码
     */
    @ApiModelProperty(value = "储值卡活动编码")
    private String cardActivityNo;

    /**
     * 卡名称
     */
    @ApiModelProperty(value = "卡名称")
    private String cardName;

    /**
     * 储值卡面额(元）
     */
    @ApiModelProperty(value = "储值卡面额(元）")
    private BigDecimal displayAmount;

    /**
     * 储值卡售价(元）
     */
    @ApiModelProperty(value = "储值卡售价(元）")
    private BigDecimal salesAmount;

    /**
     * 市场价
     */
    @ApiModelProperty(value = "市场价")
    private BigDecimal marketPrice;

    /**
     * 卡使用有效期
     */
    @ApiModelProperty(value = "卡使用有效期")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime useStartTime;
    /**
     * 卡使用有效期
     */
    @ApiModelProperty(value = "卡使用有效期")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private  LocalDateTime useEndTime;

    /**
     * 卡购买有效期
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
     * 总库存(张）
     */
    @ApiModelProperty(value = "总库存(张）")
    private Integer storeCount;

    /**
     * 售出数量
     */
    @ApiModelProperty(value = "售出数量")
    private Integer salesCount;

    /**
     * 每人限购 0;不限制
     */
    @ApiModelProperty(value = "每人限购 0;不限制")
    private Integer limitCount;

    /**
     * 所属分类 CID
     */
    @ApiModelProperty(value = "所属分类 CID")
    private String cID;

    @ApiModelProperty(value = "所属分类 标题")
    private String cTitle;

    /**
     * 卡样图片地址
     */
    @ApiModelProperty(value = "卡样图片地址")
    private String cardImage;

    /**
     * 卡详情说明
     */
    @ApiModelProperty(value = "卡详情说明")
    private String cardDetail;

    /**
     * 卡状态
     * 1：上架
     * 2：下架
     */
    @ApiModelProperty(value = "卡状态")
    private Integer status;

    @ApiModelProperty(value = "权重")
    private Integer rank;

    /**
     * 储值卡类型
     * 0: 现金购买
     * 1: 积分购买
     */
    @ApiModelProperty(value = "储值卡类型* 0: 现金购买  * 1: 积分购买")
    private int cardType;

    /**
     * 适用商户ID
     */
    @ApiModelProperty(value = "适用商户ID")
    private List<ShopInfoV2> shopInfoList;
    /**
     * 会员优惠价
     */
    @ApiModelProperty(value = "HasForVIP")
    private boolean hasForVIP;
    /**
     * 不同会员卡级配置售价
     */
    @ApiModelProperty(value = "CardLevelAmountList")
    private List<CardLevelAmountModel> cardLevelAmountList;

    public boolean isHasForVIP() {
        return hasForVIP;
    }

    public void setHasForVIP(boolean hasForVIP) {
        this.hasForVIP = hasForVIP;
    }

    public List<CardLevelAmountModel> getCardLevelAmountList() {
        return cardLevelAmountList;
    }

    public void setCardLevelAmountList(List<CardLevelAmountModel> cardLevelAmountList) {
        this.cardLevelAmountList = cardLevelAmountList;
    }

    public String getCardActivityNo() {
        return cardActivityNo;
    }

    public void setCardActivityNo(String cardActivityNo) {
        this.cardActivityNo = cardActivityNo;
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

    public BigDecimal getSalesAmount() {
        return salesAmount;
    }

    public void setSalesAmount(BigDecimal salesAmount) {
        this.salesAmount = salesAmount;
    }

    public BigDecimal getMarketPrice() {
        return marketPrice;
    }

    public void setMarketPrice(BigDecimal marketPrice) {
        this.marketPrice = marketPrice;
    }

    public LocalDateTime getUseStartTime() {
        return useStartTime;
    }

    public void setUseStartTime(LocalDateTime useStartTime) {
        this.useStartTime = useStartTime;
    }

    public LocalDateTime getUseEndTime() {
        return useEndTime;
    }

    public void setUseEndTime(LocalDateTime useEndTime) {
        this.useEndTime = useEndTime;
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

    public Integer getStoreCount() {
        return storeCount;
    }

    public void setStoreCount(Integer storeCount) {
        this.storeCount = storeCount;
    }

    public Integer getSalesCount() {
        return salesCount;
    }

    public void setSalesCount(Integer salesCount) {
        this.salesCount = salesCount;
    }

    public Integer getLimitCount() {
        return limitCount;
    }

    public void setLimitCount(Integer limitCount) {
        this.limitCount = limitCount;
    }

    public String getcID() {
        return cID;
    }

    public void setcID(String cID) {
        this.cID = cID;
    }

    public String getcTitle() {
        return cTitle;
    }

    public void setcTitle(String cTitle) {
        this.cTitle = cTitle;
    }

    public String getCardImage() {
        return cardImage;
    }

    public void setCardImage(String cardImage) {
        this.cardImage = cardImage;
    }

    public String getCardDetail() {
        return cardDetail;
    }

    public void setCardDetail(String cardDetail) {
        this.cardDetail = cardDetail;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public Integer getRank() {
        return rank;
    }

    public void setRank(Integer rank) {
        this.rank = rank;
    }

    public int getCardType() {
        return cardType;
    }

    public void setCardType(int cardType) {
        this.cardType = cardType;
    }

    public List<ShopInfoV2> getShopInfoList() {
        return shopInfoList;
    }

    public void setShopInfoList(List<ShopInfoV2> shopInfoList) {
        this.shopInfoList = shopInfoList;
    }
}
