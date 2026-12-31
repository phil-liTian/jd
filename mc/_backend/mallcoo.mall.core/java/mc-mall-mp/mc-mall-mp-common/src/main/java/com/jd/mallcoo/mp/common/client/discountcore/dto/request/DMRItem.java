package com.jd.mallcoo.mp.common.client.discountcore.dto.request;

import lombok.Data;

/**
 * 优惠设置项
 * 对应 C#: Mc.Park.DiscountCore.ContractModel.DMRItem
 */
@Data
public class DMRItem {

    /**
     * 排序记录/标识
     */
    private String orderRecord;

    /**
     * 是否开启
     */
    private Boolean isOpen;
}