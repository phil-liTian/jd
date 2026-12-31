package com.jd.mallcoo.mp.host.mp.contract.response.map;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 设施排序响应
 * 对应 .NET MapController.FacilitySort 返回数据
 *
 * @author mallcoo
 */
@Data
@Schema(description = "设施排序响应")
public class FacilitySortResponse {

    @JsonProperty("ViewName")
    @Schema(description = "视图名称")
    private String viewName;

    @JsonProperty("Message")
    @Schema(description = "结果消息，空字符串表示成功，非空表示错误信息")
    private String message;

    @JsonProperty("Success")
    @Schema(description = "是否成功")
    private Boolean success;

    @JsonProperty("SortedCount")
    @Schema(description = "排序的设施数量")
    private Integer sortedCount;

    @JsonProperty("Code")
    @Schema(description = "状态码，1表示成功")
    private Integer code;

    @JsonProperty("Msg")
    @Schema(description = "消息")
    private String msg;
}
