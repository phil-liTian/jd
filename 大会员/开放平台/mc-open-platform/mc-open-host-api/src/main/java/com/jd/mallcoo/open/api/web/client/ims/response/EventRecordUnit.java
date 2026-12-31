package com.jd.mallcoo.open.api.web.client.ims.response;

import lombok.Data;

import java.util.Date;

/**
 * 事件记录单元
 */
@Data
public class EventRecordUnit {
    private String mallName;
    private String eventDateWeek;
    private String eventDateHour;
    private String eventWeekDay;
    private Date realEventTime;
    private Date eventTime;
    private String shopName;
    private String commercialTypeName;
    private String subcommercialTypeName;
    private String bonusChannel;
    private String paymentAmount;
    private String tradeID;
    private String tradeSerialNo;
    private String businessSource;
    private String businessSourceData;
}