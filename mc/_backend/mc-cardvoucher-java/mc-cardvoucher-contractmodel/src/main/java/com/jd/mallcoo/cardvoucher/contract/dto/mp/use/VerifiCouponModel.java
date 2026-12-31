package com.jd.mallcoo.cardvoucher.contract.dto.mp.use;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 核销的券明细信息
 */
@Data
@Schema(description = "核销的券明细信息")
public class VerifiCouponModel {

    /**
     * 券码
     */
    @JsonProperty("VCode")
    @Schema(description = "券码")
    private String vCode;

    /**
     * 核销主体名
     */
    @JsonProperty("OperatorBodyName")
    @Schema(description = "核销主体名")
    private String operatorBodyName;

    /**
     * 核销人名
     */
    @JsonProperty("OperatorName")
    @Schema(description = "核销人名")
    private String operatorName;

    /**
     * 券使用状态描述
     */
    @JsonProperty("UseStateDesc")
    @Schema(description = "券使用状态描述")
    private String useStateDesc;

    /**
     * 券领取时间描述
     */
    @JsonProperty("ReceiveTimeDesc")
    @Schema(description = "券领取时间描述")
    private String receiveTimeDesc;

    /**
     * 券操作时间描述
     */
    @JsonProperty("OperatorTimeDesc")
    @Schema(description = "券操作时间描述")
    private String operatorTimeDesc;

    /**
     * 用户手机号
     */
    @JsonProperty("Mobile")
    @Schema(description = "用户手机号")
    private String mobile;
}
