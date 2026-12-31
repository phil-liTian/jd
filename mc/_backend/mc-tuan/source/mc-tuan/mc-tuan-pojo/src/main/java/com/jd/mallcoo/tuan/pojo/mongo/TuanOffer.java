package com.jd.mallcoo.tuan.pojo.mongo;

import com.jd.mallcoo.tuan.common.enums.BizStatusEnum;
import com.jd.mallcoo.tuan.common.enums.ShelfStatusType;
import com.jd.mallcoo.tuan.pojo.mongo.base.IncBaseEntity;
import com.jd.mallcoo.tuan.pojo.mongo.model.*;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;
import java.util.Map;

/**
 * 团购
 */
@Document(collection = "TuanOffer")
public class TuanOffer extends IncBaseEntity {

    @Field("MallId")
    private long mallId;

    /**
     * 名称
     */
    @Field("Name")
    private String name;

    /**
     * 类型
     */
    @Field("Type")
    private Integer type;

    /**
     * 分类Id
     */
    @Field("CategoryId")
    private long categoryId;

    /**
     * 限购
     */
    @Field("BuyLimit")
    private int buyLimit;

    /**
     * 起购数量
     */
    @Field("BuyMinLimit")
    private int buyMinLimit;

    /**
     * 是否不在列表展示
     */
    @Field("IsNotShow")
    private boolean isNotShow;

    /**
     * 市场价
     */
    @Field("MarketPrice")
    private BigDecimal marketPrice;

    /**
     * 买家留言是否必填
     */
    @Field("BuyerMessageRequired")
    private boolean buyerMessageRequired;

    /**
     * 买家留言显示标题
     */
    @Field("BuyerMessageTitle")
    private String buyerMessageTitle;

    /**
     * 买家留言提示文案
     */
    @Field("BuyerMessageTip")
    private String buyerMessageTip;

    /**
     * 团购价
     */
    @Field("Price")
    private BigDecimal price;

    /**
     * 可退款
     */
    @Field("CanRefund")
    private boolean canRefund;

    /**
     * 券过期自动退款
     */
    @Field("ExpireAutoRefund")
    private boolean expireAutoRefund;

    /**
     * 需要退款审核
     */
    @Field("NeedRefundAudit")
    private Boolean needRefundAudit;

    /**
     * 库存
     */
    @Field("Stock")
    private int stock;

    /**
     * 有效开始时间
     */
    @Field("BeginTime")
    private LocalDateTime beginTime;

    /**
     * 有效结束时间
     */
    @Field("EndTime")
    private LocalDateTime endTime;

    /**
     * 大图 （关联Mc.Mall.Entity.Photo的ID）
     */
    @Field("BigPhotoID")
    private long bigPhotoId;

    /**
     * 大图
     */
    @Field("BigImage")
    private String bigImage;

    /**
     * 小图（关联Mc.Mall.Entity.Photo的ID）
     */
    @Field("SmallPhotoID")
    private long smallPhotoId;

    /**
     * 小图
     */
    @Field("SmallImage")
    private String smallImage;

    /**
     * 展示开始时间
     */
    @Field("ShowBeginTime")
    private LocalDateTime showBeginTime;

    /**
     * 展示结束时间
     */
    @Field("ShowEndTime")
    private LocalDateTime showEndTime;

    /**
     * 预设购买人数
     */
    @Field("PreSaled")
    private int preSaled;

    /**
     * 实际购买人数
     */
    @Field("Saled")
    private int saled;

    /**
     * 排序权重
     */
    @Field("Weight")
    private int weight;

    /**
     * 特殊状态
     */
    @Field("Remarks")
    private List<Remark> remarks;

    /**
     * 状态
     */
    @Field("Status")
    private Integer status;

    /**
     * 上下架状态[1|上架，0|下架]
     */
    @Field("ShelfStatus")
    private Integer shelfStatus;

    /**
     * 记录创建人ID
     */
    @Field("CreateID")
    private long createId;

    /**
     * 修改人ID
     */
    @Field("UpdateID")
    private long updateId;

    /**
     * 版本号
     */
    @Field("Version")
    private int version;

    /**
     * 需要会员卡才可购买
     */
    @Field("NeedMallCard")
    private boolean needMallCard;

    /**
     * 付费会员专享
     */
    @Field("PaidMembersOnly")
    private boolean paidMembersOnly;

    /**
     * 仅支持平安付
     */
    @Field("AllowPaPayOnly")
    private boolean allowPaPayOnly;

    /**
     * 会员卡类型集合
     */
    @Field("MallCardTypes")
    private List<MallCardTypeObj> mallCardTypes;

    /**
     * 是否隐藏预设购买人数
     */
    @Field("IsHidePresetBuy")
    private boolean isHidePresetBuy;

