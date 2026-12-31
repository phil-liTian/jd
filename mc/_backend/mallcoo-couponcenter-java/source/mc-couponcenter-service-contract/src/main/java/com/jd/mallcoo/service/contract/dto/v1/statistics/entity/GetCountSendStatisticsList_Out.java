package com.jd.mallcoo.service.contract.dto.v1.statistics.entity;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

@ApiModel("券发放统计数量（分页，每日/每月 数量统计） 实体")
public class GetCountSendStatisticsList_Out {
    @ApiModelProperty(value="所属日期（每日：yyyy-MM-dd，每月：yyyy-MM）", required=false)
    private String DateString;

    @ApiModelProperty(value="发券量", required=false)
    private long SendCount;

    @ApiModelProperty(value="核销量（预留，暂为0）", required=false)
    private long VeriCount;

    public String getDateString() { return DateString; }
    public void setDateString(String DateString) { this.DateString = DateString; }

    public long getSendCount() { return SendCount; }
    public void setSendCount(long SendCount) { this.SendCount = SendCount; }

    public long getVeriCount() { return VeriCount; }
    public void setVeriCount(long VeriCount) { this.VeriCount = VeriCount; }
}