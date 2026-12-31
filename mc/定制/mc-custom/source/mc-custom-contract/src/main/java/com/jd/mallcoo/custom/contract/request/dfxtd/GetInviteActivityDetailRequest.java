package com.jd.mallcoo.custom.contract.request.dfxtd;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import io.swagger.annotations.ApiModelProperty;

public class GetInviteActivityDetailRequest extends BaseUserIdRequest {

    @ApiModelProperty(value = "活动编号")
    private String activityNo;

    public String getActivityNo() {
        return activityNo;
    }

    public void setActivityNo(String activityNo) {
        this.activityNo = activityNo;
    }
}
