package com.jd.mallcoo.tuan.api.core.client.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.tuan.api.core.client.dto.ActivityEntity;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

@Data
@Schema(description = "验证单个营销活动商品请结果")
public class ActivityGoodsCheckResponse {

    @Schema(description = "所属活动集合")
    @JsonProperty("activityList")
    private List<ActivityEntity> activityList;

    @Schema(description = "商品id")
    @JsonProperty("goodsId")
    private Long goodsId;

    @Schema(description = "是否是活动商品")
    @JsonProperty("isActivityGoods")
    private Boolean isActivityGoods;

}
