package com.jd.mallcoo.custom.pojo.mongo.custom.tianhuan;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * 礼品
 */
@Document(collection = "THGift")
public class THGift extends BaseMallIdEntity {

    /**
     * 类型名称
     */
    @Field("TypeId")
    private Long typeId;
    /**
     * 礼品id
     */
    @Field("GiftId")
    private Long giftId;
    /**
     * 礼品图片
     */
    @Field("GiftImg")
    private List<String> giftImg;

    @Field("GiftPhoto")
    private String giftPhoto;
    /**
     * 礼品名称
     */
    @Field("GiftName")
    private String giftName;

    /**
     * 积分
     */
    @Field("PayBonus")
    private Long payBonus;
    /**
     * 市场价
     */
    @Field("MarketPrice")
    private Double marketPrice;
    /**
     * 单价
     */
    @Field("PayMoney")
    private Double payMoney;
    /**
     * 支付方式
     */
    @Field("PayType")
    private Integer payType;

    @Field("TypeName")
    private String typeName;

    @Field("OrderRank")
    private Long orderRank;

    /**
     * 状态
     * -1:删除
     * 0：禁用或冻结
     * 1：正常
     * -2：过期
     * -3：未开始
     * -4：已结束
     */
    @Field("Status")
    private Integer status;

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }


    public Long getTypeId() {
        return typeId;
    }

    public void setTypeId(Long typeId) {
        this.typeId = typeId;
    }

    public Long getOrderRank() {
        return orderRank;
    }

    public void setOrderRank(Long orderRank) {
        this.orderRank = orderRank;
    }

    public String getGiftPhoto() {
        return giftPhoto;
    }

    public void setGiftPhoto(String giftPhoto) {
        this.giftPhoto = giftPhoto;
    }

    public String getTypeName() {
        return typeName;
    }

    public void setTypeName(String typeName) {
        this.typeName = typeName;
    }

    public Long getGiftId() {
        return giftId;
    }

    public void setGiftId(Long giftId) {
        this.giftId = giftId;
    }

    public List<String> getGiftImg() {
        return giftImg;
    }

    public void setGiftImg(List<String> giftImg) {
        this.giftImg = giftImg;
    }

    public String getGiftName() {
        return giftName;
    }

    public void setGiftName(String giftName) {
        this.giftName = giftName;
    }

    public Long getPayBonus() {
        return payBonus;
    }

    public void setPayBonus(Long payBonus) {
        this.payBonus = payBonus;
    }

    public Double getMarketPrice() {
        return marketPrice;
    }

    public void setMarketPrice(Double marketPrice) {
        this.marketPrice = marketPrice;
    }

    public Double getPayMoney() {
        return payMoney;
    }

    public void setPayMoney(Double payMoney) {
        this.payMoney = payMoney;
    }

    public Integer getPayType() {
        return payType;
    }

    public void setPayType(Integer payType) {
        this.payType = payType;
    }
}
