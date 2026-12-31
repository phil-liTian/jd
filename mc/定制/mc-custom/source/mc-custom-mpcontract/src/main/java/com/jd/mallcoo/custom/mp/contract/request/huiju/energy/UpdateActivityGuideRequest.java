package com.jd.mallcoo.custom.mp.contract.request.huiju.energy;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

public class UpdateActivityGuideRequest extends BaseMallIDRequest {

    @ApiModelProperty(value = "活动攻略")
    private String activityGuide;

    public String getActivityGuide() {
        return activityGuide;
    }

    public void setActivityGuide(String activityGuide) {
        this.activityGuide = activityGuide;
    }
}
