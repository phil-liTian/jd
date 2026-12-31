package com.jd.mallcoo.mp.contract.vo.dashboard;

import io.swagger.v3.oas.annotations.media.Schema;

import java.util.List;

/**
 * ⑤ 商场覆盖返回体
 *
 * @author mallcoo
 */
public class MallCoverageVo {

    /** 已订阅商场数（distinct mall_id, status=EFFECTIVE） */
    @Schema(description = "已订阅商场数")
    private Integer subscribedMallCount;

    /** 方案覆盖商场数 Top10（按 plan_id 分组 subscription count） */
    @Schema(description = "方案覆盖商场数 Top10")
    private List<TopItemVo> planCoverageTop10;

    /** 近 7 天有识别流水的活跃商场数（distinct mallId from metadata） */
    @Schema(description = "近 7 天活跃商场数")
    private Integer activeMall7d;

    public Integer getSubscribedMallCount() {
        return subscribedMallCount;
    }

    public void setSubscribedMallCount(Integer subscribedMallCount) {
        this.subscribedMallCount = subscribedMallCount;
    }

    public List<TopItemVo> getPlanCoverageTop10() {
        return planCoverageTop10;
    }

    public void setPlanCoverageTop10(List<TopItemVo> planCoverageTop10) {
        this.planCoverageTop10 = planCoverageTop10;
    }

    public Integer getActiveMall7d() {
        return activeMall7d;
    }

    public void setActiveMall7d(Integer activeMall7d) {
        this.activeMall7d = activeMall7d;
    }
}
