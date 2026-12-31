package com.jd.mallcoo.custom.core.client.gift.dto;


import com.fasterxml.jackson.annotation.JsonFormat;

import java.time.LocalDateTime;
import java.util.List;

public class GetGiftInfosByGiftInfoIdLstResponse {
    private Long id;
    private String n;
    private String p;
    private Double b;
    private Long sc;
    private Long ec;
    private Long rc;
    private Long mcc;
    private Boolean iht;
    private String tn;
    private Long OrderRank;
    private Long GiftCategoryID;
    private Integer CurrencyType;
    private Double CurrencyValue;

    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime OnlineTime;
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime OfflineTime;
    private Boolean IsNeedCard;
    private Double MPPrice;
    private Boolean IsMPGiftUseNow;
    private Boolean IsAdvancedRestriction;
    private Integer AdvancedRestriction;
    private List<Object> MallCardTypeList;
    private Double MarketPrice;
    private Integer PayType;
    private Double PayMoney;
    private Integer CouponType;
    private Boolean IsNotShowSellStock;
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime ExchangeStartTime;
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime ExchangeEndTime;
    private Boolean IsOpenDiscount;
    private Double DiscountBonus;
    private Double DiscountPayMoney;
    private Boolean IsVipPrice;
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime CurrentTime;
    private Boolean IsAboutBegin;
    private String Remark;
    private Integer Status;


    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public String getN() {
        return n;
    }

    public void setN(String n) {
        this.n = n;
    }

    public String getP() {
        return p;
    }

    public void setP(String p) {
        this.p = p;
    }

    public Double getB() {
        return b;
    }

    public void setB(Double b) {
        this.b = b;
    }

    public Long getSc() {
        return sc;
    }

    public void setSc(Long sc) {
        this.sc = sc;
    }

    public Long getEc() {
        return ec;
    }

    public void setEc(Long ec) {
        this.ec = ec;
    }

    public Long getRc() {
        return rc;
    }

    public void setRc(Long rc) {
        this.rc = rc;
    }

    public Long getMcc() {
        return mcc;
    }

    public void setMcc(Long mcc) {
        this.mcc = mcc;
    }

    public Boolean getIht() {
        return iht;
    }

    public void setIht(Boolean iht) {
        this.iht = iht;
    }

    public String getTn() {
        return tn;
    }

    public void setTn(String tn) {
        this.tn = tn;
    }

    public Long getOrderRank() {
        return OrderRank;
    }

    public void setOrderRank(Long orderRank) {
        OrderRank = orderRank;
    }

    public Long getGiftCategoryID() {
        return GiftCategoryID;
    }

    public void setGiftCategoryID(Long giftCategoryID) {
        GiftCategoryID = giftCategoryID;
    }

    public Integer getCurrencyType() {
        return CurrencyType;
    }

    public void setCurrencyType(Integer currencyType) {
        CurrencyType = currencyType;
    }

    public Double getCurrencyValue() {
        return CurrencyValue;
    }

    public void setCurrencyValue(Double currencyValue) {
        CurrencyValue = currencyValue;
    }

    public LocalDateTime getOnlineTime() {
        return OnlineTime;
    }

    public void setOnlineTime(LocalDateTime onlineTime) {
        OnlineTime = onlineTime;
    }

    public LocalDateTime getOfflineTime() {
        return OfflineTime;
    }

    public void setOfflineTime(LocalDateTime offlineTime) {
        OfflineTime = offlineTime;
    }

    public Boolean getNeedCard() {
        return IsNeedCard;
    }

    public void setNeedCard(Boolean needCard) {
        IsNeedCard = needCard;
    }

    public Double getMPPrice() {
        return MPPrice;
    }

    public void setMPPrice(Double MPPrice) {
        this.MPPrice = MPPrice;
    }

    public Boolean getMPGiftUseNow() {
        return IsMPGiftUseNow;
    }

