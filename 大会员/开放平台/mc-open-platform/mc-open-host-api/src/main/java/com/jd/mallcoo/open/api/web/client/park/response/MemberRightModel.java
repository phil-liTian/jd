package com.jd.mallcoo.open.api.web.client.park.response;

import lombok.Data;

/**
 * 会员权益模型
 */
@Data
public class MemberRightModel {
    private String rightID;
    private String rightName;
    private Integer rightType;
    private Integer freeMinutes;
    private Integer freeAmount;
    private Integer usedCount;
    private Integer totalCount;
}