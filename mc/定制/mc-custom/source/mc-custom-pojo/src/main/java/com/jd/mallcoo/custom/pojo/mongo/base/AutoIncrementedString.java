package com.jd.mallcoo.custom.pojo.mongo.base;

import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

@Document(collection = "AutoIncrementedString")
public class AutoIncrementedString extends BaseStringEntity{

    @Field("MallID")
    private Long mallId;
    @Field(value = "CollectionName")
    private String collectionName;
    @Field(value = "FieldName")
    private String fieldName;
    @Field(value = "IncrementID")
    private long incrementID;

    public Long getMallId() {
        return mallId;
    }

    public void setMallId(Long mallId) {
        this.mallId = mallId;
    }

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


}
