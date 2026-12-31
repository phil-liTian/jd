package com.jd.mallcoo.crm.job.service.jobs.stragetypattern.report;

import com.jd.mallcoo.crm.domain.ExpiryBonus;
import com.jd.mallcoo.crm.domain.SurplusBonus;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.pojo.*;
import com.jd.mallcoo.crm.repository.*;
import com.jd.mallcoo.framework.utils.JsonUtil;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Component;
import org.springframework.transaction.annotation.Transactional;
import org.springframework.util.CollectionUtils;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.Comparator;
import java.util.List;
import java.util.stream.Collectors;

/**
 * 即将清零积分预结算-按标准清零时间统计
 *
 * @author yuanchengman
 * @date 2021-01-18
 */
@Component("ReportDataCollector-2")
public class BonusPreClearingStandardCollectorImpl implements ReportDataCollector {

    private static final Logger LOGGER = LoggerFactory.getLogger(BonusPreClearingStandardCollectorImpl.class);

    private static final int COLLECT_TYPE = 1;

    @Autowired
    private BonusPreClearingStandardCollectorImpl self;

    @Autowired
    private ProjectRepository projectRepository;

    @Autowired
    private BonusClearRuleRepository bonusClearRuleRepository;

    @Autowired
    private ActiveProduceBonusRepository activeProduceBonusRepository;

    @Autowired
    private ProjectBasicTotalBonusRepository projectBasicTotalBonusRepository;

    @Autowired
    private ProjectExpireBonusRepository projectExpireBonusRepository;

    @Autowired
    private BonusPreClearingCollectRepository bonusPreClearingCollectRepository;

    /**
     * 集团下的项目列表
     */
    private List<Project> projects = new ArrayList<>();

    @Override
    public void collectData(CrmReportFormsExport export) {
        if (!validParam(export)) {
            LOGGER.error("CrmReportFormsExport 参数错误，group_id或bonus_pool_id错误。错误数据：" + JsonUtil.serialize(export));
            return;
        }

        initProjects(export.getBonusPoolId());
        generateDataList(export);
    }

    private boolean validParam(CrmReportFormsExport export) {
        if (export.getGroupId() == null || export.getGroupId() == 0) {
            return false;
        }

        if (export.getBonusPoolId() == null || export.getBonusPoolId() == 0) {
            return false;
        }

        return true;
    }

    /**
     * 生成积分清零预计算数据
     *
     * @param export
     */
    private void generateDataList(CrmReportFormsExport export) {
        ActiveProduceBonus activeProduceBonus = activeProduceBonusRepository.selectOneByBonusPoolId(export.getBonusPoolId());
        //List<SurplusBonus> baseSurplusBonusList = projectBasicTotalBonusRepository.selectTotalSurplusBonus(export.getBonusPoolId());
        List<SurplusBonus> activeSurplusBonusList = activeProduceBonusRepository.selectTotalSurplusBonus(export.getBonusPoolId());
        List<ExpiryBonus> expiryBonusList = projectExpireBonusRepository.selectExpiryBonus(export.getBonusPoolId());

        List<ExpiryBonus> expiryBonusRangeList = new ArrayList<>();

        LocalDateTime clearBeginTime = null;
        LocalDateTime clearEndTime = null;

        List<BonusClearRule> bonusClearRuleList = bonusClearRuleRepository.getListAsync(export.getBonusPoolId(), export.getEndTime());
        if (!CollectionUtils.isEmpty(bonusClearRuleList)) {
            clearEndTime = bonusClearRuleList.stream().max(Comparator.comparing(BonusClearRule::getClearTime)).get().getClearTime();

            BonusClearRule bonusClearRule = bonusClearRuleList.get(bonusClearRuleList.size() - 1);
            //当基础清零最大时间小于活动清零的最大时间时：取活动清零的最大时间
            if (activeProduceBonus != null && bonusClearRule.getClearTime().isBefore(activeProduceBonus.getExpireTime())) {
                clearEndTime = activeProduceBonus.getExpireTime().plusSeconds(1);
            }
        } else {
            if (activeProduceBonus != null) {
                clearEndTime = activeProduceBonus.getExpireTime().plusSeconds(1);
            }
        }

        if (clearEndTime != null) {
            expiryBonusRangeList = activeProduceBonusRepository.selectExpiryRangeBonus(
                    export.getBonusPoolId(),
                    clearBeginTime,
                    clearEndTime);
        }

        List<BonusPreClearingCollect> entityList = new ArrayList<>();
        for (Project project : projects) {
            // 剩余可用积分
            BonusPreClearingCollect collect = buildSurplusBonusEntity(export, expiryBonusList, activeSurplusBonusList, project);
            entityList.add(collect);

            // XXX清零
            List<BonusPreClearingCollect> clearingCollects = buildClearBonusEntityList(export, project, bonusClearRuleList,
                    expiryBonusList, expiryBonusRangeList, clearEndTime);
            entityList.addAll(clearingCollects);
        }

        self.updateAndSave(export, entityList);
    }

