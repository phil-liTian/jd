package com.jd.mallcoo.mp.common.client.tuan.dto.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 获取团购列表请求
 * 对应 C#: TuanList.GetTuanList
 */
@Data
@Accessors(chain = true)
public class GetTuanListRequest {

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    private Long mallID;

    /**
     * 团购名称
     */
    @JsonProperty("TuanName")
    private String tuanName;

    /**
     * 团购类型
     */
    @JsonProperty("TuanType")
    private String tuanType;

    /**
     * 是否分页
     */
    @JsonProperty("paging")
    private Boolean paging;

    /**
     * 分类编号
     */
    @JsonProperty("CategoryID")
    private String categoryID;

    /**
     * 页码
     */
    @JsonProperty("pageIndex")
    private Integer pageIndex;

    /**
     * 每页大小
     */
    @JsonProperty("pageSize")
    private Integer pageSize;

    /**
     * 对展示进行过滤
     * 团购存在展示时间区间，如果设置为true，会过滤掉当前无法展示的团购。
     * 一般来说后台查询的时候，不需要过滤，前端展示的时候需要过滤
     */
    @JsonProperty("ShowLimit")
    private Boolean showLimit;

    /**
     * 团购排序查询条件，默认最热
     */
    @JsonProperty("TuanSort")
    private Integer tuanSort;

    /**
     * 展示隐藏的团购
     */
    @JsonProperty("ShowHide")
    private Boolean showHide;

    /**
     * 构造参数（默认值）
     */
    public GetTuanListRequest() {
        this.pageIndex = 1;
        this.pageSize = 10;
        this.paging = true;
    }
}