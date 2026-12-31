package com.jd.mallcoo.cardvoucher.contract.dto.history;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.io.Serializable;

/**
 * 修改发券领取状态
 */
@Data
@Schema(description = "修改发券领取状态")
public class UpdateSendCouponReceiveStateParam implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 发券ID
     */
    @Schema(description = "发券ID")
    @JsonProperty("ID")
    private String id;
}
