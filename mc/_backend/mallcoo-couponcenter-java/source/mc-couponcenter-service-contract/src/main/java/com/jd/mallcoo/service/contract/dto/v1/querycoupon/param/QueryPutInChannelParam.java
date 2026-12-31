package com.jd.mallcoo.service.contract.dto.v1.querycoupon.param;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 查询投放渠道数据
 */
@ApiModel("查询投放渠道数据")
public class QueryPutInChannelParam {
    @ApiModelProperty(value = "渠道值", required = true)
    private int ChannelEnumValue;

    public int getChannelEnumValue() {
        return ChannelEnumValue;
    }

    public void setChannelEnumValue(int ChannelEnumValue) {
        this.ChannelEnumValue = ChannelEnumValue;
    }
}
