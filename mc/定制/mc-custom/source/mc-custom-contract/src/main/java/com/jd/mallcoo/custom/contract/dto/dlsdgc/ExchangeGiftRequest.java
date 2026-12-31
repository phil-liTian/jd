package com.jd.mallcoo.custom.contract.dto.dlsdgc;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotNull;

/**
 * @author liuxiaoqing45
 * @date 2022-03-10
 */
public class ExchangeGiftRequest extends BaseMallIDRequest {

    @ApiModelProperty(value = "GiftID")
    @NotNull(message = "礼品ID不能为空！")
    @JsonProperty("GiftID")
    private long giftId;

    public long getGiftId() {
        return giftId;
    }

    public void setGiftId(long giftId) {
        this.giftId = giftId;
    }
    @ApiModelProperty(value = "Bonus")
    @NotNull(message = "积分不能为空！")
    @JsonProperty("Bonus")
    private long bonus;

    @ApiModelProperty(value = "ActivityID")
    @NotNull(message = "活动ID不能为空！")
    @JsonProperty("ActivityID")
    private  long activityId;

    public long getBonus() {
        return bonus;
    }

    public void setBonus(long bonus) {
        this.bonus = bonus;
    }

    public long getActivityId() {
        return activityId;
    }

    public void setActivityId(long activityId) {
        this.activityId = activityId;
    }
}
