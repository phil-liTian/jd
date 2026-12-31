package com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.clientapp.contractmodel.common.ResponseModel;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

/**
 * 返回结果（泛型）
 * 
 * @param <T> 数据类型
 */
@Data
@EqualsAndHashCode(callSuper = true)
public class APIResult<T> extends ResponseModel<T, Integer> {

    /**
     * 返回代码
     */
    @JsonProperty("code")
    @Schema(description = "返回代码")
    private Integer code;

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
}
