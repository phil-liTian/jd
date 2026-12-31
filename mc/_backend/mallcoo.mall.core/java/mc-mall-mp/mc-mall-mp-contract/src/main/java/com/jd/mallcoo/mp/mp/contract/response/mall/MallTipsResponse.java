package com.jd.mallcoo.mp.mp.contract.response.mall;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 商场提示页面响应
 * 对应 .NET: MallTips ViewBag
 *
 * @author mallcoo
 */
@Data
@Schema(description = "商场提示页面响应")
public class MallTipsResponse {

    @JsonProperty("MallType")
    @Schema(description = "商场类型: 0正常, 1已停用, 2已过期, 3已紧急延期, 4维保开始时间未到")
    private Integer mallType;

    @JsonProperty("StartTime")
    @Schema(description = "开始时间")
    private String startTime;
}
