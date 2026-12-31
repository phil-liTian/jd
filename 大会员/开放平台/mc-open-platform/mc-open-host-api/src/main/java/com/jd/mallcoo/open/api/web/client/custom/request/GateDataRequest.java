package com.jd.mallcoo.open.api.web.client.custom.request;

import lombok.Data;

/**
 * 添加闸机数据请求
 */
@Data
public class GateDataRequest {
    private Long mallID;
    private Long uid;
    private String mobile;
    private String cardID;
    private String cardNo;
    private String mallCardNo;
    private String enterTime;
    private String passTime;
    private String passGate;
    private Integer passInOurOutFlag;
    private Integer passDirect;
    private Integer passType;
    private String passDescribe;
}