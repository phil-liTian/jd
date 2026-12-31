package com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.param;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

@ApiModel("校验VCode入参")
public class CheckVCodeParam {

    @ApiModelProperty(value = "VCode", required = true)
    private String VCode;

    @ApiModelProperty(value = "商场ID", required = true)
    private long MallID;

    @ApiModelProperty(value = "商户ID", required = true)
    private long ShopID;

    @ApiModelProperty(value = "核销来源（如果传入，则会做“券适用业务渠道检查”，请所有调用此接口的业务都加上）(CouponChangeChannelV2枚举)", required = false)
    private Integer ChangeChannel;

    public String getVCode() {
        return VCode;
    }

    public void setVCode(String vCode) {
        VCode = vCode;
    }

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long mallID) {
        MallID = mallID;
    }

    public long getShopID() {
        return ShopID;
    }

    public void setShopID(long shopID) {
        ShopID = shopID;
    }

    public Integer getChangeChannel() {
        return ChangeChannel;
    }

    public void setChangeChannel(Integer changeChannel) {
        ChangeChannel = changeChannel;
    }
}
