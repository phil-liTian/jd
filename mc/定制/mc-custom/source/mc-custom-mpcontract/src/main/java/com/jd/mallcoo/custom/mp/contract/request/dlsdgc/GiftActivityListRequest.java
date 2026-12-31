package com.jd.mallcoo.custom.mp.contract.request.dlsdgc;

import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;

public class GiftActivityListRequest extends BasePageRequest {

    @ApiModelProperty(value = "活动名称")
    private String name;

    @ApiModelProperty(value = "活动时间 开始")
    private String timeStart;

    @ApiModelProperty(value = "活动时间 结束")
    private String timeEnd;

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getTimeStart() {
        return timeStart;
    }

    public void setTimeStart(String timeStart) {
        this.timeStart = timeStart;
    }

    public String getTimeEnd() {
        return timeEnd;
    }

    public void setTimeEnd(String timeEnd) {
        this.timeEnd = timeEnd;
    }

}
