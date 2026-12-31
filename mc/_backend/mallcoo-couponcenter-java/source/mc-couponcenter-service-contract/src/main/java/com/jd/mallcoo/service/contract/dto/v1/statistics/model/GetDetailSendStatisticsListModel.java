package com.jd.mallcoo.service.contract.dto.v1.statistics.model;

import com.jd.mallcoo.service.contract.dto.v1.statistics.entity.GetDetailSendStatisticsList_Out;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import java.util.List;
import java.util.Map;

@ApiModel("券发放统计明细（分页，每日发放明细） 出参")
public class GetDetailSendStatisticsListModel {
    @ApiModelProperty(value="券发放统计明细 实体 key：所属日期 value：该所属日期下对应的发放券集合", required=false)
    private Map<String, List<GetDetailSendStatisticsList_Out>> GetDetailSendStatisticsDic;

    public Map<String, List<GetDetailSendStatisticsList_Out>> getGetDetailSendStatisticsDic() { return GetDetailSendStatisticsDic; }
    public void setGetDetailSendStatisticsDic(Map<String, List<GetDetailSendStatisticsList_Out>> GetDetailSendStatisticsDic) { this.GetDetailSendStatisticsDic = GetDetailSendStatisticsDic; }
}