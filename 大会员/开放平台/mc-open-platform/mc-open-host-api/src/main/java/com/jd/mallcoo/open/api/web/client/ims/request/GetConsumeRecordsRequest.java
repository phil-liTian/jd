package com.jd.mallcoo.open.api.web.client.ims.request;

import lombok.Data;

import java.util.Date;

/**
 * 获取消费记录请求
 */
@Data
public class GetConsumeRecordsRequest {
    private Long mallId;
    private String mobile;
    private String memberCard;
    private String tradeID;
    private Date eventBeginTime;
    private Date eventEndTime;
    private Integer pageSize;
    private Integer pageNum;
}