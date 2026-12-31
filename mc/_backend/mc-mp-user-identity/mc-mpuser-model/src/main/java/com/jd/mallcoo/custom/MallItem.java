package com.jd.mallcoo.custom;

import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 商场条目
 */
@Data
public class MallItem {

    /**
     * 商场ID
     */
    @Field("MallID")
    private long mallID;

    /**
     * 商场名称
     */
    @Field("MallName")
    private String mallName;
}
