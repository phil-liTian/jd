package com.jd.mallcoo.tuan.mp.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.tuan.mp.contract.base.BaseDTO;
import com.jd.mallcoo.tuan.mp.contract.model.*;
import io.swagger.v3.oas.annotations.media.Schema;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;
import java.util.Map;

@Schema(description = "团购DTO")
public class TuanOfferDto extends BaseDTO {

    @Schema(description = "ID")
    @JsonProperty("ID")
    private Long id;

    @Schema(description = "商场ID")
    @JsonProperty("MallId")
    private long mallId;

    @Schema(description = "名称")
    @JsonProperty("Name")
    private String name;

    @Schema(description = "类型")
    @JsonProperty("Type")
    private Integer type;

    @Schema(description = "分类Id")
    @JsonProperty("CategoryId")
    private long categoryId;

    @Schema(description = "限购")
    @JsonProperty("BuyLimit")
    private int buyLimit;

    @Schema(description = "起购数量")
    @JsonProperty("BuyMinLimit")
    private int buyMinLimit;

    @Schema(description = "是否不在列表展示")
    @JsonProperty("IsNotShow")
    private boolean isNotShow;

    @Schema(description = "市场价")
    @JsonProperty("MarketPrice")
    private BigDecimal marketPrice;

    @Schema(description = "买家留言是否必填")
    @JsonProperty("BuyerMessageRequired")
    private boolean buyerMessageRequired;

    @Schema(description = "买家留言显示标题")
    @JsonProperty("BuyerMessageTitle")
    private String buyerMessageTitle;

    @Schema(description = "买家留言提示文案")
    @JsonProperty("BuyerMessageTip")
    private String buyerMessageTip;

    @Schema(description = "团购价")
    @JsonProperty("Price")
    private BigDecimal price;

    @Schema(description = "可退款")
    @JsonProperty("CanRefund")
    private boolean canRefund;

    @Schema(description = "券过期自动退款")
    @JsonProperty("ExpireAutoRefund")
    private boolean expireAutoRefund;

    @Schema(description = "需要退款审核")
    @JsonProperty("NeedRefundAudit")
    private Boolean needRefundAudit;

    @Schema(description = "库存")
    @JsonProperty("Stock")
    private int stock;

    @Schema(description = "有效开始时间")
    @JsonProperty("BeginTime")
    private LocalDateTime beginTime;

    @Schema(description = "有效结束时间")
    @JsonProperty("EndTime")
    private LocalDateTime endTime;

    @Schema(description = "大图ID")
    @JsonProperty("BigPhotoID")
    private long bigPhotoId;

    @Schema(description = "大图")
    @JsonProperty("BigImage")
    private String bigImage;

    @Schema(description = "小图ID")
    @JsonProperty("SmallPhotoID")
    private long smallPhotoId;

    @Schema(description = "小图")
    @JsonProperty("SmallImage")
    private String smallImage;

    @Schema(description = "展示开始时间")
    @JsonProperty("ShowBeginTime")
    private LocalDateTime showBeginTime;

    @Schema(description = "展示结束时间")
    @JsonProperty("ShowEndTime")
    private LocalDateTime showEndTime;

    @Schema(description = "预设购买人数")
    @JsonProperty("PreSaled")
    private int preSaled;

    @Schema(description = "实际购买人数")
    @JsonProperty("Saled")
    private int saled;

    @Schema(description = "排序权重")
    @JsonProperty("Weight")
    private int weight;

    @Schema(description = "特殊状态")
    @JsonProperty("Remarks")
    private List<Remark> remarks;

    @Schema(description = "状态")
    @JsonProperty("Status")
    private Integer status;

    @Schema(description = "上下架状态[1|上架，0|下架]")
    @JsonProperty("ShelfStatus")
    private Integer shelfStatus;

    @Schema(description = "记录创建时间")
    @JsonProperty("CreateTime")
    private LocalDateTime createTime;

    @Schema(description = "记录创建人ID")
    @JsonProperty("CreateID")
    private long createId;

    @Schema(description = "创建人")
    @JsonProperty("Creator")
    private String creator;

    @Schema(description = "最后一次修改时间")
    @JsonProperty("UpdateTime")
    private LocalDateTime updateTime;

    @Schema(description = "修改人ID")
    @JsonProperty("UpdateID")
    private long updateId;

    @Schema(description = "修改人")
    @JsonProperty("Updator")
    private String updator;

    @Schema(description = "版本号")
    @JsonProperty("Version")
    private int version;

