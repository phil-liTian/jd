package com.jd.mallcoo.custom.mp.contract.dto.tianhuan.nationalCoupon;

import com.fasterxml.jackson.annotation.JsonProperty;
import org.springframework.util.CollectionUtils;

import java.math.BigDecimal;
import java.util.ArrayList;
import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2025-08-14
 */
public class ActivityDto extends BaseActivityDto{
    /**
     * 券批次 ID
     */
    @JsonProperty("ThirdId")
    private  String thirdId;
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
     * 说明
     */
    @JsonProperty("Info")
    private  String info;
    /**
     * BI标签限制
     */
    @JsonProperty("IsBITagLimit")
    private boolean hasBITagLimit;

    /**
     * 兑换限制
     */
    @JsonProperty("IsExchangeLimit")
    private  boolean hasExchangeLimit;
    /**
     * 卡等级限制
     */
    @JsonProperty("IsCardTypeLimit")
    private  boolean hasCardTypeLimit;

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
    /**
     * 优惠金额
     */
    @JsonProperty("DiscountAmount")
    private BigDecimal discountAmount;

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

    public String getThirdId() {
        return thirdId;
    }

    public void setThirdId(String thirdId) {
        this.thirdId = thirdId;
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
        return biTag==null?new ArrayList<>():biTag;
    }

    public void setBiTag(List<String> biTag) {
        this.biTag = biTag;
    }

    public ExchangeLimitDto getExchangeLimit() {
        return exchangeLimit==null?new ExchangeLimitDto():exchangeLimit;
    }

    public void setExchangeLimit(ExchangeLimitDto exchangeLimit) {
        this.exchangeLimit = exchangeLimit;
    }
    public String getInfo() {
        return info;
    }

    public void setInfo(String info) {
        this.info = info;
    }
    public boolean isHasBITagLimit() {
        return !CollectionUtils.isEmpty(this.biTag);
    }

    //public void setHasBITagLimit(boolean hasBITagLimit) {
    //    this.hasBITagLimit = hasBITagLimit;
    //}

    public boolean isHasExchangeLimit() {
        return exchangeLimit!=null;
    }

    //public void setHasExchangeLimit(boolean hasExchangeLimit) {
    //    this.hasExchangeLimit = hasExchangeLimit;
    //}

    public boolean isHasCardTypeLimit() {
        return !CollectionUtils.isEmpty(this.cardTypeIds);
    }

    //public void setHasCardTypeLimit(boolean hasCardTypeLimit) {
    //    this.hasCardTypeLimit = hasCardTypeLimit;
    //}
}
