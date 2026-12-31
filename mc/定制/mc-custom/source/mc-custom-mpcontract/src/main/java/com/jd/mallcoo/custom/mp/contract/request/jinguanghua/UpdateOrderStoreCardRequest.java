package com.jd.mallcoo.custom.mp.contract.request.jinguanghua;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.mp.contract.response.jinguanghua.CardCategoryModel;
import com.jd.mallcoo.custom.mp.contract.response.jinguanghua.TopImageModel;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

public class UpdateOrderStoreCardRequest extends BaseMallIDRequest {

    @ApiModelProperty(value = "订单集合字符串")
    private String orderNo;

    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
    }
}
