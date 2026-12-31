package com.jd.mallcoo.service.contract.dto.v1.putin.param;

import java.util.List;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 根据投放ID集合，获取对应的投放信息集合 入参
 */
@ApiModel("根据投放ID集合，获取对应的投放信息集合 入参")
public class GetPutListByIDsParam {

    @ApiModelProperty(value = "集团ID【集团业务必填，否则请勿传入】", required = false)
    private long GroupID;

    @ApiModelProperty(value = "商场ID【商场业务必填，集团业务请勿传入】", required = false)
    private long MallID;

    @ApiModelProperty(value = "投放ID集合", required = false)
    private List<Long> PICMIDList;

    public long getGroupID() {
        return GroupID;
    }

    public void setGroupID(long groupID) {
        GroupID = groupID;
    }

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long mallID) {
        MallID = mallID;
    }

    public List<Long> getPICMIDList() {
        return PICMIDList;
    }

    public void setPICMIDList(List<Long> PICMIDList) {
        this.PICMIDList = PICMIDList;
    }
}
