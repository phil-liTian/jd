package com.jd.mallcoo.common.apidto.mall.request;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 获取商场配置请求
 */
@ApiModel("获取商场配置请求")
public class GetMallConfigRequest {

    @ApiModelProperty(value = "商场ID", required = false)
    private long MallID;

    public GetMallConfigRequest() {
    }

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long MallID) {
        this.MallID = MallID;
    }
}
