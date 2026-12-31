package com.jd.mallcoo.mp.mp.contract.response.service;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 初始化产品模块响应DTO
 * 对应 .NET ServiceController.InitProductModule
 *
 * @author mallcoo
 */
@Data
@Schema(description = "初始化产品模块响应")
public class InitProductModuleResponse {

    @JsonProperty("Success")
    @Schema(description = "是否成功")
    private Boolean success;

    @JsonProperty("Message")
    @Schema(description = "结果信息/错误信息")
    private String message;

    public InitProductModuleResponse() {
    }

    public InitProductModuleResponse(Boolean success, String message) {
        this.success = success;
        this.message = message;
    }

    public static InitProductModuleResponse ok(String message) {
        return new InitProductModuleResponse(true, message);
    }

    public static InitProductModuleResponse fail(String message) {
        return new InitProductModuleResponse(false, message);
    }
}
