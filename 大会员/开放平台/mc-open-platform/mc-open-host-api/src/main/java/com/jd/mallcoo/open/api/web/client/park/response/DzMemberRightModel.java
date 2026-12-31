package com.jd.mallcoo.open.api.web.client.park.response;

import lombok.Data;

/**
 * 大悦城会员权益模型
 */
@Data
public class DzMemberRightModel {
    private String rightID;
    private Integer rightType;
    private Double rightTime;
    private Double rightAmount;
}