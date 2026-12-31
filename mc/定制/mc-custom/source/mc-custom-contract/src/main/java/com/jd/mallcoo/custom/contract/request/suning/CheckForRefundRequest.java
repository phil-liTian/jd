package com.jd.mallcoo.custom.contract.request.suning;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;

/**
 * @author : penghaiqing3
 * @date : 2024/6/7 15:59
 * @desc : 文件描述
 */
public class CheckForRefundRequest extends BaseMallIDRequest {
    /**
     * 订单号
     */
    private String orderNo;

    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
    }
}
