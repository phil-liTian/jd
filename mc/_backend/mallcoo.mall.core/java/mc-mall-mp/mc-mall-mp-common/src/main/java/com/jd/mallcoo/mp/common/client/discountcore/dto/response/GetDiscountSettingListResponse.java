package com.jd.mallcoo.mp.common.client.discountcore.dto.response;

import lombok.Data;
import java.util.List;

/**
 * 获取优惠设置列表响应
 * 对应 C#: Mc.Park.DiscountCore.ContractModel.GetDiscountSettingListResponse
 */
@Data
public class GetDiscountSettingListResponse {

    /**
     * 响应码
     * 1: 成功
     */
    private Integer code;

    /**
     * 响应消息
     */
    private String message;

    /**
     * 优惠设置数据列表
     */
    private List<DiscountSettingInfo> data;
}