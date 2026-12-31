package com.jd.mallcoo.custom.contract.request.henglong;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.Min;
import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2023-10-13
 */
public class HasConsumeByUserIDRequest extends BaseMallIDRequest {
    /**
     * 开始时间
     */
    @JsonProperty(value = "StartTime")
    @ApiModelProperty(value = "开始时间",name = "StartTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime startTime;
    /**
     * 结束时间
     */
    @JsonProperty(value = "EndTime")
    @ApiModelProperty(value = "结束时间",name = "EndTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime endTime;

    /**
     * 用户id
     */
    @Min(0)
    @JsonProperty(value = "UserID")
    @ApiModelProperty(value = "用户id",name = "UserID")
    private long userId;

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public LocalDateTime getStartTime() {
        return startTime;
    }

    public void setStartTime(LocalDateTime startTime) {
        this.startTime = startTime;
    }

    public LocalDateTime getEndTime() {
        return endTime;
    }

    public void setEndTime(LocalDateTime endTime) {
        this.endTime = endTime;
    }
}
