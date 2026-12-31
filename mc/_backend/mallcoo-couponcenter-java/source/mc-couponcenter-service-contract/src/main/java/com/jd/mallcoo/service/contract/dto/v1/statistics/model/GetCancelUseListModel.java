package com.jd.mallcoo.service.contract.dto.v1.statistics.model;

import com.jd.mallcoo.service.contract.dto.v1.statistics.entity.GetCancelUseList_Out;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import java.util.List;

@ApiModel("撤销核销记录列表（分页） 出参")
public class GetCancelUseListModel {
    @ApiModelProperty(value="实体", required=false)
    private List<GetCancelUseList_Out> GetCancelUseOutList;

    public List<GetCancelUseList_Out> getGetCancelUseOutList() { return GetCancelUseOutList; }
    public void setGetCancelUseOutList(List<GetCancelUseList_Out> GetCancelUseOutList) { this.GetCancelUseOutList = GetCancelUseOutList; }
}