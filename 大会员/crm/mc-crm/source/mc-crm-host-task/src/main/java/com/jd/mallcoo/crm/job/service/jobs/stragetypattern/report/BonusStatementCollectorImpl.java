package com.jd.mallcoo.crm.job.service.jobs.stragetypattern.report;

import com.jd.mallcoo.crm.domain.PointCollectInfo;
import com.jd.mallcoo.crm.domain.PointStatementInfo;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.enums.BonusActionEnum;
import com.jd.mallcoo.crm.pojo.BonusProjectCollect;
import com.jd.mallcoo.crm.pojo.BonusStatementCollect;
import com.jd.mallcoo.crm.pojo.CrmReportFormsExport;
import com.jd.mallcoo.crm.pojo.Project;
import com.jd.mallcoo.crm.repository.*;
import com.jd.mallcoo.framework.utils.JsonUtil;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Component;
import org.springframework.transaction.annotation.Transactional;
import org.springframework.util.CollectionUtils;

import java.math.BigDecimal;
import java.util.ArrayList;
import java.util.Collection;
import java.util.List;
import java.util.Map;
import java.util.stream.Collectors;

/**
 * 积分对账单
 *
 * @author yuanchengman
 * @date 2021-01-13
 */
@Component("ReportDataCollector-1")
public class BonusStatementCollectorImpl implements ReportDataCollector {

    private static final Logger LOGGER = LoggerFactory.getLogger(BonusStatementCollectorImpl.class);

    @Autowired
    private BonusStatementCollectorImpl self;

    @Autowired
    private ProjectRepository projectRepository;

    @Autowired
    private BonusOrderRepository bonusOrderRepository;

    @Autowired
    private BonusHistoryUserRepository bonusHistoryUserRepository;

    @Autowired
    private ActiveProduceBonusRepository activeProduceBonusRepository;

    @Autowired
    private BonusStatementCollectRepository bonusStatementCollectRepository;

    @Autowired
    private BonusProjectCollectRepository bonusProjectCollectRepository;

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
        self.generateDataList(export);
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

    private void initProjects(Long bonusPoolId) {
        if (bonusPoolId == null || bonusPoolId == 0) {
            return;
        }

        List<Project> list = projectRepository.getProjectList(bonusPoolId);
        projects = list.stream()
                .filter(t -> !t.getBizStatus().equals(BizStatusEnum.DELETED.getCode()))
                .collect(Collectors.toList());
    }

    @Transactional(rollbackFor = Exception.class)
    public void generateDataList(CrmReportFormsExport export) {
        // 清理数据。服务器异常，导致任务处理中时异常终止，会产生垃圾数据。
        bonusStatementCollectRepository.updateBatchByReportId(export.getId(), BizStatusEnum.DELETED.getCode());
        bonusProjectCollectRepository.updateBatchByReportId(export.getId(), BizStatusEnum.DELETED.getCode());

        // 保存数据

        Collection<BonusStatementCollect> bonusStatementCollects = generatePointStatementList(export);
        Collection<BonusProjectCollect> bonusProjectCollects = generateProjectPointList(export);

        bonusStatementCollectRepository.saveBatch(bonusStatementCollects);
        bonusProjectCollectRepository.saveBatch(bonusProjectCollects);
    }

    /**
     * 生成积分对账单数据
     *
     * @param export
     * @return
     */
    private Collection<BonusStatementCollect> generatePointStatementList(CrmReportFormsExport export) {
        // 查询
        List<PointStatementInfo> pointStatementInfos = bonusOrderRepository.selectBasicExportList(export.getBonusPoolId(),
                export.getBeginTime(), export.getEndTime().plusSeconds(1));
        // 组装实体
        Collection<BonusStatementCollect> entities = buildEntityList(export, pointStatementInfos);
        return entities;
    }

    private Collection<BonusStatementCollect> buildEntityList(CrmReportFormsExport export, List<PointStatementInfo> pointStatementInfos) {
        if (CollectionUtils.isEmpty(pointStatementInfos)) {
            return new ArrayList<>();
        }

        // 处理 consumeProjectId
        pointStatementInfos.forEach(t -> {
            if (t.getProduceProjectId() == null) {
                t.setProduceProjectId(0L);
            }
            if (t.getConsumeProjectId() == null || t.getConsumeProjectId() == 0L) {
                t.setConsumeProjectId(t.getProduceProjectId());
            }
        });

        // 分组求和
        Map<Long, Map<Long, BigDecimal>> collect = pointStatementInfos.stream().collect(
                Collectors.groupingBy(PointStatementInfo::getConsumeProjectId,
                        Collectors.groupingBy(PointStatementInfo::getProduceProjectId,
                                Collectors.mapping(PointStatementInfo::getTotalBonus, Collectors.reducing(BigDecimal.ZERO, BigDecimal::add))
                        )
                )
        );

        // 构建列表

        Collection<BonusStatementCollect> entities = new ArrayList<>(pointStatementInfos.size());

        collect.forEach((consumeProjectId, topValues) -> {
            topValues.forEach((produceProjectId, bonus) -> {
                BonusStatementCollect entity = new BonusStatementCollect();
                entity.setReportId(export.getId());
                entity.setGroupId(export.getGroupId());

                String pointUsedProjectName = projects.stream().filter(t -> t.getId().equals(consumeProjectId))
                        .findFirst().orElse(new Project())
                        .getPjName();
                entity.setPointUsedProjectName(pointUsedProjectName);
                entity.setPointUsedProjectId(consumeProjectId);

                String pointOriginProjectName = projects.stream().filter(t -> t.getId().equals(produceProjectId))
                        .findFirst().orElse(new Project())
                        .getPjName();
                entity.setPointOriginProjectName(pointOriginProjectName);
                entity.setPointOriginProjectId(produceProjectId);

                entity.setBonus(bonus);

                entities.add(entity);
            });
        });
        return entities;
    }

