package com.jd.mallcoo.custom.pojo.mongo.custom.xingheCZK;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.ShopInfoV3;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.CouponInfoModel;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.beans.Transient;
import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;

/**
 * 星河 - 提货卡（提货卡/品类卡）配置
 */
@Document(collection = "XHStoredValueCard")
public class XHStoredValueCard extends BaseMallIdEntity {

    /**
     * 提货卡活动编码
     */
    @Field(value = "CardActivityNo")
    private String cardActivityNo;

    /**
     * 提货卡商品ID，星河关联唯一值
     */
    @Field(value = "CardProductID")
    private String cardProductID;

    /**
     * 提货卡商品Bin ID，星河关联唯一值
     */
    @Field(value = "ProductBinID")
    private String productBinID;

    /**
     * 卡名称
     */
    @Field(value = "CardName")
    private String cardName;

    /**
     * 活动名称
     */
    @Field(value = "CardTitle")
    private String cardTitle;


    /**
     * 活动副名称
     */
    @Field(value = "CardSubTitle")
    private String cardSubTitle;


    /**
     * 提货卡面额(元）=  膨胀金 + 售价【实际到账金额】赠金
     */
    @Field(value = "DisplayAmount")
    private BigDecimal displayAmount;

    /**
     * 赠金/赠金
     */
    @Field(value = "ExpansionAmount")
    private BigDecimal expansionAmount;

    /**
     * 提货卡售价(元）
     */
    @Field(value = "SalesAmount")
    private BigDecimal salesAmount;

    /**
     * 卡购买有效期（活动时间）
     */
    @Field(value = "StartTime")
    private LocalDateTime startTime;
    /**
     * 卡购买有效期
     */
    @Field(value = "EndTime")
    private LocalDateTime endTime;

    /**
     * 卡使用有效期
     */
    @Field(value = "UseStartTime")
    private LocalDateTime useStartTime;
    /**
     * 卡使用有效期
     */
    @Field(value = "UseEndTime")
    private  LocalDateTime useEndTime;

    /**
     * 列表展示开始时间
     */
    @Field(value = "ShowStartTime")
    private LocalDateTime showStartTime;
    /**
     * 列表展示结束时间
     */
    @Field(value = "ShowEndTime")
    private  LocalDateTime showEndTime;

    /**
     * 总库存(张）
     */
    @Field(value = "StoreCount")
    private Integer storeCount;

    /**
     * 售出数量
     */
    @Field(value = "SalesCount")
    private Integer salesCount;

    /**
     * 每人限购 0;不限制
     */
    @Field(value = "LimitCount")
    private Integer limitCount;

    /**
     * 卡样图片地址
     */
    @Field(value = "CardImage")
    private String cardImage;

    /**
     * 卡样详情图片地址
     */
    @Field(value = "CardDetailImage")
    private String cardDetailImage;


    /**
     * 提货卡使用规则
     */
    @Field(value = "UsageRules")
    private String usageRules;

    /**
     * 卡状态
     * 1：上架
     * 2：下架
     */
    @Field(value = "Status")
    private Integer status;

    @Field(value = "Rank")
    private Integer rank;

    /**
     * 提货卡类型
     * 1: COCO提货卡
     * 2: 品类提货卡
     */
    @Field(value = "CardType")
    private Integer cardType;

    /**
     * 适用商户
     */
    @Field(value = "ShopInfoList")
    private List<ShopInfoV3> shopInfoList;

    /**
     * 版本号
     */
    @Field(value = "Version")
    private Integer version;



    //region 抵扣

    /**
     * 支持积分抵扣
     */
    @Field(value = "HasPointDeduction")
    private boolean hasPointDeduction;

    /**
     * 抵扣积分值
     */
    @Field(value = "DeductionBonus")
    private Integer deductionBonus;

    /**
     * 抵扣金额值
     */
    @Field(value = "DeductionAmount")
    private BigDecimal deductionAmount;

    /**
     * 抵扣 最大金额值
     */
    @Field(value = "DeductionMaxAmount")
    private BigDecimal deductionMaxAmount;

    /**
     * 积分兑换比例配置
     */
    @Field(value = "PointDeductionModelList")
    private List<PointDeductionModel> pointDeductionModelList;


    /**
     * 支持券抵扣
     */
    @Field(value = "HasCouponDeduction")
    private boolean hasCouponDeduction;

    /**
     * 抵扣券配置 - 不投放
     */
    @Field(value = "DeductionCouponInfoList")
    private List<CouponInfoModel> deductionCouponInfoList;

    //endregion

    //region 赠送

    /**
     * 购卡送积分
     */
    @Field(value = "HasRewardPoint")
    private boolean hasRewardPoint;

    /**
     * 奖励积分值
     */
    @Field(value = "RewardBonus")
    private Integer rewardBonus;

    /**
     * 购卡送券
     */
    @Field(value = "HasRewardCoupon")
    private boolean hasRewardCoupon;

