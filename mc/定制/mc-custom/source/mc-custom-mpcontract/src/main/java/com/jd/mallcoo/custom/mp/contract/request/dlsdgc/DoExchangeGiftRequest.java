package com.jd.mallcoo.custom.mp.contract.request.dlsdgc;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotNull;

/**
 * @author liuxiaoqing45
 * @date 2022-03-10
 */
public class DoExchangeGiftRequest extends BaseMallIDRequest {

    @ApiModelProperty(value = "手机号")
    @JsonProperty("Mobile")
    private String mobile;

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    @ApiModelProperty(value = "卡号")
    @JsonProperty("CardNO")
    private String cardNO;

    public String getCardNO() {
        return cardNO;
    }

    public void setCardNO(String cardNO) {
        this.cardNO = cardNO;
    }

    @ApiModelProperty(value = "GiftID")
    @NotNull(message = "礼品ID不能为空！")
    @JsonProperty("GiftID")
    private Long giftId;

    public Long getGiftId() {
        return giftId;
    }

    public void setGiftId(Long giftId) {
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
