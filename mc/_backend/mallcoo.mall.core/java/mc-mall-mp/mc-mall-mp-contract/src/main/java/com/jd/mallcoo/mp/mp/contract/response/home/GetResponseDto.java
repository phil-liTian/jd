package com.jd.mallcoo.mp.mp.contract.response.home;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 获取响应DTO
 *
 * @author mallcoo
 */
@Data
@Schema(description = "获取响应结果")
public class GetResponseDto {

    /**
     * 响应状态码
     */
    @Schema(description = "响应状态码")
    private Integer code;

    /**
     * 响应消息
     */
    @Schema(description = "响应消息")
    private String message;

    /**
     * 响应内容
     */
    @Schema(description = "响应内容")
    private String content;

    /**
     * 是否成功
     */
    @Schema(description = "是否成功")
    private Boolean success;

    /**
     * 错误信息
     */
    @Schema(description = "错误信息")
    private String error;
}
