package com.jd.mallcoo.open.api.web.client.consume.request;

import lombok.Data;

import java.util.Date;

/**
 * 消费数据提交请求
 */
@Data
public class ConsumeRequest {
    private Long mallID;
    private Long shopID;
    private String shopCode;
    private String tradeNO;
    private Double amount;
    private Date tradeTime;
    private String deviceID;
    private String tradeSerialNo;
    private Integer channel;
    private String appChannelID;
    private String appChannelName;
    private Integer payType;
    private Long userID;
    private Boolean isComplate;
    private Integer bonusChannel;
    private Integer businessSourceID;
    private String businessSourceData;
}