    public void setMPGiftUseNow(Boolean MPGiftUseNow) {
        IsMPGiftUseNow = MPGiftUseNow;
    }

    public Boolean getIsAdvancedRestriction() {
        return IsAdvancedRestriction;
    }

    public void setAdvancedRestriction(Integer advancedRestriction) {
        AdvancedRestriction = advancedRestriction;
    }

    public List<Object> getMallCardTypeList() {
        return MallCardTypeList;
    }

    public void setMallCardTypeList(List<Object> mallCardTypeList) {
        MallCardTypeList = mallCardTypeList;
    }

    public Double getMarketPrice() {
        return MarketPrice;
    }

    public void setMarketPrice(Double marketPrice) {
        MarketPrice = marketPrice;
    }

    public Integer getPayType() {
        return PayType;
    }

    public void setPayType(Integer payType) {
        PayType = payType;
    }

    public Double getPayMoney() {
        return PayMoney;
    }

    public void setPayMoney(Double payMoney) {
        PayMoney = payMoney;
    }

    public Integer getCouponType() {
        return CouponType;
    }

    public void setCouponType(Integer couponType) {
        CouponType = couponType;
    }

    public Boolean getNotShowSellStock() {
        return IsNotShowSellStock;
    }

    public void setNotShowSellStock(Boolean notShowSellStock) {
        IsNotShowSellStock = notShowSellStock;
    }

    public LocalDateTime getExchangeStartTime() {
        return ExchangeStartTime;
    }

    public void setExchangeStartTime(LocalDateTime exchangeStartTime) {
        ExchangeStartTime = exchangeStartTime;
    }

    public LocalDateTime getExchangeEndTime() {
        return ExchangeEndTime;
    }

    public void setExchangeEndTime(LocalDateTime exchangeEndTime) {
        ExchangeEndTime = exchangeEndTime;
    }

    public Boolean getOpenDiscount() {
        return IsOpenDiscount;
    }

    public void setOpenDiscount(Boolean openDiscount) {
        IsOpenDiscount = openDiscount;
    }

    public Double getDiscountBonus() {
        return DiscountBonus;
    }

    public void setDiscountBonus(Double discountBonus) {
        DiscountBonus = discountBonus;
    }

    public Double getDiscountPayMoney() {
        return DiscountPayMoney;
    }

    public void setDiscountPayMoney(Double discountPayMoney) {
        DiscountPayMoney = discountPayMoney;
    }

    public Boolean getVipPrice() {
        return IsVipPrice;
    }

    public void setVipPrice(Boolean vipPrice) {
        IsVipPrice = vipPrice;
    }

    public LocalDateTime getCurrentTime() {
        return CurrentTime;
    }

    public void setCurrentTime(LocalDateTime currentTime) {
        CurrentTime = currentTime;
    }

    public Boolean getAboutBegin() {
        return IsAboutBegin;
    }

    public void setAboutBegin(Boolean aboutBegin) {
        IsAboutBegin = aboutBegin;
    }

    public String getRemark() {
        return Remark;
    }

    public void setRemark(String remark) {
        Remark = remark;
    }

    public Integer getStatus() {
        return Status;
    }

    public void setStatus(Integer status) {
        Status = status;
    }

    public void setIsAdvancedRestriction(Boolean advancedRestriction) {
        IsAdvancedRestriction = advancedRestriction;
    }

    /**
     * 状态
     * -1:删除
     * 0：禁用或冻结
     * 1：正常
     * -2：过期
     * -3：未开始
     * -4：已结束
     */
    public Integer realStatus() {
        if (Status == 1) {
            if (ExchangeStartTime != null && LocalDateTime.now().isBefore(ExchangeStartTime)) {
                return -3;
            }
            if (ExchangeEndTime != null && LocalDateTime.now().isAfter(ExchangeEndTime)) {
                return -4;
            }

            return Status;

        } else {
            return Status;
        }
    }
}