package com.jd.mallcoo.custom.contract.dto.shangjia;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

public class ParkBindPlateNoRequest extends BaseUserIdRequest {

    @ApiModelProperty(value = "车牌号列表")
    private List<ParkBindPlateNoModel> plateNoModels;

    public List<ParkBindPlateNoModel> getPlateNoModels() {
        return plateNoModels;
    }

    public void setPlateNoModels(List<ParkBindPlateNoModel> plateNoModels) {
        this.plateNoModels = plateNoModels;
    }

}
