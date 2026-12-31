package com.jd.paas.custom.mp.core.client.coupon.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

/**
 * @Author penghaiqing3
 * @Date 2025/2/10 15:04
 * @Desc TODO
 */
@Data
public class CouponBaseResponse <T> {
    @JsonProperty("Code")
    private int code;
    @JsonProperty("Data")
    private T data;
    @JsonProperty("Message")
    private String message;
}
