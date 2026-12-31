package com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.entity;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.io.Serializable;

/**
 * 核销详情[券核销接口]【输入】
 */
@Data
@Schema(description = "核销详情[券核销接口]【输入】")
public class UseCoupon_Input implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 券码【必填】
     */
    @Schema(description = "券码【必填】")
    @JsonProperty("VCode")
    private String vCode;
}