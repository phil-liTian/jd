package com.jd.mallcoo.custom.mp.contract.request.xtd.greenintegral;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;

/**
 * @author liuxiaoqing45
 * @date 2022-09-05
 */
public class GreenMemberQuestRequest extends BasePageRequest {
    /**
     * 规则ID
     */
    @JsonProperty(value = "PlanId")
    private Long planId;
    /**
     * 规则名称
     */
    @JsonProperty(value = "PlanName")
    private String planName;
    /**
     * 状态
     */
    @JsonProperty(value = "Status")
    private Integer status;

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public Long getPlanId() {
        return planId;
    }

    public void setPlanId(Long planId) {
        this.planId = planId;
    }

    public String getPlanName() {
        return planName;
    }

    public void setPlanName(String planName) {
        this.planName = planName;
    }
}
