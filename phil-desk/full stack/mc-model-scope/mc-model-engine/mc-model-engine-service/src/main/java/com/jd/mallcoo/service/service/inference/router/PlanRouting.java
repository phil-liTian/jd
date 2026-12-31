package com.jd.mallcoo.service.service.inference.router;

import java.util.List;

/**
 * 方案全量路由（plan_routing 缓存结构，与设计 §5.2 JSON 对齐）
 *
 * @author mallcoo
 */
public class PlanRouting {

    /** 方案ID */
    private Long planId;

    /** 方案版本号 */
    private String planVersion;

    /** 能力域路由列表 */
    private List<RoutingDomain> domains;

    public Long getPlanId() {
        return planId;
    }

    public void setPlanId(Long planId) {
        this.planId = planId;
    }

    public String getPlanVersion() {
        return planVersion;
    }

    public void setPlanVersion(String planVersion) {
        this.planVersion = planVersion;
    }

    public List<RoutingDomain> getDomains() {
        return domains;
    }

    public void setDomains(List<RoutingDomain> domains) {
        this.domains = domains;
    }
}