    @Schema(description = "需要会员卡才可购买")
    @JsonProperty("NeedMallCard")
    private boolean needMallCard;

    @Schema(description = "付费会员专享")
    @JsonProperty("PaidMembersOnly")
    private boolean paidMembersOnly;

    @Schema(description = "仅支持平安付")
    @JsonProperty("AllowPaPayOnly")
    private boolean allowPaPayOnly;

    @Schema(description = "会员卡类型集合")
    @JsonProperty("MallCardTypes")
    private List<MallCardTypeObj> mallCardTypes;

    @Schema(description = "是否隐藏预设购买人数")
    @JsonProperty("IsHidePresetBuy")
    private boolean isHidePresetBuy;

    @Schema(description = "是否允许人数未满到期成团")
    @JsonProperty("IsFormedAtMaturity")
    private boolean isFormedAtMaturity;

    @Schema(description = "成团人数")
    @JsonProperty("GroupPeopleNumber")
    private int groupPeopleNumber;

    @Schema(description = "拼团有效期,以分钟计数")
    @JsonProperty("GroupExpire")
    private long groupExpire;

    @Schema(description = "拼团价")
    @JsonProperty("GroupPrice")
    private BigDecimal groupPrice;

    @Schema(description = "拼主价")
    @JsonProperty("GroupMasterPrice")
    private BigDecimal groupMasterPrice;

    @Schema(description = "是否支持积分抵扣")
    @JsonProperty("IsAllowScoreDeduct")
    private boolean isAllowScoreDeduct;

    @Schema(description = "最高抵扣金额")
    @JsonProperty("MaxDeductAmount")
    private BigDecimal maxDeductAmount;

    @Schema(description = "最高抵扣积分")
    @JsonProperty("MaxDeductScore")
    private long maxDeductScore;

    @Schema(description = "最小抵现积分")
    @JsonProperty("MinDeductScore")
    private long minDeductScore;

    @Schema(description = "最小可抵扣金额(以分为单位)")
    @JsonProperty("MinDeductAmount")
    private long minDeductAmount;

    @Schema(description = "付费会员等级集合")
    @JsonProperty("PaidMemberCardLevels")
    private List<MallCardTypeObj> paidMemberCardLevels;

    @Schema(description = "是否支持动态抵扣积分")
    @JsonProperty("IsAllowDynamicDeduct")
    private Boolean isAllowDynamicDeduct;

    @Schema(description = "团购价需支付金额")
    @JsonProperty("TuanPayAmount")
    private BigDecimal tuanPayAmount;

    @Schema(description = "拼团价需支付金额")
    @JsonProperty("GroupPayAmount")
    private BigDecimal groupPayAmount;

    @Schema(description = "拼主价需支付金额")
    @JsonProperty("GroupMasterPayAmount")
    private BigDecimal groupMasterPayAmount;

    @Schema(description = "团购价需支付积分")
    @JsonProperty("TuanPayScore")
    private long tuanPayScore;

    @Schema(description = "拼团价需支付积分")
    @JsonProperty("GroupPayScore")
    private long groupPayScore;

    @Schema(description = "拼主价需支付积分")
    @JsonProperty("GroupMasterPayScore")
    private long groupMasterPayScore;

    @Schema(description = "限购参数")
    @JsonProperty("BuyLimitParams")
    private BuyLimitParam buyLimitParams;

    @Schema(description = "是否开启会员优惠")
    @JsonProperty("IsOpenMemberLevelDiscount")
    private boolean isOpenMemberLevelDiscount;

    @Schema(description = "付费会员优惠")
    @JsonProperty("PaidMemberCardDiscount")
    private List<MallCardDiscountObj> paidMemberCardDiscount;

    @Schema(description = "会员优惠")
    @JsonProperty("MallCardDiscount")
    private List<MallCardDiscountObj> mallCardDiscount;

    @Schema(description = "是否支持用户转发和分享朋友圈")
    @JsonProperty("AllowShare")
    private Boolean allowShare;

    @Schema(description = "是否支持分账")
    @JsonProperty("EnableShareProfit")
    private Boolean enableShareProfit;

    @Schema(description = "是否使用适用范围")
    @JsonProperty("IsUseScope")
    private Boolean isUseScope = true;

    @Schema(description = "适用范围")
    @JsonProperty("IsOpenScope")
    private Boolean isOpenScope = true;

    @Schema(description = "券规则集合")
    @JsonProperty("CouponRuleIdList")
    private List<Long> couponRuleIdList;

