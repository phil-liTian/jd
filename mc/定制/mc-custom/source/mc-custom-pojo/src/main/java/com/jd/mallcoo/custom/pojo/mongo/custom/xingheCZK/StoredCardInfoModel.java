package com.jd.mallcoo.custom.pojo.mongo.custom.xingheCZK;

import org.springframework.data.mongodb.core.mapping.Field;

import java.io.Serializable;

public class StoredCardInfoModel implements Serializable {
    public StoredCardInfoModel() {
    }

    /**
     * 提货卡 ID
     */
    @Field(value = "CardActID")
    private long cardActID;

    /**
     * 提货卡活动编号
     */
    @Field(value = "CardActNo")
    private String cardActNo;

    /**
     * 提货卡名称
     */
    @Field(value = "CardActName")
    private String cardActName;

    /**
     * 数量
     */
    @Field(value = "Count")
    private Integer count;

    /**
     * 提货卡商品ID，星河关联唯一值
     */
    @Field(value = "CardProductID")
    private String cardProductID;

    /**
     * 提货卡商品Bin ID，星河关联唯一值
     */
    @Field(value = "ProductBinID")
    private String productBinID;

    /**
     * 提货卡 制卡成功 卡号
     */
    @Field(value = "StoreCardNo")
    private String storeCardNo;

    public long getCardActID() {
        return cardActID;
    }

    public void setCardActID(long cardActID) {
        this.cardActID = cardActID;
    }

    public String getCardActNo() {
        return cardActNo;
    }

    public void setCardActNo(String cardActNo) {
        this.cardActNo = cardActNo;
    }

    public Integer getCount() {
        return count;
    }

    public void setCount(Integer count) {
        this.count = count;
    }

    public String getCardProductID() {
        return cardProductID;
    }

    public void setCardProductID(String cardProductID) {
        this.cardProductID = cardProductID;
    }

    public String getProductBinID() {
        return productBinID;
    }

    public void setProductBinID(String productBinID) {
        this.productBinID = productBinID;
    }

    public String getStoreCardNo() {
        return storeCardNo;
    }

    public void setStoreCardNo(String storeCardNo) {
        this.storeCardNo = storeCardNo;
    }

    public String getCardActName() {
        return cardActName;
    }

    public void setCardActName(String cardActName) {
        this.cardActName = cardActName;
    }
}
