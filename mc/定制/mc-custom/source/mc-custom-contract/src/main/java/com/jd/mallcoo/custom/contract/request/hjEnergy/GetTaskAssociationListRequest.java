package com.jd.mallcoo.custom.contract.request.hjEnergy;

import com.jd.mallcoo.custom.contract.base.IdRequest;
import io.swagger.annotations.ApiModelProperty;

public class GetTaskAssociationListRequest extends IdRequest {
    @ApiModelProperty(value = "类型：0 全部； 1：未获得； 2 已获得；")
    private int type;

    public int getType() {
        return type;
    }

    public void setType(int type) {
        this.type = type;
    }
}
