package com.jd.mallcoo.custom.pojo.mongo.custom.jinguanghua;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.ShopInfoV2;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;

/**
 * 金光华 - 储值卡
 */
@Document(collection = "JGHStoredValueCard")
public class JGHStoredValueCard extends BaseMallIdEntity {

    /**
     * 储值卡活动编码
     */
    @Field(value = "CardActivityNo")
    private String cardActivityNo;

    /**
     * 卡名称
     */
    @Field(value = "CardName")
    private String cardName;

    /**
     * 储值卡面额(元）
     */
    @Field(value = "DisplayAmount")
    private BigDecimal displayAmount;

    /**
     * 储值卡售价(元）
     */
    @Field(value = "SalesAmount")
    private BigDecimal salesAmount;

    /**
     * 市场价
     */
    @Field(value = "MarketPrice")
    private BigDecimal marketPrice;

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
     * 卡购买有效期
     */
    @Field(value = "StartTime")
    private LocalDateTime startTime;
    /**
     * 卡购买有效期
     */
    @Field(value = "EndTime")
    private LocalDateTime endTime;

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
     * 所属分类 CID
     */
    @Field(value = "CID")
    private String cID;

    /**
     * 卡样图片地址
     */
    @Field(value = "CardImage")
    private String cardImage;

    /**
     * 卡详情说明
     */
    @Field(value = "CardDetail")
    private String cardDetail;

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
     * 储值卡类型
     * 0: 现金购买
     * 1: 积分购买
     */
    @Field(value = "CardType")
    private int cardType;

    /**
     * 适用商户
     */
    @Field(value = "ShopInfoList")
    private List<ShopInfoV2> shopInfoList;

    /**
     * 版本号
     */
    @Field(value = "Version")
    private Integer version;


    /**
     * 会员优惠价
     */
    @Field(value = "HasForVIP")
    private boolean hasForVIP;
    /**
     * 不同会员卡级配置售价
     */
    @Field(value = "CardLevelAmountList")
    private List<CardLevelAmount> cardLevelAmountList;

    public List<CardLevelAmount> getCardLevelAmountList() {
        return cardLevelAmountList;
    }

    public void setCardLevelAmountList(List<CardLevelAmount> cardLevelAmountList) {
        this.cardLevelAmountList = cardLevelAmountList;
    }

    public boolean isHasForVIP() {
        return hasForVIP;
    }

    public void setHasForVIP(boolean hasForVIP) {
        this.hasForVIP = hasForVIP;
    }

    public Integer getVersion() {
        return version;
    }

    public void setVersion(Integer version) {
        this.version = version;
    }

//    /**
//     * 适用商户ID
//     */
//    @Field(value = "ShopIDs")
//    private List<Long> shopIDs;
//    /**
//     * 适用商户Code
//     */
//    @Field(value = "ShopCodes")
//    private List<String> shopCodes;

    public String getCardActivityNo() {
        return cardActivityNo;
    }

    public void setCardActivityNo(String cardActivityNo) {
        this.cardActivityNo = cardActivityNo;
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

    public BigDecimal getSalesAmount() {
        return salesAmount;
    }

    public void setSalesAmount(BigDecimal salesAmount) {
        this.salesAmount = salesAmount;
    }

    public BigDecimal getMarketPrice() {
        return marketPrice;
    }

    public void setMarketPrice(BigDecimal marketPrice) {
        this.marketPrice = marketPrice;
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

    public String getcID() {
        return cID;
    }

    public void setcID(String cID) {
        this.cID = cID;
    }

    public String getCardImage() {
        return cardImage;
    }

    public void setCardImage(String cardImage) {
        this.cardImage = cardImage;
    }

    public String getCardDetail() {
        return cardDetail;
    }

    public void setCardDetail(String cardDetail) {
        this.cardDetail = cardDetail;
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

    public int getCardType() {
        return cardType;
    }

    public void setCardType(int cardType) {
        this.cardType = cardType;
    }

    public List<ShopInfoV2> getShopInfoList() {
        return shopInfoList;
    }

    public void setShopInfoList(List<ShopInfoV2> shopInfoList) {
        this.shopInfoList = shopInfoList;
    }
//
//    public List<Long> getShopIDs() {
//        return shopIDs;
//    }
//
//    public void setShopIDs(List<Long> shopIDs) {
//        this.shopIDs = shopIDs;
//    }
//
//    public List<String> getShopCodes() {
//        return shopCodes;
//    }
//
//    public void setShopCodes(List<String> shopCodes) {
//        this.shopCodes = shopCodes;
//    }
    
    /**
     * 不同卡级金额
     */
    public static class CardLevelAmount
    {
        //摘要:
        //     会员卡名称
        @Field(value = "Title")
        private String title;
        @Field(value = "CardCode")
        private String cardCode;
        @Field(value = "CardID")
        private long cardID;
        @Field(value = "CardLevel")
        private long cardLevel;
        @Field(value = "Amount")
        private BigDecimal amount;

        public String getCardCode() {
            return cardCode;
        }

        public void setCardCode(String cardCode) {
            this.cardCode = cardCode;
        }

        public long getCardLevel() {
            return cardLevel;
        }

        public void setCardLevel(long cardLevel) {
            this.cardLevel = cardLevel;
        }

        public String getTitle() {
            return title;
        }

        public void setTitle(String title) {
            this.title = title;
        }

        public long getCardID() {
            return cardID;
        }

        public void setCardID(long cardID) {
            this.cardID = cardID;
        }

        public BigDecimal getAmount() {
            return amount;
        }

        public void setAmount(BigDecimal amount) {
            this.amount = amount;
        }
    }
}
