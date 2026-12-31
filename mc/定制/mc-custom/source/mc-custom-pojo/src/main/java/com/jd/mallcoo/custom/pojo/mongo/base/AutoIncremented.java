package com.jd.mallcoo.custom.pojo.mongo.base;

import org.springframework.data.mongodb.core.mapping.Field;

import org.springframework.data.mongodb.core.mapping.Document;

@Document(collection = "AutoIncremented")
public class AutoIncremented extends BaseMallIdEntity {
    @Field(value = "CollectionName")
    private String collectionName;
    @Field(value = "FieldName")
    private String fieldName;
    @Field(value = "IncrementID")
    private long incrementID;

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
