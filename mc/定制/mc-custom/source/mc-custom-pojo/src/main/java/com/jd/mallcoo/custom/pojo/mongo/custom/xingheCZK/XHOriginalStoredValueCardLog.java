package com.jd.mallcoo.custom.pojo.mongo.custom.xingheCZK;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.ShopInfoV2;
import org.springframework.data.mongodb.core.mapping.Field;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;

/**
 * 星河 - 提货卡
 */
public class XHOriginalStoredValueCardLog extends BaseMallIdEntity {

    /**
     * 提货卡商品ID，星河关联唯一值
     */
    @Field(value = "OriginalCardProductID")
    private String originalCardProductID;
    @Field(value = "CurrentCardProductID")
    private String currentCardProductID;

    /**
     * 卡名称
     */
    @Field(value = "OriginalCardName")
    private String originalCardName;
    @Field(value = "CurrentCardName")
    private String currentCardName;

    /**
     * 提货卡面额(元）
     */
    @Field(value = "OriginalDisplayAmount")
    private BigDecimal originalDisplayAmount;
    @Field(value = "CurrentDisplayAmount")
    private BigDecimal currentDisplayAmount;

    /**
     * 赠金
     */
    @Field(value = "OriginalExpansionAmount")
    private BigDecimal originalExpansionAmount;
    @Field(value = "CurrentExpansionAmount")
    private BigDecimal currentExpansionAmount;

    /**
     * 提货卡售价(元）
     */
    @Field(value = "OriginalSalesAmount")
    private BigDecimal originalSalesAmount;
    @Field(value = "CurrentSalesAmount")
    private BigDecimal currentSalesAmount;

    /**
     * 市场价
     */
    @Field(value = "OriginalMarketPrice")
    private BigDecimal originalMarketPrice;
    @Field(value = "CurrentMarketPrice")
    private BigDecimal currentMarketPrice;

    /**
     * 卡购买有效期
     */
    @Field(value = "OriginalStartTime")
    private LocalDateTime originalStartTime;
    @Field(value = "CurrentStartTime")
    private LocalDateTime currentStartTime;

    /**
     * 卡购买有效期
     */
    @Field(value = "OriginalEndTime")
    private LocalDateTime originalEndTime;
    @Field(value = "CurrentEndTime")
    private LocalDateTime currentEndTime;

    /**
     * 总库存(张）
     */
    @Field(value = "OriginalStoreCount")
    private Integer originalStoreCount;
    @Field(value = "CurrentStoreCount")
    private Integer currentStoreCount;


    /**
     * 每人限购 0;不限制
     */
    @Field(value = "OriginalLimitCount")
    private Integer originalLimitCount;
    @Field(value = "CurrentLimitCount")
    private Integer currentLimitCount;

    /**
     * 卡样图片地址
     */
    @Field(value = "OriginalCardImage")
    private String originalCardImage;
    @Field(value = "CurrentCardImage")
    private String currentCardImage;

    /**
     * 卡样图片地址
     */
    @Field(value = "OriginalCardDetailImage")
    private String originalCardDetailImage;
    @Field(value = "CurrentCardDetailImage")
    private String currentCardDetailImage;

    /**
     * 卡详情说明
     */
    @Field(value = "OriginalUsageRules")
    private String originalUsageRules;
    @Field(value = "CurrentUsageRules")
    private String currentUsageRules;

    /**
     * 卡状态
     * 1：上架
     * 2：下架
     */
    @Field(value = "OriginalStatus")
    private Integer originalStatus;
    @Field(value = "CurrentStatus")
    private Integer currentStatus;


    /**
     * 权重
     */
    @Field(value = "OriginalRank")
    private Integer originalRank;
    @Field(value = "CurrentRank")
    private Integer currentRank;

    /**
     * 提货卡类型
     * 1: COCO提货卡
     * 2: 品类提货卡
     */
    @Field(value = "OriginalCardType")
    private int originalCardType;
    @Field(value = "CurrentCardType")
    private int currentCardType;

    /**
     * 适用商户
     */
    @Field(value = "OriginalShopInfoList")
    private List<ShopInfoV2> originalShopInfoList;
    @Field(value = "CurrentShopInfoList")
    private List<ShopInfoV2> currentShopInfoList;


    public String getOriginalCardProductID() {
        return originalCardProductID;
    }

    public void setOriginalCardProductID(String originalCardProductID) {
        this.originalCardProductID = originalCardProductID;
    }

    public String getCurrentCardProductID() {
        return currentCardProductID;
    }

    public void setCurrentCardProductID(String currentCardProductID) {
        this.currentCardProductID = currentCardProductID;
    }

    public String getOriginalCardName() {
        return originalCardName;
    }

    public void setOriginalCardName(String originalCardName) {
        this.originalCardName = originalCardName;
    }

    public String getCurrentCardName() {
        return currentCardName;
    }

    public void setCurrentCardName(String currentCardName) {
        this.currentCardName = currentCardName;
    }

    public BigDecimal getOriginalDisplayAmount() {
        return originalDisplayAmount;
    }

    public void setOriginalDisplayAmount(BigDecimal originalDisplayAmount) {
        this.originalDisplayAmount = originalDisplayAmount;
    }

    public BigDecimal getCurrentDisplayAmount() {
        return currentDisplayAmount;
    }

    public void setCurrentDisplayAmount(BigDecimal currentDisplayAmount) {
        this.currentDisplayAmount = currentDisplayAmount;
    }

    public BigDecimal getOriginalExpansionAmount() {
        return originalExpansionAmount;
    }

    public void setOriginalExpansionAmount(BigDecimal originalExpansionAmount) {
        this.originalExpansionAmount = originalExpansionAmount;
    }

