package com.jd.mallcoo.open.api.web.model.gift.param;

import lombok.Data;
import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * 获取礼品列表参数
 */
@Data
public class GetGiftListParam {
    /**
     * 礼品分类ID
     */
    @JsonProperty("GiftCategoryID")
    private Long giftCategoryID;

    /**
     * 页码
     */
    @JsonProperty("PageIndex")
    private Integer pageIndex;

    /**
     * 每页数量
     */
    @JsonProperty("PageSize")
    private Integer pageSize;
}
