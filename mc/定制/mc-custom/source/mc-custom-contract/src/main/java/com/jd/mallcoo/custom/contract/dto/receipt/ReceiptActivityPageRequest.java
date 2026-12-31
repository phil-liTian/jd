package com.jd.mallcoo.custom.contract.dto.receipt;

import com.jd.mallcoo.custom.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 分页查询小票活动
 */
@ApiModel(value = "小票活动分页查询请求")
public class ReceiptActivityPageRequest extends BasePageRequest {
    @ApiModelProperty(value = "活动名称，支持模糊查询")
    private String activityName;

    public String getActivityName() {
        return activityName;
    }

    public void setActivityName(String activityName) {
        this.activityName = activityName;
    }
}
