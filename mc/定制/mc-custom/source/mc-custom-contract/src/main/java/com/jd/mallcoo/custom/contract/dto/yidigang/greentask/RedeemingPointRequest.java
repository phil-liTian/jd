package com.jd.mallcoo.custom.contract.dto.yidigang.greentask;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;

public class RedeemingPointRequest extends BaseUserIdRequest {
    private Long points;

    public Long getPoints() {
        return points;
    }

    public void setPoints(Long points) {
        this.points = points;
    }
}
