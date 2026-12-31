package com.jd.mallcoo.custom.contract.dto.sanlitun;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;

/**
 * @author jiangzhiwei15
 */
public class CombineOrderInfoParam extends BaseMallIDRequest {
    /**
     * 支付单或退款单ID
     */
    private String orderId;

    public String getOrderId() {
        return orderId;
    }

    public void setOrderId(String orderId) {
        this.orderId = orderId;
    }

    @Override
    public String validate() {
        return null;
    }
}
