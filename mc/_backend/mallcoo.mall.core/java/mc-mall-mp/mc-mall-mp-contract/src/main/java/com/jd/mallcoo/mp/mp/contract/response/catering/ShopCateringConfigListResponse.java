package com.jd.mallcoo.mp.mp.contract.response.catering;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.mp.contract.dto.catering.CategoryOptionDto;
import com.jd.mallcoo.mp.mp.contract.dto.catering.ShopCateringConfigListItemDto;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 商家餐饮配置列表响应
 * 对应 .NET: ShopCateringConfigListResponse
 *
 * @author mallcoo
 */
@Data
@Schema(description = "商家餐饮配置列表响应")
public class ShopCateringConfigListResponse<T> {

    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    @JsonProperty("Type")
    @Schema(description = "类型")
    private Integer type;

    @JsonProperty("List")
    @Schema(description = "列表数据")
    private List<T> list;

    @JsonProperty("PageIndex")
    @Schema(description = "页码")
    private Integer pageIndex;

    @JsonProperty("PageSize")
    @Schema(description = "每页大小")
    private Integer pageSize;

    @JsonProperty("TotalPages")
    @Schema(description = "总页数")
    private Integer totalPages;

    @JsonProperty("CategoryOptions")
    @Schema(description = "分类选项列表")
    private List<CategoryOptionDto> categoryOptions;

    @JsonProperty("Pager")
    @Schema(description = "分页导航HTML")
    private String pager;

    @JsonProperty("TotalCount")
    @Schema(description = "总记录数")
    private Long totalCount;

    @JsonProperty("ViewName")
    @Schema(description = "视图名称")
    private String viewName;
}
