package com.jd.mallcoo.crm.contract.request;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

@ApiModel(value="根据商场id列表和商户id列表查询商户列表")
public class GetShopListByMallIdsRequest {
    @ApiModelProperty(value = "商场id列表")
    private List<Long> mallIds;
    @ApiModelProperty(value = "商户id列表")
    private List<Long> shopIds;

    public List<Long> getMallIds() {
        return mallIds;
    }

    public void setMallIds(List<Long> mallIds) {
        this.mallIds = mallIds;
    }

    public List<Long> getShopIds() {
        return shopIds;
    }

    public void setShopIds(List<Long> shopIds) {
        this.shopIds = shopIds;
    }
}
