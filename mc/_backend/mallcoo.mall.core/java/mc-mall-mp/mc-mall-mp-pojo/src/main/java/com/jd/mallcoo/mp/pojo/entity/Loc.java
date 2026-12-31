package com.jd.mallcoo.mp.pojo.entity;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Field;

import java.io.Serializable;

/**
 * 地理位置类
 */
@Data
public class Loc implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 经度
     */
    @JsonProperty("longitude")
    @Field("longitude")
    private Double longitude;

    /**
     * 纬度
     */
    @JsonProperty("latitude")
    @Field("latitude")
    private Double latitude;

    public Loc() {
    }

    public Loc(Double longitude, Double latitude) {
        this.longitude = longitude;
        this.latitude = latitude;
    }
}
