package com.jd.mallcoo.mp.mp.contract.response.gift;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 礼品分类列表响应
 */
@Data
@Schema(description = "礼品分类列表响应")
public class GiftCategoryListResponse {

    /**
     * 分类列表
     */
    @JsonProperty("List")
    @Schema(description = "分类列表")
    private List<GiftCategoryDto> list;

    /**
     * 总数
     */
    @JsonProperty("TotalCount")
    @Schema(description = "总数")
    private Long totalCount;
}
