package com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.coupon.param;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.LappBaseParam;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

/**
 * 获取券详情参数
 */
@Data
@EqualsAndHashCode(callSuper = true)
public class GetDetailByIDParam extends LappBaseParam {

    /**
     * 券ID【与券码二选一】
     */
    @JsonProperty("CouponID")
    @Schema(description = "券ID【与券码二选一】")
    private Long couponID;

    /**
     * 券码【与券ID二选一】
     */
    @JsonProperty("VCode")
    @Schema(description = "券码【与券ID二选一】")
    private String vcode;

    /**
     * 数据类型（1|更早的数据）
     */
    @JsonProperty("DataType")
    @Schema(description = "数据类型（1|更早的数据）")
    private int dataType;
}
