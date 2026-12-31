package com.jd.mallcoo.service.contract.dto.v1.statistics.model;

import com.jd.mallcoo.service.contract.dto.v1.statistics.entity.GetUseDetailList_Out;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import java.util.List;

@ApiModel("核销明细列表 分页，按核销时间倒叙排列 出参")
public class GetUseDetailListModel {
    @ApiModelProperty(value="实体集合", required=false)
    private List<GetUseDetailList_Out> GetUseDetailOutList;

    public List<GetUseDetailList_Out> getGetUseDetailOutList() { return GetUseDetailOutList; }
    public void setGetUseDetailOutList(List<GetUseDetailList_Out> GetUseDetailOutList) { this.GetUseDetailOutList = GetUseDetailOutList; }
}