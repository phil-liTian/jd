package com.jd.mallcoo.mp.pojo.entity;

import com.jd.mallcoo.mp.common.entity.IEntity;

import lombok.Data;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 自增管理表
 */
@Data
@Document(collection = "AutoIncremented")
public class AutoIncremented implements IEntity<String> {

    /**
     * 主键
     */
    @Id
    private String id;
    


    /**
     * 表名
     */
    @Field("CollectionName")
    private String collectionName;

    /**
     * 字段名
     */
    @Field("FieldName")
    private String fieldName;

    /**
     * 值
     */
    @Field("IncrementID")
    private Long incrementID;

    /**
     * 商户id，区分会员卡卡号
     */
    @Field("ShopID")
    private Long shopID;

    /**
     * 商场id，区分商场会员卡卡号
     */
    @Field("MallID")
    private Long mallID;

    public AutoIncremented() {
    }

    public AutoIncremented(String collectionName, String fieldName, Long incrementID) {
        this.incrementID = incrementID;
        this.collectionName = collectionName;
        this.fieldName = fieldName;
    }
}
