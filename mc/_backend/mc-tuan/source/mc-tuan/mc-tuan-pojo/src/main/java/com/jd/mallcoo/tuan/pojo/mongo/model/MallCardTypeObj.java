package com.jd.mallcoo.tuan.pojo.mongo.model;

import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 会员卡类型对象
 */
@Data
public class MallCardTypeObj {
    /**
     * ID
     */
    @Field("Id")
    private long id;

    /**
     * 名称
     */
    @Field("Name")
    private String name;
}