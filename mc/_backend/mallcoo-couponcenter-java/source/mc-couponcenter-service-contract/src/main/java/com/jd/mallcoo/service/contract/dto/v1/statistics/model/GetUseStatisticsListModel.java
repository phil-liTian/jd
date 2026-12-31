package com.jd.mallcoo.service.contract.dto.v1.statistics.model;

import com.jd.mallcoo.service.contract.dto.v1.statistics.entity.GetUseStatisticsList_Out;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import java.util.List;

@ApiModel("获取券核销统计列表（分页，支持按照券名称来查询） 出参")
public class GetUseStatisticsListModel {
    @ApiModelProperty(value="实体集合", required=false)
    private List<GetUseStatisticsList_Out> GetUseStatisticsOutList;

    public List<GetUseStatisticsList_Out> getGetUseStatisticsOutList() { return GetUseStatisticsOutList; }
    public void setGetUseStatisticsOutList(List<GetUseStatisticsList_Out> GetUseStatisticsOutList) { this.GetUseStatisticsOutList = GetUseStatisticsOutList; }
}