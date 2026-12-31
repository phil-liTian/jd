package com.jd.mallcoo.tuan.service.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 获取团购列表请求
 */
@Data
public class GetTuanListByMallIdsRequest {

    /**
     * 商场ID
     */
    @Schema(description = "商场ID")
    @JsonProperty("MallIDList")
    private List<Long> mallIDList;

    /**
     * 团购名称
     */
    @Schema(description = "团购名称")
    @JsonProperty("TuanName")
    private String tuanName;

    /**
     * 团购类型
     */
    @Schema(description = "团购类型")
    @JsonProperty("TuanType")
    private String tuanType;

    /**
     * 是否分页
     */
    @Schema(description = "是否分页")
    @JsonProperty("paging")
    private boolean paging;

    /**
     * pageIndex
     */
    @Schema(description = "pageIndex")
    @JsonProperty("pageIndex")
    private Integer pageIndex;

    /**
     * pageSize
     */
    @Schema(description = "pageSize")
    @JsonProperty("pageSize")
    private Integer pageSize;

    /**
     * 对展示进行过滤
     * 团购存在展示时间区间，如果设置为true，会过滤掉当前无法展示的团购。
     * 一般来说后台查询的时候，不需要过滤，前端展示的时候需要过滤
     */
    @Schema(description = "对展示进行过滤，团购存在展示时间区间，如果设置为true，会过滤掉当前无法展示的团购。一般来说后台查询的时候，不需要过滤，前端展示的时候需要过滤")
    @JsonProperty("ShowLimit")
    private Boolean showLimit;

    /**
     * 团购排序查询条件，默认最热
     */
    @Schema(description = "团购排序查询条件，默认最热")
    @JsonProperty("TuanSort")
    private Integer tuanSort;

    /**
     * 展示隐藏的团购
     */
    @Schema(description = "展示隐藏的团购")
    @JsonProperty("ShowHide")
    private Boolean showHide;

    /**
     * 构造参数
     */
    public GetTuanListByMallIdsRequest() {
        pageIndex = 1;
        pageSize = 10;
        paging = true; // 默认分页
    }
}
