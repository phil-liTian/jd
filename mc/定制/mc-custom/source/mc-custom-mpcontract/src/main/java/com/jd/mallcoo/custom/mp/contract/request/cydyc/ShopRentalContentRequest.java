package com.jd.mallcoo.custom.mp.contract.request.cydyc;

import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;

public class ShopRentalContentRequest extends BasePageRequest {

    @ApiModelProperty(value = "标题名称")
    private String title;

    @ApiModelProperty(value = "分类ID")
    private Integer configID;

    @ApiModelProperty(value = "展示时间 开始")
    private String timeStart;

    @ApiModelProperty(value = "展示时间 结束")
    private String timeEnd;

    @Override
    public String validate() {
        if (getMallID() == null) {
            return "请携带商场ID";
        }
        return null;
    }

    public String getTitle() {
        return title;
    }

    public void setTitle(String title) {
        this.title = title;
    }

    public Integer getConfigID() {
        return configID;
    }

    public void setConfigID(Integer configID) {
        this.configID = configID;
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
