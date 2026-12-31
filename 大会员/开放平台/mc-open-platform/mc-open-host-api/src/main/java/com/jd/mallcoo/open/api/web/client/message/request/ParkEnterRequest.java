package com.jd.mallcoo.open.api.web.client.message.request;

import lombok.Data;

import java.time.LocalDateTime;

/**
 * 车场入场请求
 */
@Data
public class ParkEnterRequest {
    private Long mallId;
    private String parkCode;
    private String plateNo;
    private LocalDateTime entryTimes;
}