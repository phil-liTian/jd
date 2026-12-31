package com.jd.mallcoo.mp.mp.contract.response.gift;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 礼品编辑响应
 */
@Data
@Schema(description = "礼品编辑响应")
public class GiftEditResponse {

    /**
     * 礼品信息
     */
    @JsonProperty("Gift")
    @Schema(description = "礼品信息")
    private GiftDto gift;

    /**
     * 分类选项
     */
    @JsonProperty("CategoryOptions")
    @Schema(description = "分类选项")
    private String categoryOptions;

    /**
     * 支付方式选项
     */
    @JsonProperty("PayTypeOptions")
    @Schema(description = "支付方式选项")
    private String payTypeOptions;

    /**
     * 物流方式选项
     */
    @JsonProperty("ExpressTypeOptions")
    @Schema(description = "物流方式选项")
    private String expressTypeOptions;

    /**
     * 状态选项
     */
    @JsonProperty("StatusOptions")
    @Schema(description = "状态选项")
    private String statusOptions;
}
