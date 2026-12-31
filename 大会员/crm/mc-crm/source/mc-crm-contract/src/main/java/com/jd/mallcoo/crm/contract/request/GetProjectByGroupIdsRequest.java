package com.jd.mallcoo.crm.contract.request;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotNull;
import java.util.List;

@ApiModel(value="查询集团包含两个及以上项目")
public class GetProjectByGroupIdsRequest {
    @ApiModelProperty(value = "集团id列表")
    @NotNull
    private List<Long> groupIds;

    public List<Long> getGroupIds() {
        return groupIds;
    }

    public void setGroupIds(List<Long> groupIds) {
        this.groupIds = groupIds;
    }
}
