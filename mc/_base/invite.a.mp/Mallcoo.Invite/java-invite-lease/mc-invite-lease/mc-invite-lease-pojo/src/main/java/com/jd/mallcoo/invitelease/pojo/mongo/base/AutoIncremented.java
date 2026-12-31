package com.jd.mallcoo.invitelease.pojo.mongo.base;

import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

@Document(collection = "AutoIncremented")
public class AutoIncremented extends BaseStringEntity {
    @Field(value = "CollectionName")
    private String collectionName;
    @Field(value = "FieldName")
    private String fieldName;
    @Field(value = "IncrementID")
    private long incrementID;

    @Field(value = "MallID")
    private long mallId;

    @Field(value = "ShopID")
    private long shopID;

    public String getCollectionName() {
        return collectionName;
    }

    public void setCollectionName(String collectionName) {
        this.collectionName = collectionName;
    }

    public String getFieldName() {
        return fieldName;
    }

    public void setFieldName(String fieldName) {
        this.fieldName = fieldName;
    }

    public long getIncrementID() {
        return incrementID;
    }

    public void setIncrementID(long incrementID) {
        this.incrementID = incrementID;
    }

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public long getShopID() {
        return shopID;
    }

    public void setShopID(long shopID) {
        this.shopID = shopID;
    }
}
