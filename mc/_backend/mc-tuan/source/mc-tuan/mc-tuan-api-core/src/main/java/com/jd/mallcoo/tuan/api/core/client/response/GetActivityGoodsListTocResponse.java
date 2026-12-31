package com.jd.mallcoo.tuan.api.core.client.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.tuan.api.core.client.dto.GoodsDetail;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 查询商品涉及的活动信息
 */
@Data
public class GetActivityGoodsListTocResponse {
    @Schema(description = "商品详情列表")
    @JsonProperty("goodsDetailList")
    private List<GoodsDetail> goodsDetailList;
}
