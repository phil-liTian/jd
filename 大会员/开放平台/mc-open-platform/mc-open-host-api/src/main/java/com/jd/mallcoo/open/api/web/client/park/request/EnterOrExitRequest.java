package com.jd.mallcoo.open.api.web.client.park.request;

import lombok.Data;

/**
 * 车辆入场/出场请求
 */
@Data
public class EnterOrExitRequest {
    private Long mallID;
    private String parkCode;
    private String plateNo;
    private String inTime;
    private String outTime;
    private String tradeID;
    private String inAttr1;
    private String outAttr1;
    private String brand;
}