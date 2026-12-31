package com.jd.mallcoo.cardvoucher.contract;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * API返回结果
 * <br>泛型T为返回数据类型
 * <br>泛型TCode为返回代码类型（通常为Integer）
 *
 * @param <T> 返回数据类型
 * @param <TCode> 返回代码类型
 */
@Data
@Schema(description = "API返回结果")
public class APIResult<T, TCode> {

    /**
     * 返回代码
     */
    @JsonProperty("code")
    @Schema(description = "返回代码")
    private TCode code;

    /**
     * 返回描述
     */
    @JsonProperty("msg")
    @Schema(description = "返回描述")
    private String message;

    /**
     * 返回数据
     */
    @JsonProperty("data")
    @Schema(description = "返回数据")
    private T data;

    /**
     * 默认构造函数
     */
    public APIResult() {
    }

    /**
     * 带参数的构造函数
     *
     * @param code    返回代码
     * @param message 返回描述
     * @param data    返回数据
     */
    public APIResult(TCode code, String message, T data) {
        this.code = code;
        this.message = message;
        this.data = data;
    }

    /**
     * 创建成功结果
     *
     * @param data 返回数据
     * @param <T>  数据类型
     * @return APIResult
     */
    public static <T> APIResult<T, Integer> success(T data) {
        return new APIResult<>(0, "success", data);
    }

    /**
     * 创建失败结果
     *
     * @param code    错误码
     * @param message 错误消息
     * @param <T>     数据类型
     * @return APIResult
     */
    public static <T> APIResult<T, Integer> fail(Integer code, String message) {
        return new APIResult<>(code, message, null);
    }
}
