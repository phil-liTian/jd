package com.jd.mallcoo.mp.host.mp.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import java.util.List;

/**
 * 批量新增自定义数据
 */
@Data
@Schema(description = "批量新增自定义数据请求")
public class CustomPageItemRequest {

    /**
     * 自定义组件数据
     */
    @JsonProperty("CustomPageItem")
    @Schema(description = "自定义组件数据")
    private Object customPageItem;

    /**
     * 商场列表
     */
    @JsonProperty("MallIdList")
    @Schema(description = "商场列表")
    private List<Long> mallIdList;
}
