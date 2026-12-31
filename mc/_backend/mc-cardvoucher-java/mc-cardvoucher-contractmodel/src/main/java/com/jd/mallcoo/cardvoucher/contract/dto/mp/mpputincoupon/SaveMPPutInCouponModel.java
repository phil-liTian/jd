package com.jd.mallcoo.cardvoucher.contract.dto.mp.mpputincoupon;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 保存投放信息接口返回结果
 */
@Data
@Schema(description = "保存投放信息接口返回结果")
public class SaveMPPutInCouponModel {

    /**
     * 投放ID
     */
    @JsonProperty("PICMID")
    @Schema(description = "投放ID")
    private Long picmID;

    /**
     * 券模板ID
     */
    @JsonProperty("CVRID")
    @Schema(description = "券模板ID")
    private Long cvrID;

    /**
     * 券名称
     */
    @JsonProperty("CVRName")
    @Schema(description = "券名称")
    private String cvrName;

    /**
     * 是否投放成功
     */
    @JsonProperty("IsSuccess")
    @Schema(description = "是否投放成功")
    private Boolean isSuccess;

    /**
     * 操作描述
     */
    @JsonProperty("Message")
    @Schema(description = "操作描述")
    private String message;
}
