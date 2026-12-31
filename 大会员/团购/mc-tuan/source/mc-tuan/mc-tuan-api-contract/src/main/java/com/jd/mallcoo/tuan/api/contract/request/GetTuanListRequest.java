package com.jd.mallcoo.tuan.api.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 获取团购
 */
@Data
public class GetTuanListRequest {

    /**
     * 商场编号
     */
    @Schema(description = "商场编号")
    @JsonProperty("MallID")
    private Long mallID;

    /**
     * 团购名称
     */
    @Schema(description = "团购名称")
    @JsonProperty("Name")
    private String name;

    /**
     * 团购类型
     */
    @Schema(description = "团购类型")
    @JsonProperty("TuanType")
    private Integer tuanType;

    /**
     * 分类ID
     */
    @Schema(description = "分类ID")
    @JsonProperty("CategoryID")
    private Integer categoryID;

    /**
     * 搜索类型【0、全部；1、即将开始；2、进行中；3、已结束】
     */
    @Schema(description = "搜索类型【0、全部；1、即将开始；2、进行中；3、已结束】")
    @JsonProperty("SearchType")
    private Integer searchType = 0;

    /**
     * 团购排序查询条件，默认最热
     */
    @Schema(description = "团购排序查询条件，默认最热")
    @JsonProperty("TuanSort")
    private Integer tuanSort;

    /**
     * 1、查询在列表中展示的
     */
    @Schema(description = "1、查询在列表中展示的")
    @JsonProperty("ShowType")
    private Integer showType = 0;

    /**
     * 第几页
     */
    @Schema(description = "第几页")
    @JsonProperty("PageIndex")
    private Integer pageIndex = 1;

    /**
     * 每页数据
     */
    @Schema(description = "每页数据")
    @JsonProperty("PageSize")
    private Integer pageSize = 10;

    public String getCacheKey() {
        String cid = (tuanType != null ? tuanType : 0) + ":" + showType + ":" + pageIndex;
        return "getcustomizationtuanlist:" + mallID + ":" + categoryID + ":" + searchType + ":" + name + ":" + cid + ":" + tuanSort;
    }
}
