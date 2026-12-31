package com.jd.mallcoo.open.api.web.model.shop.v1.param;

import lombok.AllArgsConstructor;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * 按商场获取商家列表参数
 * Get Shop List By Mall Parameter
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class GetShopListByMallParam {

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    private Long mallID;

    /**
     * 页数
     */
    @JsonProperty("PageIndex")
    private Integer pageIndex = 1;

    /**
     * 页大小
     */
    @JsonProperty("PageSize")
    private Integer pageSize;
}
