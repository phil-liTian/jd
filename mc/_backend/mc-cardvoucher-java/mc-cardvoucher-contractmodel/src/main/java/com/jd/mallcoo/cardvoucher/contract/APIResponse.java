package com.jd.mallcoo.cardvoucher.contract;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.clientcode.enums.APIClientCode;
import com.jd.mallcoo.cardvoucher.enums.Client.Code;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * @Author penghaiqing3
 * @Date 2026/3/18 14:15
 * @Desc
 */

@Data
@AllArgsConstructor
public class APIResponse<T> {

    /**
     * 返回代码
     */
    @JsonProperty("Code")
    @Schema(description = "返回代码")
    private int code;

    /**
     * 返回描述
     */
    @JsonProperty("Message")
    @Schema(description = "返回描述")
    private String message;

    /**
     * 返回数据
     */
    @JsonProperty("Data")
    @Schema(description = "返回数据")
    private T data;

    public static <T> APIResponse<T> success(T data) {
        return new APIResponse<>(APIClientCode.Success.getCode(), "success", data);
    }

    /**
     * 成功返回（无数据）
     */
    public static <T> APIResponse<T> success() {
        return success(null);
    }

    /**
     * 失败返回
     */
    public static <T> APIResponse<T> error(String msg) {
        return new APIResponse<>(0, msg, null);
    }

    /**
     * 失败返回（带代码）
     */
    public static <T> APIResponse<T> error(Integer code, String msg) {
        return new APIResponse<>(code, msg, null);
    }


    /**
     * 成功响应（带数据）
     */
    public static <T> APIResponse<T> success(String msg, T data) {
        APIResponse<T> result = new APIResponse<>();
        result.setCode(APIClientCode.Success.getCode());
        result.setMessage(msg);
        result.setData(data);
        return result;
    }

    /**
     * 失败响应
     */
    public static <T> APIResponse<T> fail(String message) {
        APIResponse<T> result = new APIResponse<>();
        result.setCode(APIClientCode.Failure.getCode());
        result.setMessage(message);
        return result;
    }

    /**
     * 失败响应（带自定义状态码）
     */
    public static <T> APIResponse<T> fail(int code, String message) {
        APIResponse<T> result = new APIResponse<>();
        result.setCode(code);
        result.setMessage(message);
        return result;
    }

    /**
     * 失败响应（带自定义状态码）
     */
    public static <T> APIResponse<T> fail(String message, T data) {
        APIResponse<T> result = new APIResponse<>();
        result.setCode(APIClientCode.Failure.getCode());
        result.setMessage(message);
        result.setData(data);
        return result;
    }

    public APIResponse() {
        code = Code.Success.getCode();
        message = Code.Success.getDesc();
    }
}
