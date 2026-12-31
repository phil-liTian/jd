package com.jd.mallcoo.custom.pojo.mongo.custom.jinguanghua;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.ShopInfoV2;
import org.springframework.data.mongodb.core.mapping.Field;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;

/**
 * 金光华 - 储值卡
 */
public class JGHOriginalStoredValueCardLog extends BaseMallIdEntity {

    /**
     * 卡名称
     */
    @Field(value = "OriginalCardName")
    private String originalCardName;
    @Field(value = "CurrentCardName")
    private String currentCardName;

    /**
     * 储值卡面额(元）
     */
    @Field(value = "OriginalDisplayAmount")
    private BigDecimal originalDisplayAmount;
    @Field(value = "CurrentDisplayAmount")
    private BigDecimal currentDisplayAmount;

    /**
     * 储值卡售价(元）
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
     * 卡使用有效期
     */
    @Field(value = "OriginalUseStartTime")
    private LocalDateTime originalUseStartTime;
    @Field(value = "CurrentUseStartTime")
    private LocalDateTime currentUseStartTime;

    /**
     * 卡使用有效期
     */
    @Field(value = "OriginalUseEndTime")
    private  LocalDateTime originalUseEndTime;
    @Field(value = "CurrentUseEndTime")
    private  LocalDateTime currentUseEndTime;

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
     * 售出数量
     */
    @Field(value = "OriginalSalesCount")
    private Integer originalSalesCount;
    @Field(value = "CurrentSalesCount")
    private Integer currentSalesCount;

    /**
     * 每人限购 0;不限制
     */
    @Field(value = "OriginalLimitCount")
    private Integer originalLimitCount;
    @Field(value = "CurrentLimitCount")
    private Integer currentLimitCount;


    /**
     * 所属分类 CID
     */
    @Field(value = "OriginalCID")
    private String originalCID;
    @Field(value = "CurrentCID")
    private String currentCID;

    /**
     * 卡样图片地址
     */
    @Field(value = "OriginalCardImage")
    private String originalCardImage;
    @Field(value = "CurrentCardImage")
    private String currentCardImage;

    /**
     * 卡详情说明
     */
    @Field(value = "OriginalCardDetail")
    private String originalCardDetail;
    @Field(value = "CurrentCardDetail")
    private String currentCardDetail;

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
     * 储值卡类型
     * 0: 现金购买
     * 1: 积分购买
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

    public LocalDateTime getOriginalUseStartTime() {
        return originalUseStartTime;
    }

    public void setOriginalUseStartTime(LocalDateTime originalUseStartTime) {
        this.originalUseStartTime = originalUseStartTime;
    }

    public LocalDateTime getCurrentUseStartTime() {
        return currentUseStartTime;
    }

    public void setCurrentUseStartTime(LocalDateTime currentUseStartTime) {
        this.currentUseStartTime = currentUseStartTime;
    }

    public LocalDateTime getOriginalUseEndTime() {
        return originalUseEndTime;
    }

    public void setOriginalUseEndTime(LocalDateTime originalUseEndTime) {
        this.originalUseEndTime = originalUseEndTime;
    }

    public LocalDateTime getCurrentUseEndTime() {
        return currentUseEndTime;
    }

    public void setCurrentUseEndTime(LocalDateTime currentUseEndTime) {
        this.currentUseEndTime = currentUseEndTime;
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

    public Integer getOriginalSalesCount() {
        return originalSalesCount;
    }

    public void setOriginalSalesCount(Integer originalSalesCount) {
        this.originalSalesCount = originalSalesCount;
    }

    public Integer getCurrentSalesCount() {
        return currentSalesCount;
    }

    public void setCurrentSalesCount(Integer currentSalesCount) {
        this.currentSalesCount = currentSalesCount;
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

    public String getOriginalCID() {
        return originalCID;
    }

    public void setOriginalCID(String originalCID) {
        this.originalCID = originalCID;
    }

    public String getCurrentCID() {
        return currentCID;
    }

    public void setCurrentCID(String currentCID) {
        this.currentCID = currentCID;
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

    public String getOriginalCardDetail() {
        return originalCardDetail;
    }

    public void setOriginalCardDetail(String originalCardDetail) {
        this.originalCardDetail = originalCardDetail;
    }

    public String getCurrentCardDetail() {
        return currentCardDetail;
    }

    public void setCurrentCardDetail(String currentCardDetail) {
        this.currentCardDetail = currentCardDetail;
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
}
