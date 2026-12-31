package com.jd.mallcoo.tuan.api.core.client.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.tuan.api.core.client.dto.CreatOrderResActivityInfo;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

@Data
public class CreatOrderResponse {

    @Schema(description = "营销活动的订单号")
    @JsonProperty("MarketingOrderId")
    private long marketingOrderId;

    @Schema(description = "本次下单涉及到的活动")
    @JsonProperty("CreatOrderResActivityInfos")
    private List<CreatOrderResActivityInfo> creatOrderResActivityInfos;
}
