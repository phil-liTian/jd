package com.jd.mallcoo.mp.service;

import com.jd.mallcoo.mp.contract.vo.dashboard.ChangeTimelineVo;
import com.jd.mallcoo.mp.contract.vo.dashboard.ConfigOverviewVo;
import com.jd.mallcoo.mp.contract.vo.dashboard.MallCoverageVo;
import com.jd.mallcoo.mp.contract.vo.dashboard.ModelStatVo;
import com.jd.mallcoo.mp.contract.vo.dashboard.RecognitionCallVo;
import com.jd.mallcoo.mp.contract.vo.dashboard.RecognitionStatVo;
import com.jd.mallcoo.mp.repository.DashboardRepository;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.List;

/**
 * 引擎看板服务（只读，编排 Repository 聚合查询）
 *
 * @author mallcoo
 */
@Service
public class DashboardService {
    private static final Logger logger = LoggerFactory.getLogger(DashboardService.class);

    @Autowired
    private DashboardRepository dashboardRepository;

    /** ① 配置概览 */
    public ConfigOverviewVo getConfigOverview() {
        logger.info("看板-配置概览查询");
        return dashboardRepository.getConfigOverview();
    }

    /** ② 识别观测 */
    public RecognitionStatVo getRecognitionStat(int days) {
        logger.info("看板-识别观测查询, days={}", days);
        return dashboardRepository.getRecognitionStat(days);
    }

    /** ③ 模型维度 */
    public ModelStatVo getModelStat() {
        logger.info("看板-模型维度查询");
        return dashboardRepository.getModelStat();
    }

    /** ④ 变更时间线 */
    public ChangeTimelineVo getChangeTimeline() {
        logger.info("看板-变更时间线查询");
        return dashboardRepository.getChangeTimeline();
    }

    /** ⑤ 商场覆盖 */
    public MallCoverageVo getMallCoverage() {
        logger.info("看板-商场覆盖查询");
        return dashboardRepository.getMallCoverage();
    }

    /** ⑥ 最近调用流水 */
    public List<RecognitionCallVo> getRecentCalls() {
        return dashboardRepository.getRecentCalls();
    }
}
