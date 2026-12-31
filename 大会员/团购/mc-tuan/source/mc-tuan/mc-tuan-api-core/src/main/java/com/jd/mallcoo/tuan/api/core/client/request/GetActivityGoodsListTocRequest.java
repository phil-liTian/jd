package com.jd.mallcoo.tuan.api.core.client.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 根据商品列表查询相关商品营销信息
 */
@Data
public class GetActivityGoodsListTocRequest {
    /**
     * 业务类型团购传1
     */
    @Schema(description = "业务类型团购传1")
    @JsonProperty("businessType")
    private int businessType;

    /**
     * 商品集合id
     */
    @Schema(description = "商品集合id")
    @JsonProperty("goodsIdList")
    private List<Long> goodsIdList;

    /**
     * 商场id
     */
    @Schema(description = "商场id")
    @JsonProperty("mallId")
    private long mallId;

    public GetActivityGoodsListTocRequest(int businessType, List<Long> goodsIdList, long mallId) {
        this.businessType = businessType;
        this.goodsIdList = goodsIdList;
        this.mallId = mallId;
    }
}
