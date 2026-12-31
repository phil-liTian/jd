package com.jd.mallcoo.custom.pojo.mongo.custom.tianhuan.nationalCoupon;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.math.BigDecimal;
import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2025-07-28
 */
@Document(collection = "THNationalActivity")
public class NationalActivity extends BaseMallIdEntity {

    /**
     * 券名称
     */
    @Field("Name")
    private  String name;
    /**
     * 券批次 ID
     */
    @Field("ThirdId")
    private  String thirdId;
    /**
     * 库存
     */
    @Field("StockCount")
    private  long  stockCount;
    /**
     * 可用库存
     */
    @Field("UsableCount")
    private  long  usableCount;
    /**
     * 缩略图
     */
    @Field("Thumbnail")
    private String thumbnail;
    /**
     * 图片
     */
    @Field("Pictures")
    private List<String> pictures;

    /**
     * 前端是否显示
     */
    @Field("IsShow")
    private  boolean hasShow;

    /**
     * 卡等级ID集合
     */
    @Field("CardTypeIds")
    private List<Long> cardTypeIds;

    /**
     * 卡等级名称（以,隔开）
     */
    @Field("CardTypeNames")
    private String cardTypeNames;
    /**
     * bi标签集合
     */
    @Field("BITag")
    private List<String> biTag;

    /**
     * 限购规则
     */
    @Field("ExchangeLimit")
    private ExchangeLimit exchangeLimit;

    /**
     * 支付方式
     *
     */
    @Field("PaymentMethod")
    private  int paymentMethod;
    /**
     * 最低兑换值
     */
    @Field("Bonus")
    private long bonus;
    /**
     * 说明
     */
    @Field("Info")
    private  String info;
    /**
     * 权重
     */
    @Field("Rank")
    private  long rank;
    /**
     * 状态
     */
    @Field("Status")
    private  int status;

    /**
     * 简介
     */
    @Field("Blurb")
    private  String blurb;
    /**
     * 优惠金额
     */
    @Field("DiscountAmount")
    private BigDecimal discountAmount;
    /**
     * 是否有勋章
     */
    @Field("HasMedal")
    private boolean hasMedal;

    /**
     * 勋章ID
     */
    @Field("MedalId")
    private Long medalId;
    /**
     * 勋章ID
     */
    @Field("MedalUrl")
    private String medalUrl;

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

    public boolean isHasMedal() {
        return hasMedal;
    }

    public void setHasMedal(boolean hasMedal) {
        this.hasMedal = hasMedal;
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

    public long getStockCount() {
        return stockCount;
    }

    public void setStockCount(long stockCount) {
        this.stockCount = stockCount;
    }

    public long getUsableCount() {
        return usableCount;
    }

    public void setUsableCount(long usableCount) {
        this.usableCount = usableCount;
    }

    public String getThumbnail() {
        return thumbnail;
    }

    public void setThumbnail(String thumbnail) {
        this.thumbnail = thumbnail;
    }

    public List<String> getPictures() {
        return pictures;
    }

    public void setPictures(List<String> pictures) {
        this.pictures = pictures;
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

    public String getCardTypeNames() {
        return cardTypeNames;
    }

    public void setCardTypeNames(String cardTypeNames) {
        this.cardTypeNames = cardTypeNames;
    }

    public List<String> getBiTag() {
        return biTag;
    }

    public void setBiTag(List<String> biTag) {
        this.biTag = biTag;
    }

    public ExchangeLimit getExchangeLimit() {
        return exchangeLimit;
    }

    public void setExchangeLimit(ExchangeLimit exchangeLimit) {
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

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }
}
