package com.jd.mallcoo.cardvoucher.contract.dto.mp.groupbelong;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 商场增加库存Model
 */
@Data
public class MallStoreAddModel {

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    /**
     * 给商场增加的库存数量
     */
    @JsonProperty("StoreCount")
    @Schema(description = "给商场增加的库存数量")
    private Integer storeCount;

    /**
     * 商场名称
     */
    @JsonProperty("MallName")
    @Schema(description = "商场名称")
    private String mallName;

    /**
     * 商场Logo
     */
    @JsonProperty("MallLogo")
    @Schema(description = "商场Logo")
    private String mallLogo;
}
