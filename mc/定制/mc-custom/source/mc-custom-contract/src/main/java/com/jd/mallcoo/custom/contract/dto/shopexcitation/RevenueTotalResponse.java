package com.jd.mallcoo.custom.contract.dto.shopexcitation;

import io.swagger.annotations.ApiModelProperty;

public class RevenueTotalResponse {
    public RevenueTotalResponse(Long tobereviewed, Long settled) {
        this.tobereviewed = tobereviewed;
        this.settled = settled;
    }

    /**
     * 待审核金币
     */
    @ApiModelProperty(value = "待审核金币")
    private Long tobereviewed;

    /**
     * 已结算金币
     */
    @ApiModelProperty(value = "已结算金币")
    private  Long settled;

    public Long getTobereviewed() {
        return tobereviewed;
    }

    public void setTobereviewed(Long tobereviewed) {
        this.tobereviewed = tobereviewed;
    }

    public Long getSettled() {
        return settled;
    }

    public void setSettled(Long settled) {
        this.settled = settled;
    }
}