    /**
     * 生成商场统计积分数据
     *
     * @param export
     * @return
     */
    private Collection<BonusProjectCollect> generateProjectPointList(CrmReportFormsExport export) {
        // 本期获得总积分-基础积分
        List<PointCollectInfo> basicBonusList = getBasicBonus(export);
        // 本期获得总积分-活动积分
        //List<PointCollectInfo> activityBonusList = getActivityBonus(export);
        List<PointCollectInfo> activityBonusList = new ArrayList<>();
        // 商场使用积分
        List<PointCollectInfo> usedAndClearingBonusList = getUsedAndClearingBonus(export);

        // 组装实体
        Collection<BonusProjectCollect> entities = buildEntityList(export, basicBonusList, activityBonusList, usedAndClearingBonusList);
        return entities;
    }

    private Collection<BonusProjectCollect> buildEntityList(CrmReportFormsExport export,
                                                            List<PointCollectInfo> basicBonusList,
                                                            List<PointCollectInfo> activityBonusList,
                                                            List<PointCollectInfo> usedAndClearingBonusList) {
        List<BonusProjectCollect> entities = new ArrayList<>();

        for (Project project : projects) {
            BonusProjectCollect entity = new BonusProjectCollect();
            entity.setReportId(export.getId());
            entity.setGroupId(export.getGroupId());
            entity.setProjectId(project.getId());
            entity.setProjectName(project.getPjName());

            BigDecimal totalBonus1 = basicBonusList.stream().filter(t -> t.getProjectId().equals(project.getId()))
                    .map(PointCollectInfo::getBonus)
                    .reduce(BigDecimal.ZERO, BigDecimal::add);
//            BigDecimal totalBonus2 = activityBonusList.stream().filter(t -> t.getProjectId().equals(project.getId()))
//                    .map(PointCollectInfo::getBonus)
//                    .reduce(BigDecimal.ZERO, BigDecimal::add);

            // 总积分
            BigDecimal totalBonus = totalBonus1; //totalBonus1.add(totalBonus2);
            entity.setTotalBonus(totalBonus);

            // 使用积分
            BigDecimal usedBonus = usedAndClearingBonusList.stream()
                    .filter(t -> t.getProjectId().equals(project.getId()) && t.getConsumeBonusAction() != BonusActionEnum.BONUS_CLEAR_REDU.getCode())
                    .map(PointCollectInfo::getBonus)
                    .reduce(BigDecimal.ZERO, BigDecimal::add);
            entity.setUsedBonus(usedBonus);

            // 清零积分
            BigDecimal clearingBonus = usedAndClearingBonusList.stream()
                    .filter(t -> t.getProjectId().equals(project.getId()) && t.getConsumeBonusAction() == BonusActionEnum.BONUS_CLEAR_REDU.getCode())
                    .map(PointCollectInfo::getBonus)
                    .reduce(BigDecimal.ZERO, BigDecimal::add);
            entity.setClearingBonus(clearingBonus);

            // 差额积分
            BigDecimal diffBonus = totalBonus.subtract(usedBonus).subtract(clearingBonus);
            entity.setDifferenceBonus(diffBonus);

            entities.add(entity);
        }

        return entities;
    }

    /**
     * 获取基础积分
     *
     * @param export
     * @return
     */
    private List<PointCollectInfo> getBasicBonus(CrmReportFormsExport export) {
        List<PointCollectInfo> list = bonusHistoryUserRepository.selectBasicExportList(
                export.getBonusPoolId(), export.getBeginTime(), export.getEndTime().plusSeconds(1));
        return list;
    }

    /**
     * 获取活动积分
     *
     * @param export
     * @return
     */
    private List<PointCollectInfo> getActivityBonus(CrmReportFormsExport export) {
        List<PointCollectInfo> activityBonusList1 = bonusOrderRepository.selectActiveBonusList(export.getBonusPoolId(),
                export.getBeginTime(), export.getEndTime().plusSeconds(1));
        List<PointCollectInfo> activityBonusList2 = activeProduceBonusRepository.selectBasicList(export.getBonusPoolId(),
                export.getBeginTime(), export.getEndTime().plusSeconds(1));

        activityBonusList1.addAll(activityBonusList2);

        Map<Long, BigDecimal> map = activityBonusList1.stream()
                .collect(Collectors.groupingBy(PointCollectInfo::getProjectId,
                        Collectors.mapping(PointCollectInfo::getBonus, Collectors.reducing(BigDecimal.ZERO, BigDecimal::add))));

        List<PointCollectInfo> list = new ArrayList<>(map.size());
        map.forEach((projectId, totalBonus) -> {
            PointCollectInfo info = new PointCollectInfo();
            info.setProjectId(projectId);
            info.setBonus(totalBonus);
            info.setConsumeBonusAction(0);
            list.add(info);
        });

        return list;
    }

    /**
     * 获取商场使用积分
     *
     * @param export
     * @return
     */
    private List<PointCollectInfo> getUsedAndClearingBonus(CrmReportFormsExport export) {
        List<PointCollectInfo> list = bonusOrderRepository.selectUsedAndClearingBonusList(export.getBonusPoolId(),
                export.getBeginTime(), export.getEndTime().plusSeconds(1));
        return list;
    }
}
