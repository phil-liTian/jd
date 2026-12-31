package com.jd.mallcoo.mp.controller;

import com.jd.mallcoo.auth.CheckModelScopePermission;
import com.jd.mallcoo.auth.ModelScopePermission;
import com.jd.mallcoo.common.utils.BizResultUtil;
import com.jd.mallcoo.mp.contract.RecognitionStatRequest;
import com.jd.mallcoo.mp.contract.vo.dashboard.ChangeTimelineVo;
import com.jd.mallcoo.mp.contract.vo.dashboard.ConfigOverviewVo;
import com.jd.mallcoo.mp.contract.vo.dashboard.MallCoverageVo;
import com.jd.mallcoo.mp.contract.vo.dashboard.ModelStatVo;
import com.jd.mallcoo.mp.contract.vo.dashboard.RecognitionCallVo;
import com.jd.mallcoo.mp.contract.vo.dashboard.RecognitionStatVo;
import com.jd.mallcoo.mp.service.DashboardService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * 引擎看板
 *
 * @author mallcoo
 */
@RestController
@RequestMapping("model/dashboard")
@Tag(name = "引擎看板")
public class DashboardController {

    @Autowired
    private DashboardService dashboardService;

    @PostMapping("config-overview")
    @Operation(summary = "配置概览")
    @CheckModelScopePermission(ModelScopePermission.READ)
    public BizResult<ConfigOverviewVo> configOverview() {
        return BizResultUtil.success(dashboardService.getConfigOverview());
    }

    @PostMapping("recognition-stat")
    @Operation(summary = "识别观测")
    @CheckModelScopePermission(ModelScopePermission.READ)
    public BizResult<RecognitionStatVo> recognitionStat(@RequestBody @Validated RecognitionStatRequest request) {
        return BizResultUtil.success(dashboardService.getRecognitionStat(request.getDays()));
    }

    @PostMapping("model-stat")
    @Operation(summary = "模型维度")
    @CheckModelScopePermission(ModelScopePermission.READ)
    public BizResult<ModelStatVo> modelStat() {
        return BizResultUtil.success(dashboardService.getModelStat());
    }

    @PostMapping("change-timeline")
    @Operation(summary = "变更时间线")
    @CheckModelScopePermission(ModelScopePermission.READ)
    public BizResult<ChangeTimelineVo> changeTimeline() {
        return BizResultUtil.success(dashboardService.getChangeTimeline());
    }

    @PostMapping("mall-coverage")
    @Operation(summary = "商场覆盖")
    @CheckModelScopePermission(ModelScopePermission.READ)
    public BizResult<MallCoverageVo> mallCoverage() {
        return BizResultUtil.success(dashboardService.getMallCoverage());
    }

    @PostMapping("recent-calls")
    @Operation(summary = "最近调用流水")
    @CheckModelScopePermission(ModelScopePermission.READ)
    public BizResult<java.util.List<RecognitionCallVo>> recentCalls() {
        return BizResultUtil.success(dashboardService.getRecentCalls());
    }
}
