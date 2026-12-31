package com.jd.mallcoo.mp.mp.contract.response.home;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 错误响应
 *
 * @author mallcoo
 */
@Data
@Schema(description = "错误响应")
public class ErrorResponse {

    /**
     * 视图名称
     */
    @Schema(description = "视图名称")
    private String view;
}
