package com.jd.mallcoo.custom.contract.dto.sanlitun;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import lombok.Data;

/**
 * @author jiangzhiwei15
 */
public class OrderStateQueryRequest extends BaseMallIDRequest {
    /**
     * 订单号
     */
    private  String OrderNo;

    public String getOrderNo() {
        return OrderNo;
    }

    public void setOrderNo(String orderNo) {
        OrderNo = orderNo;
    }


    //mallId

}
