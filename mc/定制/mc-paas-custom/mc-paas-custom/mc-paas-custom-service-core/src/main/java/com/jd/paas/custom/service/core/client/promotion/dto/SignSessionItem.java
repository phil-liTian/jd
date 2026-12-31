package com.jd.paas.custom.service.core.client.promotion.dto;

import java.time.LocalDateTime;

public class SignSessionItem {
    /**
     * 场次id
     */
    public Long SessionID;
    /**
     * 场次开始时间
     */
    public LocalDateTime SessionStartTime;
    /**
     * 场次结束时间
     */
    public LocalDateTime SessionEndTime;
    /**
     * 入场开始时间
     */
    public LocalDateTime EnterSessionStartTime;
    /**
     * 入场结束时间
     */
    public LocalDateTime EnterSessionEndTime;
}
