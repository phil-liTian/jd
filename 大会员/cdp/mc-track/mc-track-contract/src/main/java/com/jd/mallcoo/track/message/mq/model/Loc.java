package com.jd.mallcoo.track.message.mq.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

/**
 * 地理位置模型类，存储经纬度信息。
 */
@Data
public class Loc {

    /**
     * 经度
     */
    @JsonProperty("longitude")
    private Double longitude;

    /**
     * 纬度
     */
    @JsonProperty("latitude")
    private Double latitude;
}
