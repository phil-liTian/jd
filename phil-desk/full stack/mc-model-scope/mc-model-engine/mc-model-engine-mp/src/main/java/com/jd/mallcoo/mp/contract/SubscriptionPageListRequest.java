package com.jd.mallcoo.mp.contract;

import com.jd.mallcoo.mp.contract.base.BasePageRequest;
import io.swagger.v3.oas.annotations.media.Schema;

/**
 * 订阅分页查询请求
 *
 * @author mallcoo
 */
public class SubscriptionPageListRequest extends BasePageRequest {

    /** 商场ID */
    @Schema(description = "商场ID")
    private Long mallId;

    /** 方案ID */
    @Schema(description = "方案ID")
    private Long planId;

    /** 状态 */
    @Schema(description = "状态")
    private Integer status;

    public Long getMallId() {
        return mallId;
    }

    public void setMallId(Long mallId) {
        this.mallId = mallId;
    }

    public Long getPlanId() {
        return planId;
    }

    public void setPlanId(Long planId) {
        this.planId = planId;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }
}
