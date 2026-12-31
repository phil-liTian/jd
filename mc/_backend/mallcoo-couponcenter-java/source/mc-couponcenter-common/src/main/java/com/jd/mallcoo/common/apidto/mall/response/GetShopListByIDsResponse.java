package com.jd.mallcoo.common.apidto.mall.response;

import java.util.List;

import com.jd.mallcoo.common.apidto.mall.entity.GetShopListByIDs;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 根据商户ID集合获取其对应的商户基本信息 出参
 */
@ApiModel("根据商户ID集合获取其对应的商户基本信息 出参")
public class GetShopListByIDsResponse {

    @ApiModelProperty(value = "商场ID", required = false)
    private long MallID;

    @ApiModelProperty(value = "商户集合", required = false)
    private List<GetShopListByIDs> ShopList;

    public GetShopListByIDsResponse() {
    }

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long MallID) {
        this.MallID = MallID;
    }

    public List<GetShopListByIDs> getShopList() {
        return ShopList;
    }

    public void setShopList(List<GetShopListByIDs> ShopList) {
        this.ShopList = ShopList;
    }
}
