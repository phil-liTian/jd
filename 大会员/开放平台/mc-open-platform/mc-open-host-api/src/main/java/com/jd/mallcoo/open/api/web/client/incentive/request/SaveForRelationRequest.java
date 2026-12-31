package com.jd.mallcoo.open.api.web.client.incentive.request;

import lombok.Data;

import java.util.Date;

/**
 * 保存消费与满赠关系请求
 */
@Data
public class SaveForRelationRequest {
    private Long mallID;
    private String posID;
    private Long shopID;
    private Double tradeAmount;
    private String tradeNo;
    private String tradeSerialNo;
    private Date tradeTime;
}