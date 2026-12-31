package com.jd.paas.custom.service.core.client.yueyun.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

import java.math.BigDecimal;

/**
 * @Author penghaiqing3
 * @Date 2025/3/13 10:40
 * @Desc TODO
 */
@Data
public class RefundOnlyRequest {
    private long mallId;              // 必填
    private String tradeNo;          // 必填
    private BigDecimal amount;       // 必填
    private String returnSerialNo;
    private String refundTime;
    @JsonProperty("forceRefund")
    private Boolean forceRefund;// 是否强制退款
}
