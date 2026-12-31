package com.jd.mallcoo.custom.contract.dto.receipt;


import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 小票活动响应
 */
@ApiModel(value = "小票活动响应")
public class ReceiptActivityResponse {

    @ApiModelProperty(value = "活动ID")
    private long id;

    @ApiModelProperty(value = "活动名称")
    private String activityName;


    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public String getActivityName() {
        return activityName;
    }

    public void setActivityName(String activityName) {
        this.activityName = activityName;
    }
}
