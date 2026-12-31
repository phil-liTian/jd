package com.jd.mallcoo.mp.host.mp.contract.response.project;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 通用操作响应
 */
@Data
@Schema(description = "通用操作响应")
public class OperationResponse {

    @Schema(description = "是否成功", example = "true")
    private Boolean success;

    @Schema(description = "错误信息")
    private String err;

    public static OperationResponse success(String message) {
        OperationResponse response = new OperationResponse();
        response.setSuccess(true);
        response.setErr(message);
        return response;
    }

    public static OperationResponse fail(String message) {
        OperationResponse response = new OperationResponse();
        response.setSuccess(false);
        response.setErr(message);
        return response;
    }
}
