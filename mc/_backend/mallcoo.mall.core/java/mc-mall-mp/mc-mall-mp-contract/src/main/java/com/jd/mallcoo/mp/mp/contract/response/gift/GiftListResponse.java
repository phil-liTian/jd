package com.jd.mallcoo.mp.mp.contract.response.gift;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 礼品列表响应
 */
@Data
@Schema(description = "礼品列表响应")
public class GiftListResponse {

    /**
     * 礼品列表
     */
    @JsonProperty("List")
    @Schema(description = "礼品列表")
    private List<GiftDto> list;

    /**
     * 总数
     */
    @JsonProperty("TotalCount")
    @Schema(description = "总数")
    private Long totalCount;

    /**
     * 分页HTML
     */
    @JsonProperty("Pager")
    @Schema(description = "分页HTML")
    private String pager;
}
