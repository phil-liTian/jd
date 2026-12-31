package com.jd.mallcoo.mp.contract.vo.dashboard;

import io.swagger.v3.oas.annotations.media.Schema;

import java.math.BigDecimal;
import java.util.List;

/**
 * ② 识别观测返回体
 *
 * @author mallcoo
 */
public class RecognitionStatVo {

    /** 按天趋势（口径由请求天数决定） */
    @Schema(description = "按天趋势")
    private List<TrendPointVo> trend;

    /** 状态占比 */
    @Schema(description = "状态占比")
    private StatusRatioVo statusRatio;

    /** 近 7 天失败错误码 Top10 */
    @Schema(description = "近 7 天失败错误码 Top10")
    private List<KeyCountVo> errorCodeTop10;

    /** 近 7 天方案调用量 Top10 */
    @Schema(description = "近 7 天方案调用量 Top10")
    private List<TopItemVo> planTop10;

    /** 近 7 天能力域调用量分布 */
    @Schema(description = "近 7 天能力域调用量分布")
    private List<TopItemVo> capabilityDistribution;

    /** 近 7 天无订阅走默认方案占比 */
    @Schema(description = "近 7 天无订阅走默认方案占比")
    private BigDecimal defaultPlanCallRatio;

    public List<TrendPointVo> getTrend() {
        return trend;
    }

    public void setTrend(List<TrendPointVo> trend) {
        this.trend = trend;
    }

    public StatusRatioVo getStatusRatio() {
        return statusRatio;
    }

    public void setStatusRatio(StatusRatioVo statusRatio) {
        this.statusRatio = statusRatio;
    }

    public List<KeyCountVo> getErrorCodeTop10() {
        return errorCodeTop10;
    }

    public void setErrorCodeTop10(List<KeyCountVo> errorCodeTop10) {
        this.errorCodeTop10 = errorCodeTop10;
    }

    public List<TopItemVo> getPlanTop10() {
        return planTop10;
    }

    public void setPlanTop10(List<TopItemVo> planTop10) {
        this.planTop10 = planTop10;
    }

    public List<TopItemVo> getCapabilityDistribution() {
        return capabilityDistribution;
    }

    public void setCapabilityDistribution(List<TopItemVo> capabilityDistribution) {
        this.capabilityDistribution = capabilityDistribution;
    }

    public BigDecimal getDefaultPlanCallRatio() {
        return defaultPlanCallRatio;
    }

    public void setDefaultPlanCallRatio(BigDecimal defaultPlanCallRatio) {
        this.defaultPlanCallRatio = defaultPlanCallRatio;
    }
}
