package com.jd.mallcoo.open.api.web.client.incentive.request;

import lombok.Data;

import java.util.Date;

/**
 * 查询消费与满赠关系请求
 */
@Data
public class GetForRelationRequest {
    private Long mallID;
    private String posID;
    private Long shopID;
    private Double tradeAmount;
    private String tradeSerialNo;
    private Date tradeTime;
}