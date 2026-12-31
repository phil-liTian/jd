package com.jd.mallcoo.open.api.web.client.custom.request;

import lombok.Data;

/**
 * 复星BI请求
 */
@Data
public class FXBIRequest {
    private Long mallID;
    private String startDate;
    private String endDate;
    private String dateType;
    private String action;
}