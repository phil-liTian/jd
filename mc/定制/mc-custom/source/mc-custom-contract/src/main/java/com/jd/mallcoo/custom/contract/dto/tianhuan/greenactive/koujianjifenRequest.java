package com.jd.mallcoo.custom.contract.dto.tianhuan.greenactive;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;

public class koujianjifenRequest extends BaseMallIDRequest {
    private Double point;
    private Long userId;

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public Double getPoint() {
        return point;
    }

    public void setPoint(Double point) {
        this.point = point;
    }
}
