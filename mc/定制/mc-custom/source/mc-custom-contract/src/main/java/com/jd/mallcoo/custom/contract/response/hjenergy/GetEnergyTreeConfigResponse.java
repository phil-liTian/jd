package com.jd.mallcoo.custom.contract.response.hjenergy;

import io.swagger.annotations.ApiModelProperty;

import java.util.List;

public class GetEnergyTreeConfigResponse {

    @ApiModelProperty(value = "树苗及奖励配置")
    private List<TreeSaplingModelDto> treeSaplingModelList;

    public List<TreeSaplingModelDto> getTreeSaplingModelList() {
        return treeSaplingModelList;
    }

    public void setTreeSaplingModelList(List<TreeSaplingModelDto> treeSaplingModelList) {
        this.treeSaplingModelList = treeSaplingModelList;
    }
}
