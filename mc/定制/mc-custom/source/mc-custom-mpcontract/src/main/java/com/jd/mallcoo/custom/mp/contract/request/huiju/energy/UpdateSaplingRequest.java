package com.jd.mallcoo.custom.mp.contract.request.huiju.energy;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.mp.contract.base.ShopInfoDto;
import com.jd.mallcoo.custom.mp.contract.response.hjenergy.TreeSaplingModelDto;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

public class UpdateSaplingRequest extends BaseMallIDRequest {

    @ApiModelProperty(value = "树苗及奖励配置")
    private List<TreeSaplingModelDto> treeSaplingModelList;

    public List<TreeSaplingModelDto> getTreeSaplingModelList() {
        return treeSaplingModelList;
    }

    public void setTreeSaplingModelList(List<TreeSaplingModelDto> treeSaplingModelList) {
        this.treeSaplingModelList = treeSaplingModelList;
    }
}
