package com.jd.mallcoo.service.contract.dto.v1.querycoupon.model;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 渠道信息
 */
@ApiModel("渠道信息")
public class QueryPutInChannelModel {

    @ApiModelProperty(value = "投放渠道ID", required = false)
    private long ID;

    @ApiModelProperty(value = "渠道编号", required = false)
    private String ChannelNo;

    @ApiModelProperty(value = "渠道名称", required = false)
    private String Name;

    @ApiModelProperty(value = "枚举渠道值", required = false)
    private int ChannelEnumValue;

    public long getID() {
        return ID;
    }

    public void setID(long ID) {
        this.ID = ID;
    }

    public String getChannelNo() {
        return ChannelNo;
    }

    public void setChannelNo(String channelNo) {
        ChannelNo = channelNo;
    }

    public String getName() {
        return Name;
    }

    public void setName(String name) {
        Name = name;
    }

    public int getChannelEnumValue() {
        return ChannelEnumValue;
    }

    public void setChannelEnumValue(int channelEnumValue) {
        ChannelEnumValue = channelEnumValue;
    }
}
