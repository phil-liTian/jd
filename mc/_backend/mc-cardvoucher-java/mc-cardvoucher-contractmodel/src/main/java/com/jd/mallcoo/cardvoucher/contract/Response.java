package com.jd.mallcoo.cardvoucher.contract;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.enums.Client.Code;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 接口结果返回（无泛型版本）
 */
@Data
@Schema(description = "接口结果返回")
public class Response<T>  {

    private static final long serialVersionUID = 1L;

    /**
     * 返回状态
     */
    @JsonProperty("m")
    @Schema(description = "返回状态")
    private int code;

    /**
     * 返回状态描述
     */
    @JsonProperty("e")
    @Schema(description = "返回状态描述")
    private String message;

    /**
     * 返回数据
     */
    @JsonProperty("d")
    private T data;

    /**
     * 失败响应
     */
    public static <T> Response<T> fail(String message) {
        Response<T> result = new Response<>();
        result.setCode(Code.Failure.getCode());
        result.setMessage(message);
        return result;
    }

    /**
     * 成功响应（带数据）
     */
    public static <T> Response<T> success(T data) {
        Response<T> result = new Response<>();
        result.setCode(Code.Success.getCode());
        result.setMessage("success");
        result.setData(data);
        return result;
    }
}
