package com.jd.mallcoo.open.api.web.client.custom.request;

import lombok.Data;

/**
 * 添加跑步仓数据请求
 */
@Data
public class RunningStoreDataRequest {
    private Long mallID;
    private Long uid;
    private String mobile;
    private String cardID;
    private String cardNo;
    private String mallCardNo;
    private String startTime;
    private String endTime;
    private Integer duration;
    private Double distance;
    private Double calories;
    private Integer steps;
    private Double speed;
    private String deviceID;
}