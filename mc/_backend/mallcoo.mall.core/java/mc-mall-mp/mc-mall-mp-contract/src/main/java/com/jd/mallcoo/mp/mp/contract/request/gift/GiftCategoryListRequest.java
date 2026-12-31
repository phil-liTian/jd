package com.jd.mallcoo.mp.mp.contract.request.gift;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 获取礼品分类列表请求
 */
@Data
@Schema(description = "获取礼品分类列表请求")
public class GiftCategoryListRequest {

    /**
     * 商场ID
     */
    @Schema(description = "商场ID")
    private Long mallID;

    /**
     * 状态
     */
    @Schema(description = "状态")
    private Integer status;
}
