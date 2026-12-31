package com.jd.paas.custom.api.core.client.yueyun.dto;

import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * @Author penghaiqing3
 * @Date 2025/3/13 20:46
 * @Desc TODO
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class TradeScoreRequest {
    /**
     * 订单号
     */
    private String orderNo;

    /**
     * 会员卡号
     */
    private String cardNo;
}
