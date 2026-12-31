package com.jd.mallcoo.cardvoucher.contract;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.clientapp.contractmodel.common.ResponseModel;
import com.jd.mallcoo.cardvoucher.clientcode.enums.ClientCodeOpenAPI;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

/**
 * 接口结果返回（带数据）
 *
 * @param <T> 数据类型
 */
@Data
@EqualsAndHashCode(callSuper = true)
@Schema(description = "接口结果返回（带数据）")
public class OpenAPIResponse<T> extends ResponseModel<T, ClientCodeOpenAPI> {

    private static final long serialVersionUID = 1L;

    /**
     * 返回状态
     */
    @JsonProperty("m")
    @Schema(description = "返回状态")
    private ClientCodeOpenAPI code;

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
}
