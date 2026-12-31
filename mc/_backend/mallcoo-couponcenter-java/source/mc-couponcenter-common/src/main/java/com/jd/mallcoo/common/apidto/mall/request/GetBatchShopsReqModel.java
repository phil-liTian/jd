package com.jd.mallcoo.common.apidto.mall.request;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import java.util.List;

/**
 * 根据Mall IDs，Shop IDs获取其对应的商户基本信息 请求模型
 */
public class GetBatchShopsReqModel {

    private List<Long> shopIds;

    private long MallID;

    public GetBatchShopsReqModel() {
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