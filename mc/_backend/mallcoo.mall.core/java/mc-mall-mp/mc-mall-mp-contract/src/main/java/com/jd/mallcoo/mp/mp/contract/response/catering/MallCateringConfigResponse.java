package com.jd.mallcoo.mp.mp.contract.response.catering;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.pojo.entity.MallCategory;
import com.jd.mallcoo.mp.pojo.entity.restaurant.MallQueueConfig;
import com.jd.mallcoo.mp.pojo.entity.restaurant.OrderItem;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

@Data
@Schema(description = "商场餐饮配置响应")
public class MallCateringConfigResponse {

    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    @JsonProperty("MallCategoryList")
    @Schema(description = "商场业态列表")
    private List<MallCategory> mallCategoryList;

    @JsonProperty("MallQueueConfig")
    @Schema(description = "商场排队配置")
    private MallQueueConfig mallQueueConfig;

    @JsonProperty("Rules")
    @Schema(description = "排序规则")
    private List<OrderItem> rules;

    @JsonProperty("ViewName")
    @Schema(description = "视图名称")
    private String viewName;
}
