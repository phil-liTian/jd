package com.jd.mallcoo.cardvoucher.contract.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

/**
 * 返回结果（三泛型）
 * @param <T1> 返回数据类型1
 * @param <T2> 返回数据类型2
 * @param <T3> 返回数据类型3
 */
@Data
@EqualsAndHashCode(callSuper = true)
public class ResultT3<T1, T2, T3> extends Result<T1> {

    /**
     * 返回数据
     */
//    @JsonProperty("data")
//    @Schema(description = "返回数据")
//    private T1 data;

    /**
     * 分页信息
     */
    @JsonProperty("page")
    @Schema(description = "分页信息")
    private String page;

    /**
     * 返回数据2
     */
    @JsonProperty("data2")
    @Schema(description = "返回数据2")
    private T2 data2;

    /**
     * 返回数据3
     */
    @JsonProperty("data3")
    @Schema(description = "返回数据3")
    private T3 data3;
}
