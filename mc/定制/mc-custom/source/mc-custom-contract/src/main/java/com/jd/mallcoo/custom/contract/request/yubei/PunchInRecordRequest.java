package com.jd.mallcoo.custom.contract.request.yubei;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2022-06-08
 */
public class PunchInRecordRequest extends BasePageRequest {

    /**
     * 活动ID
     */
    @ApiModelProperty(value = "活动ID",name = "ActivityId")
    @JsonProperty("ActivityId")
    private Long activityId;
    /**
     * 是否是我的打卡
     */
    @ApiModelProperty(value = "是否是我的打卡",name = "IsMyPunchIn")
    @JsonProperty("IsMyPunchIn")
    private boolean isMyPunchIn;

    public Long getActivityId() {
        return activityId;
    }

    public void setActivityId(Long activityId) {
        this.activityId = activityId;
    }

    public boolean isMyPunchIn() {
        return isMyPunchIn;
    }

    public void setMyPunchIn(boolean myPunchIn) {
        isMyPunchIn = myPunchIn;
    }
}
