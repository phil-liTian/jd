package com.jd.mallcoo.common.apidto.mall.response;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import java.util.List;

/**
 * 根据商户ID集合获取其对应的商户列表 Model
 */
@ApiModel("根据商户ID集合获取其对应的商户列表 Model")
public class GetBatchShopsResModel {

    @ApiModelProperty(value = "商场ID", required = false)
    private long MallID;

    @ApiModelProperty(value = "商场名", required = false)
    private String MallName;

    @ApiModelProperty(value = "商户集合", required = false)
    private List<GetBatchShopInfo> ShopList;

    public GetBatchShopsResModel() {
    }

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long MallID) {
        this.MallID = MallID;
    }

    public String getMallName() {
        return MallName;
    }

    public void setMallName(String MallName) {
        this.MallName = MallName;
    }

    public List<GetBatchShopInfo> getShopList() {
        return ShopList;
    }

    public void setShopList(List<GetBatchShopInfo> ShopList) {
        this.ShopList = ShopList;
    }
}