    /**
     * 赠送券配置 - 投放渠道
     */
    @Field(value = "RewardCouponInfo")
    private CouponInfoModel rewardCouponInfo;

    /**
     * 购卡送卡
     */
    @Field(value = "HasRewardStoredCard")
    private boolean hasRewardStoredCard;

    /**
     * 赠送卡配置
     */
    @Field(value = "RewardCardInfo")
    private StoredCardInfoModel rewardCardInfo;

    //endregion

    //region 奖励多种券
    /**
     * 赠送多种券配置 - 投放渠道
     */
    @Field(value = "RewardCouponInfoList")
    private List<CouponInfoModel> rewardCouponInfoList;
    //endregion

    //region 新增配置
    /**
     * 标签名称
     */
    @Field(value = "TagName")
    private String tagName;

    /**
     * 起售数量
     */
    @Field(value = "StartingQuantity")
    private Integer startingQuantity;


    /**
     * 每人每月限购 0;不限制
     */
    @Field(value = "MonthLimitCount")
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

    public boolean isHasPointDeduction() {
        return hasPointDeduction;
    }

    public void setHasPointDeduction(boolean hasPointDeduction) {
        this.hasPointDeduction = hasPointDeduction;
    }

    public Integer getDeductionBonus() {
        return deductionBonus;
    }

    public void setDeductionBonus(Integer deductionBonus) {
        this.deductionBonus = deductionBonus;
    }

    public BigDecimal getDeductionAmount() {
        return deductionAmount;
    }

    public void setDeductionAmount(BigDecimal deductionAmount) {
        this.deductionAmount = deductionAmount;
    }

    public BigDecimal getDeductionMaxAmount() {
        return deductionMaxAmount;
    }

    public void setDeductionMaxAmount(BigDecimal deductionMaxAmount) {
        this.deductionMaxAmount = deductionMaxAmount;
    }

    public List<PointDeductionModel> getPointDeductionModelList() {
        return pointDeductionModelList;
    }

    public void setPointDeductionModelList(List<PointDeductionModel> pointDeductionModelList) {
        this.pointDeductionModelList = pointDeductionModelList;
    }

    public boolean isHasCouponDeduction() {
        return hasCouponDeduction;
    }

    public void setHasCouponDeduction(boolean hasCouponDeduction) {
        this.hasCouponDeduction = hasCouponDeduction;
    }

    public List<CouponInfoModel> getDeductionCouponInfoList() {
        return deductionCouponInfoList;
    }

    public void setDeductionCouponInfoList(List<CouponInfoModel> deductionCouponInfoList) {
        this.deductionCouponInfoList = deductionCouponInfoList;
    }

    public boolean isHasRewardPoint() {
        return hasRewardPoint;
    }

    public void setHasRewardPoint(boolean hasRewardPoint) {
        this.hasRewardPoint = hasRewardPoint;
    }

    public Integer getRewardBonus() {
        return rewardBonus;
    }

    public void setRewardBonus(Integer rewardBonus) {
        this.rewardBonus = rewardBonus;
    }

    public boolean isHasRewardCoupon() {
        return hasRewardCoupon;
    }

    public void setHasRewardCoupon(boolean hasRewardCoupon) {
        this.hasRewardCoupon = hasRewardCoupon;
    }

    public CouponInfoModel getRewardCouponInfo() {
        return rewardCouponInfo;
    }

    public void setRewardCouponInfo(CouponInfoModel rewardCouponInfo) {
        this.rewardCouponInfo = rewardCouponInfo;
    }

    public boolean isHasRewardStoredCard() {
        return hasRewardStoredCard;
    }

    public void setHasRewardStoredCard(boolean hasRewardStoredCard) {
        this.hasRewardStoredCard = hasRewardStoredCard;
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

    public String getProductBinID() {
        return productBinID;
    }

    public void setProductBinID(String productBinID) {
        this.productBinID = productBinID;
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

    public String getUsageRules() {
        return usageRules;
    }

    public void setUsageRules(String usageRules) {
        this.usageRules = usageRules;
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

    public Integer getCardType() {
        return cardType;
    }

    public void setCardType(Integer cardType) {
        this.cardType = cardType;
    }

    public List<ShopInfoV3> getShopInfoList() {
        return shopInfoList;
    }

    public void setShopInfoList(List<ShopInfoV3> shopInfoList) {
        this.shopInfoList = shopInfoList;
    }

    public Integer getVersion() {
        return version;
    }

    public void setVersion(Integer version) {
        this.version = version;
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


    public StoredCardInfoModel getRewardCardInfo() {
        return rewardCardInfo;
    }

    public void setRewardCardInfo(StoredCardInfoModel rewardCardInfo) {
        this.rewardCardInfo = rewardCardInfo;
    }

    public List<CouponInfoModel> getRewardCouponInfoList() {
        return rewardCouponInfoList;
    }

    public void setRewardCouponInfoList(List<CouponInfoModel> rewardCouponInfoList) {
        this.rewardCouponInfoList = rewardCouponInfoList;
    }
}
