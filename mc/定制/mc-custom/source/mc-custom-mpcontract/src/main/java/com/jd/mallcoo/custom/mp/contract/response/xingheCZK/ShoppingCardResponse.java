package com.jd.mallcoo.custom.mp.contract.response.xingheCZK;

import com.alibaba.excel.annotation.ExcelIgnore;
import com.alibaba.excel.annotation.ExcelProperty;
import com.alibaba.excel.annotation.format.DateTimeFormat;
import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.mp.contract.base.BaseDto;
import com.jd.mallcoo.custom.mp.contract.base.ShopInfoV3Dto;
import com.jd.mallcoo.custom.mp.contract.response.huiju.CouponInformationModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotNull;
import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

public class ShoppingCardResponse {

    @ApiModelProperty(value = "ID", required = true)
    @ExcelProperty(index = 0, value = "ID")
    private Long id;


    /**
     * 提货卡活动编码
     */
    @ApiModelProperty(value = "提货卡活动编码")
    @ExcelProperty(index = 1, value = "提货卡活动编码")
    private String cardActivityNo;


    /**
     * 卡名称
     */
    @ApiModelProperty(value = "卡名称")
    @ExcelProperty(index = 2, value = "卡名称")
    private String cardName;

    /**
     * 活动标题
     */
    @ApiModelProperty(value = "活动标题")
    @ExcelProperty(index = 3, value = "活动标题")
    private String cardTitle;

    /**
     * 活动副标题
     */
    @ApiModelProperty(value = "活动副标题")
    @ExcelIgnore
    private String cardSubTitle;


    /**
     * 提货卡面额(元）=  赠金 + 售价【实际到账金额】
     */
    @ApiModelProperty(value = "提货卡面额")
    @ExcelProperty(index = 4, value = "提货卡面额")
    private BigDecimal displayAmount;

    /**
     * 膨胀金
     */
    @ApiModelProperty(value = "赠金")
    @ExcelProperty(index = 5, value = "赠金")
    private BigDecimal expansionAmount;

    /**
     * 提货卡售价(元）
     */
    @ApiModelProperty(value = "提货卡售价")
    @ExcelProperty(index = 6, value = "提货卡售价")
    private BigDecimal salesAmount;


    /**
     * 提货卡商品ID，星河关联唯一值
     */
    @ApiModelProperty(value = "提货卡商品ID")
    @ExcelIgnore
    private String cardProductID;

    @ApiModelProperty(value = "提货卡BINID")
    @ExcelProperty(index = 7, value = "卡BIN")
    private String productBinID;


    /**
     * 提货卡类型
     * 1: COCO提货卡
     * 2: 品类提货卡
     */
    @ApiModelProperty(value = "提货卡类型")
    @ExcelIgnore
    private Integer cardType;
    @ExcelProperty(index = 8, value = "提货卡类型")
    private String cardTypeStr;

