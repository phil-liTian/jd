package com.jd.mallcoo.service.contract.dto.v1.querycvr.model;

import com.jd.mallcoo.service.contract.dto.v1.querycvr.entity.CVRByMallIDAndIDs;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

/**
 * 通过商场ID+券模板ID查询券模板接口 回参
 */
@ApiModel("通过商场ID+券模板ID查询券模板接口 回参")
public class CVRByMallIDAndIDsModel {
    @ApiModelProperty(value = "券模板列表", required = false)
    private List<CVRByMallIDAndIDs> CVRModelList;

    public List<CVRByMallIDAndIDs> getCVRModelList() {
        return CVRModelList;
    }

    public void setCVRModelList(List<CVRByMallIDAndIDs> CVRModelList) {
        this.CVRModelList = CVRModelList;
    }
}
