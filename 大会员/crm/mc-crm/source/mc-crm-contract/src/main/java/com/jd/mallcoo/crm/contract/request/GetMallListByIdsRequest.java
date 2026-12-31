package com.jd.mallcoo.crm.contract.request;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

@ApiModel(value="根据ids查询商场列表")
public class GetMallListByIdsRequest {
    @ApiModelProperty(value = "商场id列表")
    private List<Long> mallIds;

    public List<Long> getMallIds() {
        return mallIds;
    }

    public void setMallIds(List<Long> mallIds) {
        this.mallIds = mallIds;
    }
}
