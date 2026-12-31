package com.jd.mallcoo.custom.mp.contract.request.tianhuan.nationalCoupon;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseIdRequest;
import com.jd.mallcoo.custom.mp.contract.dto.tianhuan.nationalCoupon.ExchangeLimitDto;

import java.math.BigDecimal;
import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2025-08-05
 */
public class UpdateActivityRequest extends BaseIdRequest {

    /**
     * 券名称
     */
    @JsonProperty("Name")
    private  String name;
    /**
     * 券批次 ID
     */
    @JsonProperty("ThirdId")
    private  String thirdId;
    /**
     * 库存
     */
    @JsonProperty("StockCount")
    private  String  stockCount;
    /**
     * 缩略图
     */
    @JsonProperty("Thumbnail")
    private String thumbnail;
    /**
     * 图片
     */
    @JsonProperty("Pictures")
    private List<String> Pictures;

    /**
     * 前端是否显示
     */
    @JsonProperty("IsShow")
    private  boolean hasShow;

    /**
     * 卡等级ID集合
     */
    @JsonProperty("CardTypeIds")
    private List<Long> cardTypeIds;

    /**
     * bi标签集合
     */
    @JsonProperty("BITag")
    private List<String> biTag;

    /**
     * 限购规则
     */
    @JsonProperty("ExchangeLimit")
    private ExchangeLimitDto exchangeLimit;

    /**
     * 支付方式
     *
     */
    @JsonProperty("PaymentMethod")
    private  int paymentMethod;
    /**
     * 最低兑换值
     */
    @JsonProperty("Bonus")
    private long bonus;
    /**
     * 说明
     */
    @JsonProperty("Info")
    private  String info;
    /**
     * 权重
     */
    @JsonProperty("Rank")
    private  long rank;


    /**
     * 简介
     */
    @JsonProperty("Blurb")
    private  String blurb;
    /**
     * 优惠金额
     */
    @JsonProperty("DiscountAmount")
    private BigDecimal discountAmount;

    /**
     * 是否有勋章
     */
    @JsonProperty("HasMedal")
    private boolean hasMedal;

    /**
     * 勋章ID
     */
    @JsonProperty("MedalId")
    private Long medalId;


    /**
     * 勋章ID
     */
    @JsonProperty("MedalUrl")
    private String medalUrl;

    public boolean isHasMedal() {
        return hasMedal;
    }

    public void setHasMedal(boolean hasMedal) {
        this.hasMedal = hasMedal;
    }

    public Long getMedalId() {
        return medalId;
    }

    public void setMedalId(Long medalId) {
        this.medalId = medalId;
    }

    public String getMedalUrl() {
        return medalUrl;
    }

    public void setMedalUrl(String medalUrl) {
        this.medalUrl = medalUrl;
    }

    public BigDecimal getDiscountAmount() {
        return discountAmount;
    }

    public void setDiscountAmount(BigDecimal discountAmount) {
        this.discountAmount = discountAmount;
    }

    public String getBlurb() {
        return blurb;
    }

    public void setBlurb(String blurb) {
        this.blurb = blurb;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getThirdId() {
        return thirdId;
    }

    public void setThirdId(String thirdId) {
        this.thirdId = thirdId;
    }

    public String getStockCount() {
        return stockCount;
    }

    public void setStockCount(String stockCount) {
        this.stockCount = stockCount;
    }

    public String getThumbnail() {
        return thumbnail;
    }

    public void setThumbnail(String thumbnail) {
        this.thumbnail = thumbnail;
    }

    public List<String> getPictures() {
        return Pictures;
    }

    public void setPictures(List<String> pictures) {
        Pictures = pictures;
    }

    public boolean isHasShow() {
        return hasShow;
    }

    public void setHasShow(boolean hasShow) {
        this.hasShow = hasShow;
    }

    public List<Long> getCardTypeIds() {
        return cardTypeIds;
    }

    public void setCardTypeIds(List<Long> cardTypeIds) {
        this.cardTypeIds = cardTypeIds;
    }

    public List<String> getBiTag() {
        return biTag;
    }

    public void setBiTag(List<String> biTag) {
        this.biTag = biTag;
    }

    public ExchangeLimitDto getExchangeLimit() {
        return exchangeLimit;
    }

    public void setExchangeLimit(ExchangeLimitDto exchangeLimit) {
        this.exchangeLimit = exchangeLimit;
    }

    public int getPaymentMethod() {
        return paymentMethod;
    }

    public void setPaymentMethod(int paymentMethod) {
        this.paymentMethod = paymentMethod;
    }

    public long getBonus() {
        return bonus;
    }

    public void setBonus(long bonus) {
        this.bonus = bonus;
    }

    public String getInfo() {
        return info;
    }

    public void setInfo(String info) {
        this.info = info;
    }

    public long getRank() {
        return rank;
    }

    public void setRank(long rank) {
        this.rank = rank;
    }
}
