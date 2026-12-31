package com.jd.mallcoo.mp.common.client.discountcore.dto.request;

import lombok.Data;

/**
 * 获取优惠设置列表请求
 * 对应 C#: Mc.Park.DiscountCore.ContractModel.GetDiscountSettingListRequest
 */
@Data
public class GetDiscountSettingListRequest {

    /**
     * 商场ID
     */
    private Long mallID;

    /**
     * 业务类型
     * 1: 停车优惠
     * 2: 积分抵扣
     * 3: 券优惠规则
     */
    private Integer busiType;

    /**
     * 业务ID
     */
    private String busiID;

    /**
     * 是否开启
     */
    private Boolean isOpen;
}