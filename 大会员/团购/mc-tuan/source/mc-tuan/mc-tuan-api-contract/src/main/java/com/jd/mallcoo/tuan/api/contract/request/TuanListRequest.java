package com.jd.mallcoo.tuan.api.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

@Data
public class TuanListRequest {
    /**
     * 商场编号
     */
    @Schema(description = "商场编号")
    @JsonProperty("MallId")
    private long mallId;

    /**
     * 分类编号
     */
    @Schema(description = "分类编号")
    @JsonProperty("CategoryId")
    private Long categoryId;

    /**
     * 分页查询页码
     */
    @Schema(description = "分页查询页码")
    @JsonProperty("PageIndex")
    private int pageIndex;

    /**
     * 团购查询数量
     */
    @Schema(description = "团购查询数量")
    @JsonProperty("Count")
    private int count;

    /**
     * 是否查询团购分类
     */
    @Schema(description = "是否查询团购分类")
    @JsonProperty("QueryCategory")
    private boolean queryCategory;

    /**
     * 是否查询列表浏览模式
     */
    @Schema(description = "是否查询列表浏览模式")
    @JsonProperty("QueryListType")
    private boolean queryListType;

    /**
     * 排序【0、默认；1、权重倒叙id倒序；2、权重正序id倒序；】
     */
    @Schema(description = "排序【0、默认；1、权重倒叙id倒序；2、权重正序id倒序；】")
    @JsonProperty("SortType")
    private int sortType = 0;

    /**
     * 团购类型
     */
    @Schema(description = "团购类型")
    @JsonProperty("TuanType")
    private Integer tuanType;

    public String getCacheKey() {
        long cid = categoryId != null ? categoryId : 0;
        return String.format("tuanList:%d:%d:%d:%d:%b:%s:%d", mallId, cid, pageIndex, count, queryCategory, tuanType, sortType);
    }
}
