package com.jd.mallcoo.mp.mp.contract.request.home;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.Map;

/**
 * 获取响应请求
 *
 * @author mallcoo
 */
@Data
@Schema(description = "获取响应请求")
public class GetResponseRequest {

    /**
     * URL路径
     */
    @Schema(description = "URL路径", requiredMode = Schema.RequiredMode.REQUIRED)
    private String urlPath;

    /**
     * 请求参数
     */
    @Schema(description = "请求参数")
    private Map<String, String> parameters;

    /**
     * 超时时间（毫秒）
     */
    @Schema(description = "超时时间（毫秒）")
    private Integer timeout;

    /**
     * 用户代理
     */
    @Schema(description = "用户代理")
    private String userAgent;

    /**
     * 请求编码
     */
    @Schema(description = "请求编码")
    private String requestEncoding;
}
