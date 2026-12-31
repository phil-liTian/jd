package com.jd.mallcoo.custom.mp.contract.request.xtd.styleinvitenew;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;

/**
 * @author liuxiaoqing45
 * @date 2022-11-21
 */
public class InviteNewActivityCouponListRequest extends BasePageRequest {
    @JsonProperty(value = "ShopId")
    private Long shopId;

    public Long getShopId() {
        return shopId;
    }

    public void setShopId(Long shopId) {
        this.shopId = shopId;
    }

    /**
     * 券名称
     */
    @JsonProperty(value = "CouponName")
     private String couponName;
    /**
     * 状态
     * -1:删除
     * 0：冻结
     * 1:正常
     */
    @JsonProperty(value = "Status")
    private Integer status;
    /**
     * 活动ID
     */
    @JsonProperty(value = "ActivityId")
    private int activityId;

    public String getCouponName() {
        return couponName;
    }

    public void setCouponName(String couponName) {
        this.couponName = couponName;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public int getActivityId() {
        return activityId;
    }

    public void setActivityId(int activityId) {
        this.activityId = activityId;
    }
}
