package com.jd.mallcoo.mp.pojo.entity;

import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 小票阈值
 */
@Data
public class InvoiceThresholdData {

    /**
     * 字段类型
     */
    @Field("Key")
    private String key;

    /**
     * 字段名称
     */
    @Field("Name")
    private String name;

    /**
     * 置信度
     */
    @Field("Confidence")
    private Integer confidence;
}
