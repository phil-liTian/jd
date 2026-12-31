package com.jd.mallcoo.cardvoucher.contract.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

/**
 * 返回结果（泛型）
 * @param <T> 返回数据类型
 */
@Data
@EqualsAndHashCode(callSuper = true)
public class ResultT<T> extends Result<T> {

    /**
     * 返回数据
     */
    @JsonProperty("data")
    @Schema(description = "返回数据")
    private T data;

    /**
     * 分页信息
     */
    @JsonProperty("page")
    @Schema(description = "分页信息")
    private String page;

    public ResultT() {
    }

    public ResultT(int code, String message) {
        super(code, message);
    }
}
