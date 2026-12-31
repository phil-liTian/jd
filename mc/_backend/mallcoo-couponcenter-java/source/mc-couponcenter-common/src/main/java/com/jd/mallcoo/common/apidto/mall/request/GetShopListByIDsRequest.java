package com.jd.mallcoo.common.apidto.mall.request;

import java.util.List;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 根据商户ID集合获取其对应的商户基本信息 入参
 */
@ApiModel("根据商户ID集合获取其对应的商户基本信息 入参")
public class GetShopListByIDsRequest {

    @ApiModelProperty(value = "商户ID集合", required = false)
    private List<Long> shopIds;

    @ApiModelProperty(value = "商场ID", required = false)
    private long MallID;

    public GetShopListByIDsRequest() {
    }

    public List<Long> getShopIds() {
        return shopIds;
    }

    public void setShopIds(List<Long> shopIds) {
        this.shopIds = shopIds;
    }

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long MallID) {
        this.MallID = MallID;
    }
}
