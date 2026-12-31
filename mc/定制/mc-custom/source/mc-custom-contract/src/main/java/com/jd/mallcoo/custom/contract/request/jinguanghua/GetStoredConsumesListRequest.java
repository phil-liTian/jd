package com.jd.mallcoo.custom.contract.request.jinguanghua;

import com.jd.mallcoo.custom.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;

public class GetStoredConsumesListRequest extends BasePageRequest {

    @ApiModelProperty(value = "用户id",name = "userId")
    private long userId;

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    @ApiModelProperty(value = "猫酷方唯一订单编号(订单号_张数)")
    private String tradeNo;

    @ApiModelProperty(value = "储值卡号")
    private String storeCardNo;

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

}
