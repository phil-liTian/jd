package com.jd.mallcoo.mp.mp.contract.response.home;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 配置响应
 *
 * @author mallcoo
 */
@Data
@Schema(description = "配置响应")
public class ConfigResponse {

    /**
     * 响应内容
     */
    @Schema(description = "响应内容")
    private String response;

    /**
     * 视图名称
     */
    @Schema(description = "视图名称")
    private String view;

    /**
     * 错误信息
     */
    @Schema(description = "错误信息")
    private String error;
}
