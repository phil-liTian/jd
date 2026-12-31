package com.jd.mallcoo.tuan.pojo.mongo;

import com.jd.mallcoo.tuan.pojo.mongo.base.NoIncBaseEntity;
import com.jd.mallcoo.tuan.pojo.mongo.model.BuyLimitExtend;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;

/**
 * 团购订单扩展表
 */
@Document(collection = "OrderExtend")
public class OrderExtend extends NoIncBaseEntity {


    /**
     * 买家留言
     */
    @Field("BuyerMessage")
    private String buyerMessage;

    /**
     * 支付单ID
     */
    @Field("PayOrderId")
    private String payOrderId;

    /**
     * 营销活动订单号
     */
    @Field("MarketingOrderId")
    private long marketingOrderId;

    /**
     * 营销活动Id，注意这边的差异，在marketing那边activityRule表示规则Id而非活动Id
     */
    @Field("ActivityRuleIds")
    private List<Long> activityRuleIds;

    /**
     * 限购扩展字段
     */
    @Field("BuyLimitExtend")
    private BuyLimitExtend buyLimitExtend;

    /**
     * 会员优惠价格
     */
    @Field("MemberDiscountPrice")
    private BigDecimal memberDiscountPrice;

    /**
     * 付费会员优惠价格
     */
    @Field("PaidMemberDiscountPrice")
    private BigDecimal paidMemberDiscountPrice;

    /**
     * 是否支持分账
     */
    @Field("EnableShareProfit")
    private boolean enableShareProfit;

    /**
     * 团购自动分账开始时间
     */
    @Field("AutoShareHours")
    private int autoShareHours;

    /**
     * 分账状态
     */
    @Field("ShareStatus")
    private Integer shareStatus;

    /**
     * 资金冻结状态
     */
    @Field("FreezeStatus")
    private Integer freezeStatus;

    /**
     * 团购完结分账单号
     */
    @Field("TuanFinishShareOrderId")
    private String tuanFinishShareOrderId;

    /**
     * 支付中心完结分账单号
     */
    @Field("PayFinishShareOrderId")
    private String payFinishShareOrderId;

    /**
     * 完结分账时间
     */
    @Field("FinishShareTime")
    private LocalDateTime finishShareTime;

    public String getBuyerMessage() {
        return buyerMessage;
    }

    public void setBuyerMessage(String buyerMessage) {
        this.buyerMessage = buyerMessage;
    }

    public String getPayOrderId() {
        return payOrderId;
    }

    public void setPayOrderId(String payOrderId) {
        this.payOrderId = payOrderId;
    }

    public long getMarketingOrderId() {
        return marketingOrderId;
    }

    public void setMarketingOrderId(long marketingOrderId) {
        this.marketingOrderId = marketingOrderId;
    }

    public List<Long> getActivityRuleIds() {
        return activityRuleIds;
    }

    public void setActivityRuleIds(List<Long> activityRuleIds) {
        this.activityRuleIds = activityRuleIds;
    }

    public BuyLimitExtend getBuyLimitExtend() {
        return buyLimitExtend;
    }

    public void setBuyLimitExtend(BuyLimitExtend buyLimitExtend) {
        this.buyLimitExtend = buyLimitExtend;
    }

    public BigDecimal getMemberDiscountPrice() {
        return memberDiscountPrice;
    }

    public void setMemberDiscountPrice(BigDecimal memberDiscountPrice) {
        this.memberDiscountPrice = memberDiscountPrice;
    }

    public BigDecimal getPaidMemberDiscountPrice() {
        return paidMemberDiscountPrice;
    }

    public void setPaidMemberDiscountPrice(BigDecimal paidMemberDiscountPrice) {
        this.paidMemberDiscountPrice = paidMemberDiscountPrice;
    }

    public boolean getEnableShareProfit() {
        return enableShareProfit;
    }

    public void setEnableShareProfit(boolean enableShareProfit) {
        this.enableShareProfit = enableShareProfit;
    }

    public int getAutoShareHours() {
        return autoShareHours;
    }

    public void setAutoShareHours(int autoShareHours) {
        this.autoShareHours = autoShareHours;
    }

    public Integer getShareStatus() {
        return shareStatus;
    }

    public void setShareStatus(Integer shareStatus) {
        this.shareStatus = shareStatus;
    }

    public Integer getFreezeStatus() {
        return freezeStatus;
    }

    public void setFreezeStatus(Integer freezeStatus) {
        this.freezeStatus = freezeStatus;
    }

    public String getTuanFinishShareOrderId() {
        return tuanFinishShareOrderId;
    }

    public void setTuanFinishShareOrderId(String tuanFinishShareOrderId) {
        this.tuanFinishShareOrderId = tuanFinishShareOrderId;
    }

    public String getPayFinishShareOrderId() {
        return payFinishShareOrderId;
    }

    public void setPayFinishShareOrderId(String payFinishShareOrderId) {
        this.payFinishShareOrderId = payFinishShareOrderId;
    }

    public LocalDateTime getFinishShareTime() {
        return finishShareTime;
    }

    public void setFinishShareTime(LocalDateTime finishShareTime) {
        this.finishShareTime = finishShareTime;
    }
}