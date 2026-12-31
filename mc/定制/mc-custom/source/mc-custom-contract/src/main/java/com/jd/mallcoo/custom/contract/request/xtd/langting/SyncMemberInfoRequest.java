package com.jd.mallcoo.custom.contract.request.xtd.langting;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2023-04-12
 */
public class SyncMemberInfoRequest extends BaseUserIdRequest {

    @ApiModelProperty(value = "朗廷用户")
    private String ltToken;

    public String getLtToken() {
        return ltToken;
    }

    public void setLtToken(String ltToken) {
        this.ltToken = ltToken;
    }

    @ApiModelProperty(value = "活动ID")
    private String activityId;

    public String getActivityId() {
        return activityId;
    }

    public void setActivityId(String activityId) {
        this.activityId = activityId;
    }
}
