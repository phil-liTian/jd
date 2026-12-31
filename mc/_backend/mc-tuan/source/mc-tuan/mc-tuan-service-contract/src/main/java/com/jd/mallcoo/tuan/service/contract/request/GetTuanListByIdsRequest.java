package com.jd.mallcoo.tuan.service.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

@Data
public class GetTuanListByIdsRequest {

    /**
     * 需要查询的TuanID集合【必填】
     */
    @Schema(description = "需要查询的TuanID集合【必填】")
    @JsonProperty("TuanIDList")
    private List<Long> tuanIDList;

    /**
     * 对展示进行过滤
     */
    @Schema(description = "对展示进行过滤")
    @JsonProperty("ShowLimit")
    private Boolean showLimit;

    /**
     * 状态
     */
    @Schema(description = "状态")
    @JsonProperty("Status")
    private Integer status;

    /**
     * 上下架状态
     */
    @Schema(description = "上下架状态")
    @JsonProperty("ShelfStatusType")
    private Integer shelfStatusType;

    /**
     * 是否不展示
     */
    @Schema(description = "是否不展示")
    @JsonProperty("IsNotShow")
    private Boolean isNotShow;
}
