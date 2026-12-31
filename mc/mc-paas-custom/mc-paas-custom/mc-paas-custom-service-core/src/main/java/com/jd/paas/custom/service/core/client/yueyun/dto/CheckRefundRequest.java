package com.jd.paas.custom.service.core.client.yueyun.dto;

import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * @Author penghaiqing3
 * @Date 2025/3/13 10:30
 * @Desc 检验trade
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class CheckRefundRequest {
    private long mallId;
    private String tradeNo;
}
