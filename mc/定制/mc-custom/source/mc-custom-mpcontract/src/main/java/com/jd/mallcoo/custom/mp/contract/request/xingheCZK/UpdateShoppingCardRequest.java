package com.jd.mallcoo.custom.mp.contract.request.xingheCZK;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.mp.contract.base.ShopInfoV3Dto;
import com.jd.mallcoo.custom.mp.contract.response.huiju.CouponInformationModel;
import com.jd.mallcoo.custom.mp.contract.response.xingheCZK.PointDeductionModel;
import com.jd.mallcoo.custom.mp.contract.response.xingheCZK.StoredCardInfoModelDTO;
import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;

public class UpdateShoppingCardRequest extends BaseMallIDRequest {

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
     * 储值卡商品ID，星河关联唯一值
     */
    @ApiModelProperty(value = "储值卡商品ID")
    private String cardProductID;

    @ApiModelProperty(value = "储值卡BINID")
    private String productBinID;

    /**
     * 卡名称
     */
    @ApiModelProperty(value = "卡名称")
    private String cardName;


    /**
     * 活动标题
     */
    @ApiModelProperty(value = "活动标题")
    private String cardTitle;


    /**
     * 活动副标题
     */
    @ApiModelProperty(value = "活动副标题")
    private String cardSubTitle;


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

    @ApiModelProperty(value = "列表展示开始时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime showStartTime;


    @ApiModelProperty(value = "列表展示结束时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private  LocalDateTime showEndTime;

    /**
     * 储值卡面额(元）=  赠金 + 售价【实际到账金额】
     */
    @ApiModelProperty(value = "储值卡面额")
    private BigDecimal displayAmount;

    /**
     * 膨胀金
     */
    @ApiModelProperty(value = "赠金")
    private BigDecimal expansionAmount;

    /**
     * 储值卡售价(元）
     */
    @ApiModelProperty(value = "储值卡售价")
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
     * 总库存(张）
     */
    @ApiModelProperty(value = "总库存")
    private Integer storeCount;

    /**
     * 售出数量
     */
    @ApiModelProperty(value = "售出数量")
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
     * 卡样详情图片地址
     */
    @ApiModelProperty(value = "卡样详情图片地址")
    private String cardDetailImage;


    /**
     * 储值卡使用规则
     */
    @ApiModelProperty(value = "储值卡使用规则")
    private String usageRules;

    /**
     * 卡状态
     * 1：上架
     * 2：下架
     */
    @ApiModelProperty(value = "卡状态")
    private Integer status;

    @ApiModelProperty(value = "Rank")
    private Integer rank;

    /**
     * 储值卡类型
     * 1: COCO提货卡
     * 2: 品类提货卡
     */
    @ApiModelProperty(value = "储值卡类型")
    private Integer cardType;

    /**
     * 适用商户
     */
    @ApiModelProperty(value = "适用商户")
    private List<ShopInfoV3Dto> shopInfoList;


    //region 抵扣配置
    @ApiModelProperty(value = "支持积分抵扣")
    private boolean hasPointDeduction;

    @ApiModelProperty(value = "抵扣积分值")
    private Integer deductionBonus;

    @ApiModelProperty(value = "抵扣金额值")
    private BigDecimal deductionAmount;

    @ApiModelProperty(value = "抵扣最大金额值")
    private BigDecimal deductionMaxAmount;

    @ApiModelProperty(value = "积分兑换比例配置")
    private List<PointDeductionModel> pointDeductionModelList;

    @ApiModelProperty(value = "支持券抵扣")
    private boolean hasCouponDeduction;

    @ApiModelProperty(value = "券配置")
    private List<CouponInformationModel> deductionCouponInfoList;
    //endregion

    //region 赠送
    @ApiModelProperty(value = "购卡送积分")
    private boolean hasRewardPoint;

    @ApiModelProperty(value = "奖励积分值")
    private Integer rewardBonus;

    @ApiModelProperty(value = "购卡送券")
    private boolean hasRewardCoupon;

    @ApiModelProperty(value = "赠送券配置")
    private CouponInformationModel rewardCouponInfo;

    @ApiModelProperty(value = "购卡送卡")
    private boolean hasRewardStoredCard;

    @ApiModelProperty(value = "赠送卡配置")
    private StoredCardInfoModelDTO rewardCardInfo;
    //endregion

    //region 多券配置
    @ApiModelProperty(value = "赠送券配置")
    private List<CouponInformationModel> rewardCouponInfoList;
    //endregion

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

    public List<CouponInformationModel> getRewardCouponInfoList() {
        return rewardCouponInfoList;
    }

    public void setRewardCouponInfoList(List<CouponInformationModel> rewardCouponInfoList) {
        this.rewardCouponInfoList = rewardCouponInfoList;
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

    public String getProductBinID() {
        return productBinID;
    }

    public void setProductBinID(String productBinID) {
        this.productBinID = productBinID;
    }

    public String getCardName() {
        return cardName;
    }

    public void setCardName(String cardName) {
        this.cardName = cardName;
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

    public List<ShopInfoV3Dto> getShopInfoList() {
        return shopInfoList;
    }

    public void setShopInfoList(List<ShopInfoV3Dto> shopInfoList) {
        this.shopInfoList = shopInfoList;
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

    public List<CouponInformationModel> getDeductionCouponInfoList() {
        return deductionCouponInfoList;
    }

    public void setDeductionCouponInfoList(List<CouponInformationModel> deductionCouponInfoList) {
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

    public CouponInformationModel getRewardCouponInfo() {
        return rewardCouponInfo;
    }

    public void setRewardCouponInfo(CouponInformationModel rewardCouponInfo) {
        this.rewardCouponInfo = rewardCouponInfo;
    }

    public boolean isHasRewardStoredCard() {
        return hasRewardStoredCard;
    }

    public void setHasRewardStoredCard(boolean hasRewardStoredCard) {
        this.hasRewardStoredCard = hasRewardStoredCard;
    }

    public StoredCardInfoModelDTO getRewardCardInfo() {
        return rewardCardInfo;
    }

    public void setRewardCardInfo(StoredCardInfoModelDTO rewardCardInfo) {
        this.rewardCardInfo = rewardCardInfo;
    }
}
