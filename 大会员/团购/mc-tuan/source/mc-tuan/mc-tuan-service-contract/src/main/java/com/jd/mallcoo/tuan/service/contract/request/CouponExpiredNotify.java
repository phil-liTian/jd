package com.jd.mallcoo.tuan.service.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 券过期通知参数
 */
@Data
public class CouponExpiredNotify {

    /**
     * 券业务号(订单项ID)
     */
    @JsonProperty("BussinessId")
    @Schema(description = "券业务号(订单项ID)")
    private String bussinessId;

    /**
     * 券ID
     */
    @JsonProperty("CouponId")
    @Schema(description = "券ID")
    private Long couponId;

    /**
     * 券过期时间
     */
    @JsonProperty("ExpiredTime")
    @Schema(description = "券过期时间")
    private LocalDateTime expiredTime;
}
