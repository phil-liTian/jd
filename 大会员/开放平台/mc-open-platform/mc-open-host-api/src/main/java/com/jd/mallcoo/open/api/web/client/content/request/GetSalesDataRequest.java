package com.jd.mallcoo.open.api.web.client.content.request;

import lombok.Data;

import java.util.Date;

/**
 * 按时间获取销售数据请求
 */
@Data
public class GetSalesDataRequest {
    private Long mallID;
    private Date startTime;
    private Date endTime;
}