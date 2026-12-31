package com.jd.paas.custom.service.core.client.imssend.dto;

import cn.hutool.core.date.LocalDateTimeUtil;

import java.time.LocalDateTime;

public class GetConsumeRecordRequest {
    public GetConsumeRecordRequest(){}
    public GetConsumeRecordRequest(long mid,long userId,String tradeId,LocalDateTime eventBeginTime)
    {
        this.MallId = mid;
        this.UserId = userId;
        this.TradeID = tradeId;
        this.EventBeginTime = LocalDateTimeUtil.formatNormal(eventBeginTime);
        this.EventEndTime = LocalDateTimeUtil.formatNormal(LocalDateTime.now());
    }

    private Long MallId;
    private long UserId;
    private String TradeID;
    private String EventBeginTime;
    private String EventEndTime;

    public Long getMallId() {
        return MallId;
    }

    public void setMallId(Long mallId) {
        MallId = mallId;
    }

    public long getUserId() {
        return UserId;
    }

    public void setUserId(long userId) {
        UserId = userId;
    }

    public String getTradeID() {
        return TradeID;
    }

    public void setTradeID(String tradeID) {
        TradeID = tradeID;
    }

    public String getEventBeginTime() {
        return EventBeginTime;
    }

    public void setEventBeginTime(String eventBeginTime) {
        EventBeginTime = eventBeginTime;
    }

    public String getEventEndTime() {
        return EventEndTime;
    }

    public void setEventEndTime(String eventEndTime) {
        EventEndTime = eventEndTime;
    }
}
