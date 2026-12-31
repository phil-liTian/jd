package com.jd.mallcoo.mp.mp.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 接口结果返回
 * @param <T> 数据类型
 */
@Data
@Schema(description = "API响应对象")
public class ApiResponse<T> {

    /**
     * 返回状态
     */
    @JsonProperty("m")
    @Schema(description = "返回状态码", example = "200")
    private Integer code;

    /**
     * 返回数据
     */
    @JsonProperty("d")
    @Schema(description = "返回数据")
    private T data;

    /**
     * 返回状态描述
     */
    @JsonProperty("e")
    @Schema(description = "返回状态描述")
    private String message;

    public ApiResponse() {
    }

    public ApiResponse(Integer code, String message) {
        this.code = code;
        this.message = message;
    }

    public ApiResponse(Integer code, String message, T data) {
        this.code = code;
        this.message = message;
        this.data = data;
    }

    public static <T> ApiResponse<T> success(T data) {
        return new ApiResponse<>(1, "success", data);
    }

    public static <T> ApiResponse<T> success() {
        return new ApiResponse<>(1, "success", null);
    }

    public static <T> ApiResponse<T> fail(String message) {
        return new ApiResponse<>(0, message, null);
    }

    public static <T> ApiResponse<T> fail(int code, String message) {
        return new ApiResponse<>(code, message, null);
    }
}
