package com.jd.mallcoo.crm.job.service.jobs.stragetypattern.report;

import com.jd.mallcoo.crm.domain.ExpiryBonus;
import com.jd.mallcoo.crm.domain.SurplusBonus;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.pojo.BonusPreClearingCollect;
import com.jd.mallcoo.crm.pojo.CrmReportFormsExport;
import com.jd.mallcoo.crm.pojo.Project;
import com.jd.mallcoo.crm.repository.*;
import com.jd.mallcoo.framework.utils.JsonUtil;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Component;
import org.springframework.transaction.annotation.Transactional;

import java.math.BigDecimal;
import java.util.ArrayList;
import java.util.List;
import java.util.stream.Collectors;

/**
 * 即将清零积分预结算-统计某个时间前过期的积分
 *
 * @author yuanchengman
 * @date 2021-01-18
 */
@Component("ReportDataCollector-3")
public class BonusPreClearingBeforTimeCollectorImpl implements ReportDataCollector {
    private static final Logger LOGGER = LoggerFactory.getLogger(BonusPreClearingStandardCollectorImpl.class);

    private static final int COLLECT_TYPE = 2;

    @Autowired
    private BonusPreClearingBeforTimeCollectorImpl self;

    @Autowired
    private ProjectRepository projectRepository;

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

    private void initProjects(Long bonusPoolId) {
        if (bonusPoolId == null || bonusPoolId == 0) {
            return;
        }

        List<Project> list = projectRepository.getProjectList(bonusPoolId);
        projects = list.stream()
                .filter(t -> !t.getBizStatus().equals(BizStatusEnum.DELETED.getCode()))
                .collect(Collectors.toList());
    }

    /**
     * 生成积分清零预计算数据
     *
     * @param export
     */
    private void generateDataList(CrmReportFormsExport export) {
        //List<SurplusBonus> baseSurplusBonusList = projectBasicTotalBonusRepository.selectTotalSurplusBonus(export.getBonusPoolId());
        List<ExpiryBonus> baseSurplusBonusList = projectExpireBonusRepository.selectExpiryBonus(export.getBonusPoolId());
        List<SurplusBonus> activeSurplusBonusList = activeProduceBonusRepository.selectTotalSurplusBonus(export.getBonusPoolId());
        List<ExpiryBonus> expiryBonusList = projectExpireBonusRepository.selectExpiryBonus(export.getBonusPoolId(),
                null, export.getEndTime().plusSeconds(1));
        List<ExpiryBonus> expiryBonusRangeList = activeProduceBonusRepository.selectExpiryRangeBonus(
                export.getBonusPoolId(), null, export.getEndTime().plusSeconds(1));

        List<BonusPreClearingCollect> entityList = new ArrayList<>();
        for (Project project : projects) {
            BonusPreClearingCollect collect = buildSurplusBonusEntity(export, project, baseSurplusBonusList, activeSurplusBonusList);
            entityList.add(collect);

            BonusPreClearingCollect clearingCollect = buildClearingBonusEntity(export, expiryBonusList, expiryBonusRangeList, project);
            entityList.add(clearingCollect);
        }

        self.updateAndSave(export, entityList);
    }

    private BonusPreClearingCollect buildClearingBonusEntity(CrmReportFormsExport export,
                                                             List<ExpiryBonus> expiryBonusList,
                                                             List<ExpiryBonus> expiryBonusRangeList,
                                                             Project project) {
        BigDecimal bonus1 = expiryBonusList.stream()
                .filter(t -> t.getProjectId().equals(project.getId())
                        && t.getExpireTime() != null
                        && t.getExpireTime().isBefore(export.getEndTime().plusSeconds(1)))
                .map(ExpiryBonus::getSurplusBonus)
                .reduce(BigDecimal.ZERO, BigDecimal::add);

        BigDecimal bonus2 = expiryBonusRangeList.stream()
                .filter(t -> t.getProjectId().equals(project.getId())
                        && t.getExpireTime() != null
                        && t.getExpireTime().isBefore(export.getEndTime().plusSeconds(1)))
                .map(ExpiryBonus::getSurplusBonus)
                .reduce(BigDecimal.ZERO, BigDecimal::add);


        BonusPreClearingCollect clearingCollect = new BonusPreClearingCollect();
        clearingCollect.setReportId(export.getId());
        clearingCollect.setGroupId(export.getGroupId());
        clearingCollect.setProjectId(project.getId());
        clearingCollect.setProjectName(project.getPjName());
        clearingCollect.setCollectType(COLLECT_TYPE);
        clearingCollect.setCollectTime(export.getEndTime());
        clearingCollect.setBonus(bonus1.add(bonus2));
        return clearingCollect;
    }

    private BonusPreClearingCollect buildSurplusBonusEntity(CrmReportFormsExport export, Project project, List<ExpiryBonus> baseSurplusBonusList, List<SurplusBonus> activeSurplusBonusList) {
        BigDecimal baseBonus = baseSurplusBonusList.stream()
                .filter(t -> t.getProjectId().equals(project.getId()))
                .map(ExpiryBonus::getSurplusBonus)
                .reduce(BigDecimal.ZERO, BigDecimal::add);

        BigDecimal activeBonus = activeSurplusBonusList.stream()
                .filter(t -> t.getProjectId().equals(project.getId()))
                .map(SurplusBonus::getSurplusBonus)
                .reduce(BigDecimal.ZERO, BigDecimal::add);

        BonusPreClearingCollect collect = new BonusPreClearingCollect();
        collect.setReportId(export.getId());
        collect.setGroupId(export.getGroupId());
        collect.setProjectId(project.getId());
        collect.setProjectName(project.getPjName());
        collect.setCollectType(COLLECT_TYPE);
        collect.setBonus(baseBonus.add(activeBonus));
        return collect;
    }

    @Transactional(rollbackFor = Exception.class)
    public void updateAndSave(CrmReportFormsExport export, List<BonusPreClearingCollect> list) {
        // 清理数据。服务器异常，导致任务处理中时异常终止，会产生垃圾数据。
        bonusPreClearingCollectRepository.updateBatchByReportId(export.getId(), BizStatusEnum.DELETED.getCode());

        bonusPreClearingCollectRepository.saveBatch(list);
    }
}
