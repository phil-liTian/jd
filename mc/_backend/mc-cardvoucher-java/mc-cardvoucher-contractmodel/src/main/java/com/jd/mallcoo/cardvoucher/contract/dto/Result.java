package com.jd.mallcoo.cardvoucher.contract.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.enums.Client.Code;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

@Data
public class Result<T> {
    @JsonProperty("code")
    @Schema(description = "返回代码")
    private int code;

    @JsonProperty("message")
    @Schema(description = "返回描述")
    private String message;

    @JsonProperty("data")
    @Schema(description = "返回数据")
    private T data;

    @JsonProperty("count")
    @Schema(description = "当前条件下数据的数量")
    private Long count;

    public Result() {
        this.code = Code.Success.getCode();
    }

    public Result(Code code, String message) {
        this.code = code.getCode();
        this.message = message;
    }

    public Result(int code, String message) {
        this.code = code;
        this.message = message;
    }

    public Result(Integer code, String message) {
        this.code = code;
        this.message = message;
    }


    public Result(Integer code, String message, T data, long count) {
        this.code = code;
        this.message = message;
        this.count = count;
        this.data=data;
    }
}