package com.jd.mallcoo.mp.mp.contract.response.mall;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 导出商场QA响应
 * 对应 .NET: ExportMallQAByCondition
 *
 * @author mallcoo
 */
@Data
@Schema(description = "导出商场QA响应")
public class ExportMallQAResponse {

    @JsonProperty("Success")
    @Schema(description = "是否成功")
    private Boolean success;

    @JsonProperty("Mess")
    @Schema(description = "消息")
    private String mess;
}
