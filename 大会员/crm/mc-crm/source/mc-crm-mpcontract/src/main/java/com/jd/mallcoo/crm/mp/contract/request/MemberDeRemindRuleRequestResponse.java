package com.jd.mallcoo.crm.mp.contract.request;

import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.Min;
import java.time.LocalTime;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-09
 */
public class MemberDeRemindRuleRequestResponse {
    /**
     * 降级前多少天
     */
    @Min(0)
    @ApiModelProperty(value = "降级前多少天")
    private Long dayNum;
    /**
     * 降级时间
     */
    @ApiModelProperty(value = "降级时间")
    private LocalTime times;

    public Long getDayNum() {
        return dayNum;
    }

    public void setDayNum(Long dayNum) {
        this.dayNum = dayNum;
    }

    public LocalTime getTimes() {
        return times;
    }

    public void setTimes(LocalTime times) {
        this.times = times;
    }
}
