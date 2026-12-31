package com.jd.mallcoo.tuan.service.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

@Data
public class GetRecommendListItem {

    /**
     * 促销类型[3、团购；4、拼团；5、秒杀]
     */
    @Schema(description = "促销类型[3、团购；4、拼团；5、秒杀]")
    @JsonProperty("MarketType")
    private Integer marketType;

    /**
     * id
     */
    @Schema(description = "id")
    @JsonProperty("ID")
    private Long ID;

    /**
     * 业务名称
     */
    @Schema(description = "业务名称")
    @JsonProperty("Name")
    private String name;

    /**
     * 有效期
     */
    @Schema(description = "有效期")
    @JsonProperty("EffectTime")
    private String effectTime;
}
