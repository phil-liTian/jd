package com.jd.mallcoo.tuan.mp.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.math.BigDecimal;

@Data
public class GetTuanListByIdsResponse {

    @JsonProperty("ID")
    @Schema(description = "ID")
    private Long ID;

    @JsonProperty("CategoryName")
    @Schema(description = "分类名称")
    private String categoryName;

    @JsonProperty("EndTime")
    @Schema(description = "结束时间")
    private String endTime;

    @JsonProperty("Name")
    @Schema(description = "名称")
    private String name;

    @JsonProperty("Price")
    @Schema(description = "价格")
    private BigDecimal price;

    @JsonProperty("ShelfStatus")
    @Schema(description = "上架状态")
    private Integer shelfStatus;

    @JsonProperty("Stock")
    @Schema(description = "库存")
    private Integer stock;

    @JsonProperty("Type")
    @Schema(description = "类型")
    private String type;

    @JsonProperty("UpdateTime")
    @Schema(description = "更新时间")
    private String updateTime;

    @JsonProperty("Updator")
    @Schema(description = "更新人")
    private String updator;

    @JsonProperty("StartTime")
    @Schema(description = "开始时间")
    private String startTime;

    @JsonProperty("Status")
    @Schema(description = "状态")
    private Integer status;
}
