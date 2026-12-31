package com.jd.mallcoo.cardvoucher.contract.dto.history;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 获取当前用户和对应商场下的某个票券【C端接口】
 */
@Data
public class GetMallByUser_LappParam {

    /**
     * 商场ID
     */
    @JsonProperty("mallID")
    @Schema(description = "商场ID")
    private Long mallID;

    /**
     * 用户ID
     */
    @JsonProperty("userID")
    @Schema(description = "用户ID")
    private Long userID;

    /**
     * 券ID
     */
    @JsonProperty("cviID")
    @Schema(description = "券ID")
    private Long cviID;
}
