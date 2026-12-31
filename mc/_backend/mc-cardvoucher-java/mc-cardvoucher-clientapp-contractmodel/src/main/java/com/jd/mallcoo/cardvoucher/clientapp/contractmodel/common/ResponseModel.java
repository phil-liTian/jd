package com.jd.mallcoo.cardvoucher.clientapp.contractmodel.common;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

/**
 * 响应模型基类
 *
 * @param <T>  数据类型
 * @param <TC> 状态码类型
 */
@Data
public class ResponseModel<T, TC> {

    /**
     * 返回状态
     */
    @JsonProperty("m")
    private TC code;

    /**
     * 返回数据
     */
    @JsonProperty("d")
    private T data;

    /**
     * 返回状态描述
     */
    @JsonProperty("e")
    private String message;

    /**
     * 默认构造函数
     */
    public ResponseModel() {
    }

    /**
     * 带参数的构造函数
     *
     * @param code    状态码
     * @param data    数据
     * @param message 消息
     */
    public ResponseModel(TC code, T data, String message) {
        this.code = code;
        this.data = data;
        this.message = message;
    }
}
