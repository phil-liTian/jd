package com.jd.mallcoo.mp.mp.contract.response.page;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 配置名称检查结果DTO
 * 嵌套在 LegacyResponse.data 中，前端 pageedit.js 读取 res.data.exists
 */
@Data
@Schema(description = "配置名称检查结果")
public class PageNameCheckResponse {

    @Schema(description = "是否存在", example = "false")
    @JsonProperty("exists")
    private Boolean exists;

    public static PageNameCheckResponse of(boolean exists) {
        PageNameCheckResponse response = new PageNameCheckResponse();
        response.setExists(exists);
        return response;
    }
}
