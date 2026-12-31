package com.jd.mallcoo.service.contract.dto.v1.statistics.model;

import com.jd.mallcoo.service.contract.dto.v1.statistics.entity.GetSendStatisticsList_Out;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import java.util.List;

@ApiModel("获取券发放统计列表 出参")
public class GetSendStatisticsListModel {
    @ApiModelProperty(value="券发放统计信息列表", required=false)
    private List<GetSendStatisticsList_Out> GetSendStatisticsOutList;

    public List<GetSendStatisticsList_Out> getGetSendStatisticsOutList() { return GetSendStatisticsOutList; }
    public void setGetSendStatisticsOutList(List<GetSendStatisticsList_Out> GetSendStatisticsOutList) { this.GetSendStatisticsOutList = GetSendStatisticsOutList; }
}