package com.jd.mallcoo.mp.mp.contract.request.gift;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 获取礼品列表请求
 * 对应 C#: GiftListRequest
 */
@Data
@Schema(description = "获取礼品列表请求")
public class GiftListRequest {

    /**
     * 商场ID
     */
    @Schema(description = "商场ID")
    private Long mallID;

    /**
     * 礼品名称（关键字）
     */
    @Schema(description = "礼品名称关键字")
    private String name;

    /**
     * 分类ID
     */
    @Schema(description = "分类ID")
    private Long categoryID;

    /**
     * 状态
     */
    @Schema(description = "状态")
    private Integer status;

    /**
     * 页码
     */
    @Schema(description = "页码", example = "1")
    private Integer pageIndex = 1;

    /**
     * 每页大小
     */
    @Schema(description = "每页大小", example = "10")
    private Integer pageSize = 10;
}
