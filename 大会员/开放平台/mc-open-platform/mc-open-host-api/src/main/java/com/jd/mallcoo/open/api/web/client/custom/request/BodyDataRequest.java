package com.jd.mallcoo.open.api.web.client.custom.request;

import lombok.Data;

/**
 * 添加身体数据请求
 */
@Data
public class BodyDataRequest {
    private Long mallID;
    private String mirrorID;
    private Double weight;
    private Double height;
    private Double bmi;
    private Double bodyFat;
    private Double muscle;
    private Double visceralFat;
    private Double basalMetabolism;
    private Double bodyAge;
    private String testTime;
}