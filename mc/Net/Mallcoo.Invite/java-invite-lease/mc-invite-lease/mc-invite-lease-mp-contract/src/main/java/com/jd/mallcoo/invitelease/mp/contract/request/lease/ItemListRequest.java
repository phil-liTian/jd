package com.jd.mallcoo.invitelease.mp.contract.request.lease;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.invitelease.mp.contract.base.BaseMallIdRequest;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

 /**
  * 物品列表请求
  */
@Data
@EqualsAndHashCode(callSuper = true)
@Schema(description = "物品列表请求")
public class ItemListRequest extends BaseMallIdRequest {

    /**
     * 页码
     */
    @JsonProperty("pageIndex")
    @Schema(description = "页码")
    private Integer pageIndex;

    /**
     * 页大小
     */
    @JsonProperty("pageSize")
    @Schema(description = "页大小")
    private Integer pageSize;


    /**
     * 物品名称
     */
    @JsonProperty("name")
    @Schema(description = "物品名称")
    private String name;

    /**
     * 物品ID
     */
    @JsonProperty("id")
    @Schema(description = "物品ID")
    private Long id;

    /**
     * 租借期限
     */
    @JsonProperty("leaseDateLimit")
    @Schema(description = "租借期限")
    private Integer leaseDateLimit;

    /**
     * 状态
     */
    @JsonProperty("status")
    @Schema(description = "状态")
    private Integer status;

    /**
     * 排序类型
     */
    @JsonProperty("sortType")
    @Schema(description = "排序类型")
    private Integer sortType;
}