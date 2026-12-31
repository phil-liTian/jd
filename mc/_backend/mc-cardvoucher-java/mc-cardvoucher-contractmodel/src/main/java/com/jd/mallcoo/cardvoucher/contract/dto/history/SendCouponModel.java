package com.jd.mallcoo.cardvoucher.contract.dto.history;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 发券接口返回值
 */
@Data
@Schema(description = "发券接口返回值")
public class SendCouponModel {

    /**
     * 券名称
     */
    @JsonProperty("Name")
    @Schema(description = "券名称")
    private String name;

    /**
     * 二维码内容
     */
    @JsonProperty("QrString")
    @Schema(description = "二维码内容")
    private String qrString;
}
