package com.jd.mallcoo.tuan.api.core.client.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.experimental.Accessors;

@Accessors(chain = true)
@Data
@Schema(description = "验证单个营销活动商品请求参数")
public class ActivityGoodsCheckRequest {

    @Schema(description = "业务类型,团购传1")
    @JsonProperty("businessType")
    private Integer businessType;

    @Schema(description = "商品id")
    @JsonProperty("goodsId")
    private Long goodsId;

    @Schema(description = "商场ID")
    @JsonProperty("mallId")
    private Long mallId;

}