    @ApiModelProperty(value = "列表展示开始时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    @ExcelIgnore
    private LocalDateTime showStartTime;
    @ExcelProperty(index = 9, value = "列表展示开始时间")
    private String showStartTimeStr;


    @ApiModelProperty(value = "列表展示结束时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    @ExcelIgnore
    private LocalDateTime showEndTime;
    @ExcelProperty(index = 10, value = "列表展示结束时间")
    private String showEndTimeStr;


    /**
     * 卡使用有效期
     */
    @ApiModelProperty(value = "卡使用有效期")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    @ExcelIgnore
    private LocalDateTime useStartTime;
    /**
     * 卡使用有效期
     */
    @ApiModelProperty(value = "卡使用有效期")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    @ExcelIgnore
    private  LocalDateTime useEndTime;

    /**
     * 卡购买有效期（活动时间）
     */
    @ApiModelProperty(value = "卡购买有效期开始时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    @ExcelIgnore
    private LocalDateTime startTime;
    @ExcelProperty(index = 11, value = "卡购买有效期开始时间")
    private String startTimeStr;
    /**
     * 卡购买有效期
     */
    @ApiModelProperty(value = "卡购买有效期")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    @ExcelIgnore
    private LocalDateTime endTime;
    @ExcelProperty(index = 12, value = "卡购买有效期结束时间")
    private String endTimeStr;

    /**
     * 总库存(张）
     */
    @ApiModelProperty(value = "总库存")
    @ExcelProperty(index = 13, value = "总库存")
    private Integer storeCount;

    /**
     * 售出数量
     */
    @ApiModelProperty(value = "售出数量")
    @ExcelProperty(index = 14, value = "售出数量")
    private Integer salesCount;

    /**
     * 每人限购 0;不限制
     */
    @ApiModelProperty(value = "每人限购")
    @ExcelIgnore
    private Integer limitCount;

    /**
     * 卡样图片地址
     */
    @ApiModelProperty(value = "卡样图片地址")
    @ExcelIgnore
    private String cardImage;

    /**
     * 卡样详情图片地址
     */
    @ApiModelProperty(value = "卡样详情图片地址")
    @ExcelIgnore
    private String cardDetailImage;


    /**
     * 提货卡使用规则
     */
    @ApiModelProperty(value = "提货卡使用规则")
    @ExcelIgnore
    private String usageRules;

    @ApiModelProperty(value = "Rank")
    @ExcelProperty(index = 15, value = "权重")
    private Integer rank;

    /**
     * 卡状态
     * 1：上架
     * 2：下架
     */
    @ApiModelProperty(value = "卡状态")
    @ExcelIgnore
    private Integer status;
    @ExcelProperty(index = 16, value = "卡状态")
    private String statusStr;


    /**
     * 创建人Id
     */
    @ApiModelProperty(value = "创建人Id", required = true)
    @ExcelIgnore
    private Long creatorId;

    /**
     * 创建人
     */
    @ApiModelProperty(value = "创建人", required = true)
    @ExcelProperty(index = 17, value = "创建人")
    private String creator;


    /**
     * 创建时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @ApiModelProperty(value = "创建时间", required = true)
    @ExcelIgnore
    private LocalDateTime createTime;
    @ExcelProperty(index = 18, value = "创建时间")
    private String createTimeStr;

    /**
     * 更新人Id
     */
    @ApiModelProperty(value = "更新人Id", required = true)
    @ExcelIgnore
    private Long updatorId;

    /**
     * 更新人
     */
    @ApiModelProperty(value = "更新人", required = true)
    @ExcelProperty(index = 19, value = "更新人")
    private String updator;

    /**
     * 更新时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @ApiModelProperty(value = "更新时间", required = true)
    @ExcelIgnore
    private LocalDateTime updateTime;
    @ExcelProperty(index = 20, value = "更新时间")
    private String updateTimeStr;

    /**
     * 适用商户
     */
    @ApiModelProperty(value = "适用商户")
    @ExcelIgnore
    private List<ShopInfoV3Dto> shopInfoList;

    //region 抵扣配置
    @ApiModelProperty(value = "支持积分抵扣")
    @ExcelIgnore
    private boolean hasPointDeduction;

    @ApiModelProperty(value = "抵扣积分值")
    @ExcelIgnore
    private Integer deductionBonus;

    @ApiModelProperty(value = "抵扣金额值")
    @ExcelIgnore
    private BigDecimal deductionAmount;

    @ApiModelProperty(value = "抵扣最大金额值")
    @ExcelIgnore
    private BigDecimal deductionMaxAmount;

    @ApiModelProperty(value = "积分兑换比例配置")
    @ExcelIgnore
    private List<PointDeductionModel> pointDeductionModelList;

    @ApiModelProperty(value = "支持券抵扣")
    @ExcelIgnore
    private boolean hasCouponDeduction;

    @ApiModelProperty(value = "券配置")
    @ExcelIgnore
    private List<CouponInformationModel> deductionCouponInfoList;
    //endregion

    //region 赠送
    @ApiModelProperty(value = "购卡送积分")
    @ExcelIgnore
    private boolean hasRewardPoint;

    @ApiModelProperty(value = "奖励积分值")
    @ExcelIgnore
    private Integer rewardBonus;

    @ApiModelProperty(value = "购卡送券")
    @ExcelIgnore
    private boolean hasRewardCoupon;

    @ApiModelProperty(value = "赠送券配置")
    @ExcelIgnore
    private CouponInformationModel rewardCouponInfo;

    @ExcelIgnore
    @ApiModelProperty(value = "赠送多券配置")
    private List<CouponInformationModel> rewardCouponInfoList;

    @ApiModelProperty(value = "购卡送卡")
    @ExcelIgnore
    private boolean hasRewardStoredCard;

    @ApiModelProperty(value = "赠送卡配置")
    @ExcelIgnore
    private StoredCardInfoModelDTO rewardCardInfo;
    @ExcelIgnore
    private List<StoredCardInfoModelDTO> rewardCardInfoList;
    //endregion

    //region 新增配置

    @ApiModelProperty(value = "标签名称")
    @ExcelProperty(index = 21, value = "标签名称")
    private String tagName;

    @ApiModelProperty(value = "起售数量")
    @ExcelProperty(index = 22, value = "起售数量")
    private Integer startingQuantity;

    /**
     * 每人每月限购 0;不限制
     */
    @ApiModelProperty(value = "每人每月限购")
    @ExcelProperty(index = 23, value = "每人每月限购")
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

    public String getShowStartTimeStr() {
        return showStartTimeStr;
    }

    public void setShowStartTimeStr(String showStartTimeStr) {
        this.showStartTimeStr = showStartTimeStr;
    }

    public String getShowEndTimeStr() {
        return showEndTimeStr;
    }

    public void setShowEndTimeStr(String showEndTimeStr) {
        this.showEndTimeStr = showEndTimeStr;
    }

    public String getStartTimeStr() {
        return startTimeStr;
    }

    public void setStartTimeStr(String startTimeStr) {
        this.startTimeStr = startTimeStr;
    }

    public String getEndTimeStr() {
        return endTimeStr;
    }

    public void setEndTimeStr(String endTimeStr) {
        this.endTimeStr = endTimeStr;
    }

    public String getCreateTimeStr() {
        return createTimeStr;
    }

    public void setCreateTimeStr(String createTimeStr) {
        this.createTimeStr = createTimeStr;
    }

    public String getUpdateTimeStr() {
        return updateTimeStr;
    }

    public void setUpdateTimeStr(String updateTimeStr) {
        this.updateTimeStr = updateTimeStr;
    }

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public String getCardTypeStr() {
        return cardTypeStr;
    }

    public void setCardTypeStr(String cardTypeStr) {
        this.cardTypeStr = cardTypeStr;
    }

    public String getStatusStr() {
        return statusStr;
    }

    public void setStatusStr(String statusStr) {
        this.statusStr = statusStr;
    }

    public Long getCreatorId() {
        return creatorId;
    }

    public void setCreatorId(Long creatorId) {
        this.creatorId = creatorId;
    }

    public String getCreator() {
        return creator;
    }

    public void setCreator(String creator) {
        this.creator = creator;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        if(createTime != null){
            this.createTimeStr = DateTimeUtil.getLocalDateTimeToStr(createTime,"");
        }
        this.createTime = createTime;
    }

    public Long getUpdatorId() {
        return updatorId;
    }

    public void setUpdatorId(Long updatorId) {
        this.updatorId = updatorId;
    }

    public String getUpdator() {
        return updator;
    }

    public void setUpdator(String updator) {
        this.updator = updator;
    }

    public LocalDateTime getUpdateTime() {
        return updateTime;
    }

    public void setUpdateTime(LocalDateTime updateTime) {
        if(updateTime != null){
            this.updateTimeStr = DateTimeUtil.getLocalDateTimeToStr(updateTime,"");
        }
        this.updateTime = updateTime;
    }

    public List<CouponInformationModel> getRewardCouponInfoList() {
        return rewardCouponInfoList;
    }

    public void setRewardCouponInfoList(List<CouponInformationModel> rewardCouponInfoList) {
        this.rewardCouponInfoList = rewardCouponInfoList;
    }

    public List<StoredCardInfoModelDTO> getRewardCardInfoList() {
        return rewardCardInfoList;
    }

    public void setRewardCardInfoList(List<StoredCardInfoModelDTO> rewardCardInfoList) {
        this.rewardCardInfoList = rewardCardInfoList;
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

    public String getProductBinID() {
        return productBinID;
    }

    public void setProductBinID(String productBinID) {
        this.productBinID = productBinID;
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
        if(startTime != null){
            this.startTimeStr = DateTimeUtil.getLocalDateTimeToStr(startTime,"");
        }
        this.startTime = startTime;
    }

    public LocalDateTime getEndTime() {
        return endTime;
    }

    public void setEndTime(LocalDateTime endTime) {
        if(endTime != null){
            this.endTimeStr = DateTimeUtil.getLocalDateTimeToStr(endTime,"");
        }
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
        String statusStr = "";
        if(status != null){
            switch (status){
                case 1:
                    statusStr = "上架";
                    break;
                case 2:
                    statusStr = "下架";
                    break;
                default:
                    break;
            }
        }
        this.statusStr = statusStr;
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
        String typeStr = "";
        if(cardType != null){
            switch (cardType){
                case 1:
                    typeStr = "通用提货卡";
                    break;
                case 2:
                    typeStr = "品类提货卡";
                    break;
                default:
                    break;
            }
        }
        this.cardTypeStr = typeStr;
        this.cardType = cardType;
    }

    public List<ShopInfoV3Dto> getShopInfoList() {
        return shopInfoList;
    }

    public void setShopInfoList(List<ShopInfoV3Dto> shopInfoList) {
        this.shopInfoList = shopInfoList;
    }

    public LocalDateTime getShowStartTime() {
        return showStartTime;
    }

    public void setShowStartTime(LocalDateTime showStartTime) {
        if(showStartTime != null){
            this.showStartTimeStr = DateTimeUtil.getLocalDateTimeToStr(showStartTime,"");
        }
        this.showStartTime = showStartTime;
    }

    public LocalDateTime getShowEndTime() {
        return showEndTime;
    }

    public void setShowEndTime(LocalDateTime showEndTime) {
        if(showEndTime != null){
            this.showEndTimeStr = DateTimeUtil.getLocalDateTimeToStr(showEndTime,"");
        }
        this.showEndTime = showEndTime;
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
        if(rewardCardInfo != null){
            this.rewardCardInfoList = new ArrayList<>();
            this.rewardCardInfoList.add(rewardCardInfo);
        }
    }
}
