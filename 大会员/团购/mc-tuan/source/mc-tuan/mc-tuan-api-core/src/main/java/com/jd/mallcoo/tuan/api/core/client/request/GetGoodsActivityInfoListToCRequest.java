package com.jd.mallcoo.tuan.api.core.client.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 查询商品涉及的活动信息
 */
@Data
@Schema(description = "查询商品涉及的活动信息请求")
public class GetGoodsActivityInfoListToCRequest {

    @Schema(description = "业务类型")
    @JsonProperty("businessType")
    private int businessType;

    @Schema(description = "商品ID")
    @JsonProperty("goodsId")
    private long goodsId;

    @Schema(description = "商场ID")
    @JsonProperty("mallId")
    private long mallId;
}
