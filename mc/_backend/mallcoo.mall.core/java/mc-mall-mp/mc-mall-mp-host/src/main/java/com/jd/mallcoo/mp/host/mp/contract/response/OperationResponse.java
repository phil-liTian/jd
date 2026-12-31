package com.jd.mallcoo.mp.host.mp.contract.response;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 通用操作结果响应
 * 用于替代 C# 中返回匿名对象的情况
 *
 * @author mallcoo
 */
@Data
@Schema(description = "通用操作结果响应")
public class OperationResponse {

    @Schema(description = "是否成功")
    private Boolean success;

    @Schema(description = "错误信息")
    private String err;

    @Schema(description = "状态码")
    private Integer code;

    @Schema(description = "消息")
    private String mess;

    public static OperationResponse success() {
        OperationResponse response = new OperationResponse();
        response.setSuccess(true);
        response.setCode(1);
        return response;
    }

    public static OperationResponse success(String message) {
        OperationResponse response = new OperationResponse();
        response.setSuccess(true);
        response.setCode(1);
        response.setMess(message);
        return response;
    }

    public static OperationResponse fail(String error) {
        OperationResponse response = new OperationResponse();
        response.setSuccess(false);
        response.setErr(error);
        response.setCode(0);
        return response;
    }

    public static OperationResponse fail(Integer code, String error) {
        OperationResponse response = new OperationResponse();
        response.setSuccess(false);
        response.setErr(error);
        response.setCode(code);
        return response;
    }
}
