package com.jd.mallcoo.service.contract.dto.v1.lifecycle.model;

import com.jd.mallcoo.service.contract.dto.v1.lifecycle.entity.GetListByIDOrVCode_Out;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import java.util.List;

/**
 * 根据券ID或VCode获取其对应的所有生命周期的列表 出参
 */
@ApiModel("根据券ID或VCode获取其对应的所有生命周期的列表 出参")
public class GetListByIDOrVCodeModel {

    @ApiModelProperty(value = "实体集合", required = false)
    private List<GetListByIDOrVCode_Out> GetListByIDOrVCodeList;

    public List<GetListByIDOrVCode_Out> getGetListByIDOrVCodeList() {
        return GetListByIDOrVCodeList;
    }

    public void setGetListByIDOrVCodeList(List<GetListByIDOrVCode_Out> getListByIDOrVCodeList) {
        GetListByIDOrVCodeList = getListByIDOrVCodeList;
    }
}
