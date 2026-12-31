package com.jd.mallcoo.custom.contract.request.xtd.styleinvitenew;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2022-11-18
 */
public class ReceiveCouponRequest extends BaseMallIDRequest {
    /**
     * 活动ID
     */
    @ApiModelProperty(value = "活动ID",name = "ActivityId")
    @JsonProperty("ActivityId")
    private long activityId;

    /**
     *商户&券ID
     */
    @JsonProperty(value = "ActivityCouponId")
    @ApiModelProperty(value = "活动ID",name = "ActivityCouponId")
    private long activityCouponId;

    /**
     * 分享唯一编号
     */
    @JsonProperty(value = "ShareNo")
    @ApiModelProperty(value = "分享唯一编号",name = "ShareNo")
    private String shareNo;

    public long getActivityId() {
        return activityId;
    }

    public void setActivityId(long activityId) {
        this.activityId = activityId;
    }

    public long getActivityCouponId() {
        return activityCouponId;
    }

    public void setActivityCouponId(long activityCouponId) {
        this.activityCouponId = activityCouponId;
    }

    public String getShareNo() {
        return shareNo;
    }

    public void setShareNo(String shareNo) {
        this.shareNo = shareNo;
    }
}
