package com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.clientapp.contractmodel.common.ResponseModel;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

/**
 * 返回结果（无数据，非泛型）
 * 
 * 对应 C# APIResult（非泛型版本）
 */
@Data
@EqualsAndHashCode(callSuper = true)
public class APIResultSimple extends ResponseModel<Void, Integer> {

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
     * 默认构造函数
     */
    public APIResultSimple() {
    }
}
