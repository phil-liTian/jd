package com.jd.mallcoo.custom.contract.dto.yidigang;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;

import cn.hutool.core.util.StrUtil;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import io.swagger.annotations.ApiModelProperty;

public class ChangebindCardNoRequest extends BaseUserIdRequest {

    @ApiModelProperty(value = "车牌号")
    private String cardNo;


//
//    @ApiModelProperty(value = "类型：1绑定，2解绑")
//    private int type;
    @ApiModelProperty(value = "订单id绑定时需要提供")
    private long orderId;

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }



//    public int getType() {
//        return type;
//    }
//
//    public void setType(int type) {
//        this.type = type;
//    }

    public long getOrderId() {
        return orderId;
    }

    public void setOrderId(long orderId) {
        this.orderId = orderId;
    }

    @Override
    public String validate() {
        if (getUserId() <= 0) {
            return "用户id错误";
        }
        if (StrUtil.isEmpty(cardNo)) {
            return "车牌不能为空";
        }
//        if (type <= 0 || type > 2) {
//            return "类型错误";
//        }
        return super.validate();
    }

}