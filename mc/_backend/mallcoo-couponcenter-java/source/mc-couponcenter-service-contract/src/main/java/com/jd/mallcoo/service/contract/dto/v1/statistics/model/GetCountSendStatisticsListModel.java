package com.jd.mallcoo.service.contract.dto.v1.statistics.model;

import com.jd.mallcoo.service.contract.dto.v1.statistics.entity.GetCountSendStatisticsList_Out;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import java.util.List;

@ApiModel("券发放统计数量（分页，每日/每月 数量统计） 出参")
public class GetCountSendStatisticsListModel {
    @ApiModelProperty(value="券模板ID", required=false)
    private long CVRID;

    @ApiModelProperty(value="券模板名", required=false)
    private String Name;

    @ApiModelProperty(value="副标题", required=false)
    private String Subtitle;

    @ApiModelProperty(value="券类别（枚举类型: CardVoucherType）", required=false)
    private int Type;

    @ApiModelProperty(value="总发券量", required=false)
    private long TotalCount;

    @ApiModelProperty(value="集合实体", required=false)
    private List<GetCountSendStatisticsList_Out> GetCountSendStatisticsOutList;

    public long getCVRID() { return CVRID; }
    public void setCVRID(long CVRID) { this.CVRID = CVRID; }

    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }

    public String getSubtitle() { return Subtitle; }
    public void setSubtitle(String Subtitle) { this.Subtitle = Subtitle; }

    public int getType() { return Type; }
    public void setType(int Type) { this.Type = Type; }

    public long getTotalCount() { return TotalCount; }
    public void setTotalCount(long TotalCount) { this.TotalCount = TotalCount; }

    public List<GetCountSendStatisticsList_Out> getGetCountSendStatisticsOutList() { return GetCountSendStatisticsOutList; }
    public void setGetCountSendStatisticsOutList(List<GetCountSendStatisticsList_Out> GetCountSendStatisticsOutList) { this.GetCountSendStatisticsOutList = GetCountSendStatisticsOutList; }
}