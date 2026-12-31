package com.jd.mallcoo.mp.common.client.discountcore.dto.response;

import lombok.Data;

/**
 * 设置优惠设置信息响应
 * 对应 C#: Mc.Park.DiscountCore.ContractModel.SetDSInfoResponse
 */
@Data
public class SetDSInfoResponse {

    /**
     * 响应码
     * 1: 成功
     */
    private Integer code;

    /**
     * 响应消息
     */
    private String message;
}