    /**
     * 是否允许人数未满到期成团
     */
    @Field("IsFormedAtMaturity")
    private boolean isFormedAtMaturity;

    /**
     * 成团人数
     */
    @Field("GroupPeopleNumber")
    private int groupPeopleNumber;

    /**
     * 拼团有效期,以分钟计数
     */
    @Field("GroupExpire")
    private long groupExpire;

    /**
     * 拼团价
     */
    @Field("GroupPrice")
    private BigDecimal groupPrice;

    /**
     * 拼主价
     */
    @Field("GroupMasterPrice")
    private BigDecimal groupMasterPrice;

    /**
     * 是否支持积分抵扣
     */
    @Field("IsAllowScoreDeduct")
    private boolean isAllowScoreDeduct;

    /**
     * 最高抵扣金额
     */
    @Field("MaxDeductAmount")
    private BigDecimal maxDeductAmount;

    /**
     * 最高抵扣积分
     */
    @Field("MaxDeductScore")
    private long maxDeductScore;

    /**
     * 最小抵现积分
     */
    @Field("MinDeductScore")
    private long minDeductScore;

    /**
     * 最小可抵扣金额(以分为单位)
     */
    @Field("MinDeductAmount")
    private long minDeductAmount;

    /**
     * 付费会员等级集合
     */
    @Field("PaidMemberCardLevels")
    private List<MallCardTypeObj> paidMemberCardLevels;

    /**
     * 是否支持动态抵扣积分
     */
    @Field("IsAllowDynamicDeduct")
    private Boolean isAllowDynamicDeduct;

    /**
     * 团购价需支付金额
     */
    @Field("TuanPayAmount")
    private BigDecimal tuanPayAmount;

    /**
     * 拼团价需支付金额
     */
    @Field("GroupPayAmount")
    private BigDecimal groupPayAmount;

    /**
     * 拼主价需支付金额
     */
    @Field("GroupMasterPayAmount")
    private BigDecimal groupMasterPayAmount;

    /**
     * 团购价需支付积分
     */
    @Field("TuanPayScore")
    private long tuanPayScore;

    /**
     * 拼团价需支付积分
     */
    @Field("GroupPayScore")
    private long groupPayScore;

    /**
     * 拼主价需支付积分
     */
    @Field("GroupMasterPayScore")
    private long groupMasterPayScore;

    /**
     * 限购参数
     */
    @Field("BuyLimitParams")
    private BuyLimitParam buyLimitParams;

    /**
     * 是否开启会员优惠
     */
    @Field("IsOpenMemberLevelDiscount")
    private boolean isOpenMemberLevelDiscount;

    /**
     * 付费会员优惠
     */
    @Field("PaidMemberCardDiscount")
    private List<MallCardDiscountObj> paidMemberCardDiscount;

    /**
     * 会员优惠
     */
    @Field("MallCardDiscount")
    private List<MallCardDiscountObj> mallCardDiscount;

    /**
     * 是否支持用户转发和分享朋友圈
     */
    @Field("AllowShare")
    private Boolean allowShare;

    /**
     * 是否支持分账
     */
    @Field("EnableShareProfit")
    private Boolean enableShareProfit;

    /**
     * 是否使用适用范围
     */
    @Field("IsUseScope")
    private Boolean isUseScope = true;

    /**
     * 适用范围
     */
    @Field("IsOpenScope")
    private Boolean isOpenScope = true;

    /**
     * 券规则集合
     */
    @Field("CouponRuleIdList")
    private List<Long> couponRuleIdList;

    /**
     * 券对应商场or商家核销
     */
    @Field("TuanCoupons")
    private List<TuanCoupon> tuanCoupons;

    /**
     * 范围类型【1、全场通用；2、适合商户】
     */
    @Field("ScopeType")
    private int scopeType;

    /**
     * 商户集合
     */
    @Field("ShopIDList")
    private List<Long> shopIdList;

    @Field("Extended")
    private Map<String, Object> extended;

    public Map<String, Object> getExtended() {
        return extended;
    }

    public void setExtended(Map<String, Object> extended) {
        this.extended = extended;
    }

    public TuanOffer() {
        this.beginTime = LocalDateTime.now();
        this.endTime = LocalDateTime.now().plusMonths(1);
        this.showBeginTime = LocalDateTime.now();
        this.showEndTime = LocalDateTime.now().plusMonths(1);
        this.status = BizStatusEnum.NORMAL.getCode();
        this.shelfStatus = ShelfStatusType.ShelfOff.getCode();
        this.buyMinLimit = 1;
        this.isUseScope = true;
        this.isOpenScope = true;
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

    public long getCreateId() {
        return createId;
    }

    public void setCreateId(long createId) {
        this.createId = createId;
    }

    public long getUpdateId() {
        return updateId;
    }

    public void setUpdateId(long updateId) {
        this.updateId = updateId;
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
}