package com.jd.mallcoo.mp.common.client.discountcore.dto.response;

import lombok.Data;

/**
 * 优惠设置信息
 * 对应 C#: Mc.Park.DiscountCore.ContractModel.DiscountSettingInfo
 */
@Data
public class DiscountSettingInfo {

    /**
     * 优惠名称
     */
    private String discountName;

    /**
     * 排序记录/标识
     */
    private String orderRecord;

    /**
     * 回跳URL
     */
    private String backUrl;

    /**
     * 是否标准规则
     */
    private Boolean isStandard;

    /**
     * 是否开启
     */
    private Boolean isOpen;

    /**
     * 状态
     */
    private Integer status;
}