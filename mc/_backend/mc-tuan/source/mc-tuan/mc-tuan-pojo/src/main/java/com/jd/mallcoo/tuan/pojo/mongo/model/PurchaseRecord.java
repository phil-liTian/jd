package com.jd.mallcoo.tuan.pojo.mongo.model;

import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 用户购买记录
 */
@Data
public class PurchaseRecord {

    /**
     * 团ID
     */
    @Field("TuanId")
    private Long tuanId;

    /**
     * 数量
     */
    @Field("Count")
    private Integer count;
}