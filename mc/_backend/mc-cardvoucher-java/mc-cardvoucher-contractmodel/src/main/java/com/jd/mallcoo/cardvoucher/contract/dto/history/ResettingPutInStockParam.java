package com.jd.mallcoo.cardvoucher.contract.dto.history;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.contract.dto.openapi.BaseParam;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

/**
 * 重置投放的库存接口参数
 */
@Data
@EqualsAndHashCode(callSuper = true)
public class ResettingPutInStockParam extends BaseParam {

    /**
     * 投放ID
     */
    @JsonProperty("id")
    @Schema(description = "投放ID")
    private Long id;

    /**
     * 商场ID
     */
    @JsonProperty("mallID")
    @Schema(description = "商场ID")
    private Long mallID;

    /**
     * 操作人ID
     */
    @JsonProperty("userID")
    @Schema(description = "操作人ID")
    private Long userID;

    /**
     * 操作人姓名
     */
    @JsonProperty("userName")
    @Schema(description = "操作人姓名")
    private String userName;

    /**
     * 默认构造函数
     */
    public ResettingPutInStockParam() {
    }
}
