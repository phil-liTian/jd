package com.jd.mallcoo.common.apidto.mall.request;

import java.util.List;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 商户配置 传入Model
 */
@ApiModel("商户配置 传入Model")
public class GetShopConfigRequest {

    @ApiModelProperty(value = "商场ID", required = false)
    private long MallID;

    @ApiModelProperty(value = "商户ID集合", required = false)
    private List<Long> ShopIDList;

    public GetShopConfigRequest() {
    }

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long MallID) {
        this.MallID = MallID;
    }

    public List<Long> getShopIDList() {
        return ShopIDList;
    }

    public void setShopIDList(List<Long> ShopIDList) {
        this.ShopIDList = ShopIDList;
    }
}
