package com.jd.mallcoo.custom.contract.request.tgl.vic;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;

import java.time.LocalDateTime;

/**
 * @Author penghaiqing3
 * @Date 2025/11/19 11:37
 * @Desc TODO
 */
public class QueryReservationOrderListRequest extends BaseMallIDRequest {

    /**
     * 开始时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime startTime;

    /**
     * 结束时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime endTime;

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
