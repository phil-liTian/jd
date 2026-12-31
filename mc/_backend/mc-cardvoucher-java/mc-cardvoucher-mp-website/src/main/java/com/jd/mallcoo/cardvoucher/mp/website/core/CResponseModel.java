package com.jd.mallcoo.cardvoucher.mp.website.core;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;

/**
 * 接口结果返回（泛型版本）
 *
 * @param <T> 数据类型
 * @author mallcoo
 */
@Schema(description = "接口结果返回")
public class CResponseModel<T> {

    /**
     * 返回状态
     */
    @JsonProperty("m")
    @Schema(description = "返回状态码")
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

    public CResponseModel() {
        this.code = 0; // Success
    }

    public Integer getCode() {
        return code;
    }

    public void setCode(Integer code) {
        this.code = code;
    }

    public T getData() {
        return data;
    }

    public void setData(T data) {
        this.data = data;
    }

    public String getMessage() {
        return message;
    }

    public void setMessage(String message) {
        this.message = message;
    }

    /**
     * 创建成功响应
     *
     * @param data 数据
     * @param <T>  数据类型
     * @return 响应对象
     */
    public static <T> CResponseModel<T> success(T data) {
        CResponseModel<T> response = new CResponseModel<>();
        response.setCode(0);
        response.setData(data);
        return response;
    }

    /**
     * 创建失败响应
     *
     * @param code    错误码
     * @param message 错误消息
     * @param <T>     数据类型
     * @return 响应对象
     */
    public static <T> CResponseModel<T> error(Integer code, String message) {
        CResponseModel<T> response = new CResponseModel<>();
        response.setCode(code);
        response.setMessage(message);
        return response;
    }
}