    @Transactional(rollbackFor = Exception.class)
    public void updateAndSave(CrmReportFormsExport export, List<BonusPreClearingCollect> list) {
        // 清理数据。服务器异常，导致任务处理中时异常终止，会产生垃圾数据。
        bonusPreClearingCollectRepository.updateBatchByReportId(export.getId(), BizStatusEnum.DELETED.getCode());

        bonusPreClearingCollectRepository.saveBatch(list);
    }

    private List<BonusPreClearingCollect> buildClearBonusEntityList(CrmReportFormsExport export,
                                                                    Project project,
                                                                    List<BonusClearRule> bonusClearRuleList,
                                                                    List<ExpiryBonus> expiryBonusList,
                                                                    List<ExpiryBonus> expiryBonusRangeList,
                                                                    LocalDateTime clearEndTime) {
        List<BonusPreClearingCollect> list = new ArrayList<>();

        int size = bonusClearRuleList.size();
        for (int i = 0; i < size; i++) {
            // 基础清零积分
            BonusPreClearingCollect collect = new BonusPreClearingCollect();
            collect.setReportId(export.getId());
            collect.setGroupId(export.getGroupId());
            collect.setProjectId(project.getId());
            collect.setProjectName(project.getPjName());
            collect.setCollectType(COLLECT_TYPE);

            LocalDateTime beginTime = i == 0 ? LocalDateTime.MIN : bonusClearRuleList.get(i - 1).getClearTime();
            LocalDateTime endTime = bonusClearRuleList.get(i).getClearTime();

            ExpiryBonus expiryBonus = expiryBonusList.stream()
                    .filter(t -> t.getProjectId().equals(project.getId()) && t.getExpireTime().equals(endTime))
                    .findFirst().orElse(new ExpiryBonus());

            BigDecimal surplusBonus = expiryBonusRangeList.stream()
                    .filter(t -> t.getProjectId().equals(project.getId())
                            && t.getExpireTime().isAfter(beginTime)
                            && t.getExpireTime().isBefore(endTime.plusSeconds(1)))
                    .map(ExpiryBonus::getSurplusBonus)
                    .reduce(BigDecimal.ZERO, BigDecimal::add);

            collect.setBonus(surplusBonus.add(expiryBonus.getSurplusBonus()));
            collect.setCollectTime(endTime);

            list.add(collect);

            // 活动清零积分
            if (i == size - 1) {
                BigDecimal activeBonus = expiryBonusRangeList.stream()
                        .filter(t -> t.getProjectId().equals(project.getId()) && t.getExpireTime().isAfter(endTime))
                        .map(ExpiryBonus::getSurplusBonus)
                        .reduce(BigDecimal.ZERO, BigDecimal::add);
                // activeBonus > 0
                if (activeBonus.compareTo(BigDecimal.ZERO) == 1) {
                    BonusPreClearingCollect collect2 = new BonusPreClearingCollect();
                    collect2.setReportId(export.getId());
                    collect2.setGroupId(export.getGroupId());
                    collect2.setProjectId(project.getId());
                    collect2.setProjectName(project.getPjName());
                    collect2.setCollectType(COLLECT_TYPE);
                    collect2.setBonus(activeBonus);
                    collect2.setCollectTime(clearEndTime.minusSeconds(1));
                    list.add(collect2);
                }
            }
        }

        return list;
    }

    private BonusPreClearingCollect buildSurplusBonusEntity(CrmReportFormsExport export,
                                                            //List<SurplusBonus> surplusBonuses,
                                                            List<ExpiryBonus> expiryBonusList,
                                                            List<SurplusBonus> activeSurplusBonuses,
                                                            Project project) {
//        BigDecimal baseBonus = surplusBonuses.stream()
//                .filter(t -> t.getProjectId().equals(project.getId()))
//                .map(SurplusBonus::getSurplusBonus)
//                .reduce(BigDecimal.ZERO, BigDecimal::add);

        BigDecimal baseBonus = expiryBonusList.stream()
                .filter(t -> t.getProjectId().equals(project.getId()))
                .map(ExpiryBonus::getSurplusBonus)
                .reduce(BigDecimal.ZERO, BigDecimal::add);

        BigDecimal activeBonus = activeSurplusBonuses.stream()
                .filter(t -> t.getProjectId().equals(project.getId()))
                .map(SurplusBonus::getSurplusBonus)
                .reduce(BigDecimal.ZERO, BigDecimal::add);

        BonusPreClearingCollect collect = new BonusPreClearingCollect();
        collect.setReportId(export.getId());
        collect.setGroupId(export.getGroupId());
        collect.setCollectType(COLLECT_TYPE);
        collect.setCollectTime(null);
        collect.setProjectId(project.getId());
        collect.setProjectName(project.getPjName());
        collect.setBonus(baseBonus.add(activeBonus));
        return collect;
    }

    private void initProjects(Long bonusPoolId) {
        if (bonusPoolId == null || bonusPoolId == 0) {
            return;
        }

        List<Project> list = projectRepository.getProjectList(bonusPoolId);
        projects = list.stream()
                .filter(t -> !t.getBizStatus().equals(BizStatusEnum.DELETED.getCode()))
                .collect(Collectors.toList());
    }
}
