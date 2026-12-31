package com.jd.mallcoo.mp.host.mp.contract.response.pqrtcode;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 继续生成响应
 * 
 * @author mallcoo
 * @since 2026-03-22
 */
@Data
@Schema(description = "继续生成响应")
public class ContinueGenerateResponse {

    @Schema(description = "是否成功")
    private Boolean success;

    @Schema(description = "消息")
    private String message;
}
