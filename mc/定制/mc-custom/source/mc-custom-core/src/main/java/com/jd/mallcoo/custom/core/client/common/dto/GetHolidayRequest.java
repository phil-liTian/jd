package com.jd.mallcoo.custom.core.client.common.dto;

import java.time.LocalDateTime;

public class GetHolidayRequest {

    public GetHolidayRequest(LocalDateTime dTime) {
        dateTime = dTime;
    }

    /**
     * 日期
     */
    public LocalDateTime dateTime;
}
