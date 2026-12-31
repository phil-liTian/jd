package com.jd.mallcoo.mp.pojo.entity;

import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Field;

import java.io.Serializable;

/**
 * 全球经纬度位置
 */
@Data
public class ShopLocation implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 经度
     */
    @Field("longitude")
    private Double longitude;

    /**
     * 纬度
     */
    @Field("latitude")
    private Double latitude;
}
