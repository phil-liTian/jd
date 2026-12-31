package com.jd.mallcoo.custom.contract.request.jinguanghua;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import io.swagger.annotations.ApiModelProperty;

public class StoredCardRefundRequest extends BaseUserIdRequest {

    @ApiModelProperty(value = "猫酷方唯一订单编号(订单号_张数)")
    private String tradeNo;

    @ApiModelProperty(value = "储值卡号")
    private String storeCardNo;

    /**
     * 1：退款申请-后台审核 2:直接退款
     */
    private int refundType=1;

    public String getTradeNo() {
        return tradeNo;
    }

    public void setTradeNo(String tradeNo) {
        this.tradeNo = tradeNo;
    }

    public String getStoreCardNo() {
        return storeCardNo;
    }

    public void setStoreCardNo(String storeCardNo) {
        this.storeCardNo = storeCardNo;
    }

    public int getRefundType() {
        return refundType;
    }

    public void setRefundType(int refundType) {
        this.refundType = refundType;
    }
}
