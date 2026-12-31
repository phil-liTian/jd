package com.jd.mallcoo.mp.pojo.entity.pqr;

import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * PQRTemplateParam
 */
@Data
public class PQRTemplateParam {

    /**
     * Key
     */
    @Field("Key")
    private String key;

    /**
     * Name
     */
    @Field("Name")
    private String name;

    /**
     * Value
     */
    @Field("Value")
    private String value;

    /**
     * Color
     */
    @Field("Color")
    private String color;
}