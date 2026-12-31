package com.jd.mallcoo.service.contract.dto.v1.querycvr.param;

import java.util.List;

import com.jd.mallcoo.service.contract.dto.v1.querycvr.entity.CVRSearch;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

@ApiModel("通过商场ID+券模板ID查询券模板接口 入参")
public class CVRByMallIDAndIDsParam {
    @ApiModelProperty(value = "需要查询的券模板入参集合", required = false)
    private List<CVRSearch> CVRSearchList;

    public List<CVRSearch> getCVRSearchList() {
        return CVRSearchList;
    }

    public void setCVRSearchList(List<CVRSearch> CVRSearchList) {
        this.CVRSearchList = CVRSearchList;
    }
}