    @Schema(description = "券对应商场or商家核销")
    @JsonProperty("TuanCoupons")
    private List<TuanCoupon> tuanCoupons;

    @Schema(description = "范围类型【1、全场通用；2、适合商户】")
    @JsonProperty("ScopeType")
    private int scopeType;

    @Schema(description = "商户集合")
    @JsonProperty("ShopIDList")
    private List<Long> shopIdList;

    @JsonProperty("Extended")
    private Map<String, Object> extended;

    public Map<String, Object> getExtended() {
        return extended;
    }

    public void setExtended(Map<String, Object> extended) {
        this.extended = extended;
    }

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }

    public long getCategoryId() {
        return categoryId;
    }

    public void setCategoryId(long categoryId) {
        this.categoryId = categoryId;
    }

    public int getBuyLimit() {
        return buyLimit;
    }

    public void setBuyLimit(int buyLimit) {
        this.buyLimit = buyLimit;
    }

    public int getBuyMinLimit() {
        return buyMinLimit;
    }

    public void setBuyMinLimit(int buyMinLimit) {
        this.buyMinLimit = buyMinLimit;
    }

    public boolean getIsNotShow() {
        return isNotShow;
    }

    public void setIsNotShow(boolean isNotShow) {
        this.isNotShow = isNotShow;
    }

    public BigDecimal getMarketPrice() {
        return marketPrice;
    }

    public void setMarketPrice(BigDecimal marketPrice) {
        this.marketPrice = marketPrice;
    }

    public boolean getBuyerMessageRequired() {
        return buyerMessageRequired;
    }

    public void setBuyerMessageRequired(boolean buyerMessageRequired) {
        this.buyerMessageRequired = buyerMessageRequired;
    }

    public String getBuyerMessageTitle() {
        return buyerMessageTitle;
    }

    public void setBuyerMessageTitle(String buyerMessageTitle) {
        this.buyerMessageTitle = buyerMessageTitle;
    }

    public String getBuyerMessageTip() {
        return buyerMessageTip;
    }

    public void setBuyerMessageTip(String buyerMessageTip) {
        this.buyerMessageTip = buyerMessageTip;
    }

    public BigDecimal getPrice() {
        return price;
    }

    public void setPrice(BigDecimal price) {
        this.price = price;
    }

    public boolean getCanRefund() {
        return canRefund;
    }

    public void setCanRefund(boolean canRefund) {
        this.canRefund = canRefund;
    }

    public boolean getExpireAutoRefund() {
        return expireAutoRefund;
    }

    public void setExpireAutoRefund(boolean expireAutoRefund) {
        this.expireAutoRefund = expireAutoRefund;
    }

    public Boolean getNeedRefundAudit() {
        return needRefundAudit;
    }

    public void setNeedRefundAudit(Boolean needRefundAudit) {
        this.needRefundAudit = needRefundAudit;
    }

    public int getStock() {
        return stock;
    }

    public void setStock(int stock) {
        this.stock = stock;
    }

    public LocalDateTime getBeginTime() {
        return beginTime;
    }

    public void setBeginTime(LocalDateTime beginTime) {
        this.beginTime = beginTime;
    }

    public LocalDateTime getEndTime() {
        return endTime;
    }

    public void setEndTime(LocalDateTime endTime) {
        this.endTime = endTime;
    }

    public long getBigPhotoId() {
        return bigPhotoId;
    }

    public void setBigPhotoId(long bigPhotoId) {
        this.bigPhotoId = bigPhotoId;
    }

    public String getBigImage() {
        return bigImage;
    }

    public void setBigImage(String bigImage) {
        this.bigImage = bigImage;
    }

    public long getSmallPhotoId() {
        return smallPhotoId;
    }

    public void setSmallPhotoId(long smallPhotoId) {
        this.smallPhotoId = smallPhotoId;
    }

    public String getSmallImage() {
        return smallImage;
    }

    public void setSmallImage(String smallImage) {
        this.smallImage = smallImage;
    }

    public LocalDateTime getShowBeginTime() {
        return showBeginTime;
    }

    public void setShowBeginTime(LocalDateTime showBeginTime) {
        this.showBeginTime = showBeginTime;
    }

    public LocalDateTime getShowEndTime() {
        return showEndTime;
    }

    public void setShowEndTime(LocalDateTime showEndTime) {
        this.showEndTime = showEndTime;
    }

    public int getPreSaled() {
        return preSaled;
    }

    public void setPreSaled(int preSaled) {
        this.preSaled = preSaled;
    }

    public int getSaled() {
        return saled;
    }

    public void setSaled(int saled) {
        this.saled = saled;
    }

    public int getWeight() {
        return weight;
    }

    public void setWeight(int weight) {
        this.weight = weight;
    }

    public List<Remark> getRemarks() {
        return remarks;
    }

    public void setRemarks(List<Remark> remarks) {
        this.remarks = remarks;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public Integer getShelfStatus() {
        return shelfStatus;
    }

    public void setShelfStatus(Integer shelfStatus) {
        this.shelfStatus = shelfStatus;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public long getCreateId() {
        return createId;
    }

    public void setCreateId(long createId) {
        this.createId = createId;
    }

    public String getCreator() {
        return creator;
    }

    public void setCreator(String creator) {
        this.creator = creator;
    }

    public LocalDateTime getUpdateTime() {
        return updateTime;
    }

    public void setUpdateTime(LocalDateTime updateTime) {
        this.updateTime = updateTime;
    }

    public long getUpdateId() {
        return updateId;
    }

    public void setUpdateId(long updateId) {
        this.updateId = updateId;
    }

    public String getUpdator() {
        return updator;
    }

    public void setUpdator(String updator) {
        this.updator = updator;
    }

    public int getVersion() {
        return version;
    }

    public void setVersion(int version) {
        this.version = version;
    }

    public boolean getNeedMallCard() {
        return needMallCard;
    }

    public void setNeedMallCard(boolean needMallCard) {
        this.needMallCard = needMallCard;
    }

    public boolean getPaidMembersOnly() {
        return paidMembersOnly;
    }

    public void setPaidMembersOnly(boolean paidMembersOnly) {
        this.paidMembersOnly = paidMembersOnly;
    }

    public boolean getAllowPaPayOnly() {
        return allowPaPayOnly;
    }

    public void setAllowPaPayOnly(boolean allowPaPayOnly) {
        this.allowPaPayOnly = allowPaPayOnly;
    }

    public List<MallCardTypeObj> getMallCardTypes() {
        return mallCardTypes;
    }

    public void setMallCardTypes(List<MallCardTypeObj> mallCardTypes) {
        this.mallCardTypes = mallCardTypes;
    }

    public boolean getIsHidePresetBuy() {
        return isHidePresetBuy;
    }

    public void setIsHidePresetBuy(boolean isHidePresetBuy) {
        this.isHidePresetBuy = isHidePresetBuy;
    }

    public boolean getIsFormedAtMaturity() {
        return isFormedAtMaturity;
    }

    public void setIsFormedAtMaturity(boolean isFormedAtMaturity) {
        this.isFormedAtMaturity = isFormedAtMaturity;
    }

    public int getGroupPeopleNumber() {
        return groupPeopleNumber;
    }

    public void setGroupPeopleNumber(int groupPeopleNumber) {
        this.groupPeopleNumber = groupPeopleNumber;
    }

    public long getGroupExpire() {
        return groupExpire;
    }

    public void setGroupExpire(long groupExpire) {
        this.groupExpire = groupExpire;
    }

    public BigDecimal getGroupPrice() {
        return groupPrice;
    }

    public void setGroupPrice(BigDecimal groupPrice) {
        this.groupPrice = groupPrice;
    }

    public BigDecimal getGroupMasterPrice() {
        return groupMasterPrice;
    }

    public void setGroupMasterPrice(BigDecimal groupMasterPrice) {
        this.groupMasterPrice = groupMasterPrice;
    }

    public boolean getIsAllowScoreDeduct() {
        return isAllowScoreDeduct;
    }

    public void setIsAllowScoreDeduct(boolean isAllowScoreDeduct) {
        this.isAllowScoreDeduct = isAllowScoreDeduct;
    }

    public BigDecimal getMaxDeductAmount() {
        return maxDeductAmount;
    }

    public void setMaxDeductAmount(BigDecimal maxDeductAmount) {
        this.maxDeductAmount = maxDeductAmount;
    }

    public long getMaxDeductScore() {
        return maxDeductScore;
    }

    public void setMaxDeductScore(long maxDeductScore) {
        this.maxDeductScore = maxDeductScore;
    }

    public long getMinDeductScore() {
        return minDeductScore;
    }

    public void setMinDeductScore(long minDeductScore) {
        this.minDeductScore = minDeductScore;
    }

    public long getMinDeductAmount() {
        return minDeductAmount;
    }

    public void setMinDeductAmount(long minDeductAmount) {
        this.minDeductAmount = minDeductAmount;
    }

    public List<MallCardTypeObj> getPaidMemberCardLevels() {
        return paidMemberCardLevels;
    }

    public void setPaidMemberCardLevels(List<MallCardTypeObj> paidMemberCardLevels) {
        this.paidMemberCardLevels = paidMemberCardLevels;
    }

    public Boolean getIsAllowDynamicDeduct() {
        return isAllowDynamicDeduct;
    }

    public void setIsAllowDynamicDeduct(Boolean isAllowDynamicDeduct) {
        this.isAllowDynamicDeduct = isAllowDynamicDeduct;
    }

    public BigDecimal getTuanPayAmount() {
        return tuanPayAmount;
    }

    public void setTuanPayAmount(BigDecimal tuanPayAmount) {
        this.tuanPayAmount = tuanPayAmount;
    }

    public BigDecimal getGroupPayAmount() {
        return groupPayAmount;
    }

    public void setGroupPayAmount(BigDecimal groupPayAmount) {
        this.groupPayAmount = groupPayAmount;
    }

    public BigDecimal getGroupMasterPayAmount() {
        return groupMasterPayAmount;
    }

    public void setGroupMasterPayAmount(BigDecimal groupMasterPayAmount) {
        this.groupMasterPayAmount = groupMasterPayAmount;
    }

    public long getTuanPayScore() {
        return tuanPayScore;
    }

    public void setTuanPayScore(long tuanPayScore) {
        this.tuanPayScore = tuanPayScore;
    }

    public long getGroupPayScore() {
        return groupPayScore;
    }

    public void setGroupPayScore(long groupPayScore) {
        this.groupPayScore = groupPayScore;
    }

    public long getGroupMasterPayScore() {
        return groupMasterPayScore;
    }

    public void setGroupMasterPayScore(long groupMasterPayScore) {
        this.groupMasterPayScore = groupMasterPayScore;
    }

    public BuyLimitParam getBuyLimitParams() {
        return buyLimitParams;
    }

    public void setBuyLimitParams(BuyLimitParam buyLimitParams) {
        this.buyLimitParams = buyLimitParams;
    }

    public boolean getIsOpenMemberLevelDiscount() {
        return isOpenMemberLevelDiscount;
    }

    public void setIsOpenMemberLevelDiscount(boolean isOpenMemberLevelDiscount) {
        this.isOpenMemberLevelDiscount = isOpenMemberLevelDiscount;
    }

    public List<MallCardDiscountObj> getPaidMemberCardDiscount() {
        return paidMemberCardDiscount;
    }

    public void setPaidMemberCardDiscount(List<MallCardDiscountObj> paidMemberCardDiscount) {
        this.paidMemberCardDiscount = paidMemberCardDiscount;
    }

    public List<MallCardDiscountObj> getMallCardDiscount() {
        return mallCardDiscount;
    }

    public void setMallCardDiscount(List<MallCardDiscountObj> mallCardDiscount) {
        this.mallCardDiscount = mallCardDiscount;
    }

    public Boolean getAllowShare() {
        return allowShare;
    }

    public void setAllowShare(Boolean allowShare) {
        this.allowShare = allowShare;
    }

    public Boolean getEnableShareProfit() {
        return enableShareProfit;
    }

    public void setEnableShareProfit(Boolean enableShareProfit) {
        this.enableShareProfit = enableShareProfit;
    }

    public Boolean getIsUseScope() {
        return isUseScope;
    }

    public void setIsUseScope(Boolean isUseScope) {
        this.isUseScope = isUseScope;
    }

    public Boolean getIsOpenScope() {
        return isOpenScope;
    }

    public void setIsOpenScope(Boolean isOpenScope) {
        this.isOpenScope = isOpenScope;
    }

    public List<Long> getCouponRuleIdList() {
        return couponRuleIdList;
    }

    public void setCouponRuleIdList(List<Long> couponRuleIdList) {
        this.couponRuleIdList = couponRuleIdList;
    }

    public List<TuanCoupon> getTuanCoupons() {
        return tuanCoupons;
    }

    public void setTuanCoupons(List<TuanCoupon> tuanCoupons) {
        this.tuanCoupons = tuanCoupons;
    }

    public int getScopeType() {
        return scopeType;
    }

    public void setScopeType(int scopeType) {
        this.scopeType = scopeType;
    }

    public List<Long> getShopIdList() {
        return shopIdList;
    }

    public void setShopIdList(List<Long> shopIdList) {
        this.shopIdList = shopIdList;
    }

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }
}