    public BigDecimal getCurrentExpansionAmount() {
        return currentExpansionAmount;
    }

    public void setCurrentExpansionAmount(BigDecimal currentExpansionAmount) {
        this.currentExpansionAmount = currentExpansionAmount;
    }

    public BigDecimal getOriginalSalesAmount() {
        return originalSalesAmount;
    }

    public void setOriginalSalesAmount(BigDecimal originalSalesAmount) {
        this.originalSalesAmount = originalSalesAmount;
    }

    public BigDecimal getCurrentSalesAmount() {
        return currentSalesAmount;
    }

    public void setCurrentSalesAmount(BigDecimal currentSalesAmount) {
        this.currentSalesAmount = currentSalesAmount;
    }

    public BigDecimal getOriginalMarketPrice() {
        return originalMarketPrice;
    }

    public void setOriginalMarketPrice(BigDecimal originalMarketPrice) {
        this.originalMarketPrice = originalMarketPrice;
    }

    public BigDecimal getCurrentMarketPrice() {
        return currentMarketPrice;
    }

    public void setCurrentMarketPrice(BigDecimal currentMarketPrice) {
        this.currentMarketPrice = currentMarketPrice;
    }

    public LocalDateTime getOriginalStartTime() {
        return originalStartTime;
    }

    public void setOriginalStartTime(LocalDateTime originalStartTime) {
        this.originalStartTime = originalStartTime;
    }

    public LocalDateTime getCurrentStartTime() {
        return currentStartTime;
    }

    public void setCurrentStartTime(LocalDateTime currentStartTime) {
        this.currentStartTime = currentStartTime;
    }

    public LocalDateTime getOriginalEndTime() {
        return originalEndTime;
    }

    public void setOriginalEndTime(LocalDateTime originalEndTime) {
        this.originalEndTime = originalEndTime;
    }

    public LocalDateTime getCurrentEndTime() {
        return currentEndTime;
    }

    public void setCurrentEndTime(LocalDateTime currentEndTime) {
        this.currentEndTime = currentEndTime;
    }

    public Integer getOriginalStoreCount() {
        return originalStoreCount;
    }

    public void setOriginalStoreCount(Integer originalStoreCount) {
        this.originalStoreCount = originalStoreCount;
    }

    public Integer getCurrentStoreCount() {
        return currentStoreCount;
    }

    public void setCurrentStoreCount(Integer currentStoreCount) {
        this.currentStoreCount = currentStoreCount;
    }

    public Integer getOriginalLimitCount() {
        return originalLimitCount;
    }

    public void setOriginalLimitCount(Integer originalLimitCount) {
        this.originalLimitCount = originalLimitCount;
    }

    public Integer getCurrentLimitCount() {
        return currentLimitCount;
    }

    public void setCurrentLimitCount(Integer currentLimitCount) {
        this.currentLimitCount = currentLimitCount;
    }

    public String getOriginalCardImage() {
        return originalCardImage;
    }

    public void setOriginalCardImage(String originalCardImage) {
        this.originalCardImage = originalCardImage;
    }

    public String getCurrentCardImage() {
        return currentCardImage;
    }

    public void setCurrentCardImage(String currentCardImage) {
        this.currentCardImage = currentCardImage;
    }

    public String getOriginalUsageRules() {
        return originalUsageRules;
    }

    public void setOriginalUsageRules(String originalUsageRules) {
        this.originalUsageRules = originalUsageRules;
    }

    public String getCurrentUsageRules() {
        return currentUsageRules;
    }

    public void setCurrentUsageRules(String currentUsageRules) {
        this.currentUsageRules = currentUsageRules;
    }

    public Integer getOriginalStatus() {
        return originalStatus;
    }

    public void setOriginalStatus(Integer originalStatus) {
        this.originalStatus = originalStatus;
    }

    public Integer getCurrentStatus() {
        return currentStatus;
    }

    public void setCurrentStatus(Integer currentStatus) {
        this.currentStatus = currentStatus;
    }

    public Integer getOriginalRank() {
        return originalRank;
    }

    public void setOriginalRank(Integer originalRank) {
        this.originalRank = originalRank;
    }

    public Integer getCurrentRank() {
        return currentRank;
    }

    public void setCurrentRank(Integer currentRank) {
        this.currentRank = currentRank;
    }

    public int getOriginalCardType() {
        return originalCardType;
    }

    public void setOriginalCardType(int originalCardType) {
        this.originalCardType = originalCardType;
    }

    public int getCurrentCardType() {
        return currentCardType;
    }

    public void setCurrentCardType(int currentCardType) {
        this.currentCardType = currentCardType;
    }

    public List<ShopInfoV2> getOriginalShopInfoList() {
        return originalShopInfoList;
    }

    public void setOriginalShopInfoList(List<ShopInfoV2> originalShopInfoList) {
        this.originalShopInfoList = originalShopInfoList;
    }

    public List<ShopInfoV2> getCurrentShopInfoList() {
        return currentShopInfoList;
    }

    public void setCurrentShopInfoList(List<ShopInfoV2> currentShopInfoList) {
        this.currentShopInfoList = currentShopInfoList;
    }

    public String getOriginalCardDetailImage() {
        return originalCardDetailImage;
    }

    public void setOriginalCardDetailImage(String originalCardDetailImage) {
        this.originalCardDetailImage = originalCardDetailImage;
    }

    public String getCurrentCardDetailImage() {
        return currentCardDetailImage;
    }

    public void setCurrentCardDetailImage(String currentCardDetailImage) {
        this.currentCardDetailImage = currentCardDetailImage;
    }
}
