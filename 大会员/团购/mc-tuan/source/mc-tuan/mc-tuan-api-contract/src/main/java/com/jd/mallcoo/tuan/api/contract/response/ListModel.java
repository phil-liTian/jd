package com.jd.mallcoo.tuan.api.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

@Data
public class ListModel {
    /**
     * 券Id
     */
    @Schema(description = "券Id")
    @JsonProperty("Id")
    private long id;

    /**
     * 券类型
     * 1   代金券
     * 2   折扣券
     * 3   兑换券
     * 4   优惠券
     * 5   停车券
     * 6   团购券
     */
    @Schema(description = "券类型")
    @JsonProperty("Type")
    private int type;

    /**
     * 券名称
     */
    @Schema(description = "券名称")
    @JsonProperty("Name")
    private String name;

    /**
     * 券有效时间
     */
    @Schema(description = "券有效时间")
    @JsonProperty("LifeTime")
    private String lifeTime;
}
