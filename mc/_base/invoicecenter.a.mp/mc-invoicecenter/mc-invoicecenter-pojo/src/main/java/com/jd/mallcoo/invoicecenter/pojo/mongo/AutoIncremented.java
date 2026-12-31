package com.jd.mallcoo.invoicecenter.pojo.mongo;

import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * @author : penghaiqing3
 * @date : 2023/7/26 14:43
 * @desc : 流水号管理
 */
@Document(collection = "AutoIncremented")
public class AutoIncremented {

    /**
     * 主键
     */
    @Id
    private String id;

    /**
     * 表名
     */
    @Field("CollectionName")
    private String collectionName ;

    /**
     * 字段名
     */
    @Field("FieldName")
    private String fieldName ;

    /**
     * 值
     */
    @Field("IncrementID")
    private long incrementID ;

    /**
     *  商户id
     */
    @Field("ShopID")
    private long shopID;

    /**
     * 项目id
     */
    @Field("MallID")
    private long mallID ;

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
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

    public long getShopID() {
        return shopID;
    }

    public void setShopID(long shopID) {
        this.shopID = shopID;
    }

    public long getMallID() {
        return mallID;
    }

    public void setMallID(long mallID) {
        this.mallID = mallID;
    }
}
