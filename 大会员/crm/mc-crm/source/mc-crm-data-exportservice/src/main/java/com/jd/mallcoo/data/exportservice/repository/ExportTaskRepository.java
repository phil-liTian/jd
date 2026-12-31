package com.jd.mallcoo.data.exportservice.repository;

import com.alibaba.excel.util.StringUtils;
import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.core.metadata.IPage;
import com.baomidou.mybatisplus.extension.plugins.pagination.Page;
import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.common.annotations.Desensitized;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.enums.ExportStatusEnum;
import com.jd.mallcoo.crm.mp.aspect.AutoFill;
import com.jd.mallcoo.crm.mp.aspect.AutoFillTypeEnum;
import com.jd.mallcoo.crm.mp.desensitize.DesensitizeSetting;
import com.jd.mallcoo.crm.mp.domain.*;
import com.jd.mallcoo.crm.mp.export.*;
import com.jd.mallcoo.crm.mp.repository.dao.ProjectMapper;
import com.jd.mallcoo.crm.pojo.BonusPreClearingCollect;
import com.jd.mallcoo.crm.pojo.ExportTask;
import com.jd.mallcoo.crm.pojo.Project;
import com.jd.mallcoo.data.exportservice.repository.dao.ExportTaskMapper;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Repository;

import javax.annotation.Resource;
import java.time.LocalDateTime;
import java.util.List;

@Repository
public class ExportTaskRepository extends ServiceImpl<ExportTaskMapper, ExportTask> {
    @Resource
    private ExportTaskMapper mapper;

    @Autowired
    private ProjectMapper projectMapper;

    public List<ExportTask> getWaitTask() {
        LambdaQueryWrapper<ExportTask> queryWrapper = new QueryWrapper<ExportTask>().lambda();
        queryWrapper.eq(ExportTask::getExportStatus, ExportStatusEnum.WAIT.getCode())
                .eq(ExportTask::getBizStatus, BizStatusEnum.NORMAL.getCode());
        return mapper.selectList(queryWrapper);
    }

    public int updateRunning(ExportTask task) {
        task.setExportStatus(ExportStatusEnum.RUNNING.getCode());
        LambdaQueryWrapper<ExportTask> queryWrapper = new QueryWrapper<ExportTask>().lambda();
        queryWrapper.eq(ExportTask::getId, task.getId())
                .eq(ExportTask::getExportStatus, ExportStatusEnum.WAIT.getCode());
        return mapper.update(task, queryWrapper);
    }

    public int updateError(ExportTask task) {
        task.setExportStatus(ExportStatusEnum.ERROR.getCode());
        LambdaQueryWrapper<ExportTask> queryWrapper = new QueryWrapper<ExportTask>().lambda();
        queryWrapper.eq(ExportTask::getId, task.getId())
                .eq(ExportTask::getExportStatus, ExportStatusEnum.RUNNING.getCode());
        return mapper.update(task, queryWrapper);
    }

    public int updateFinished(ExportTask task) {
        task.setExportStatus(ExportStatusEnum.FINISHED.getCode());
        task.setTaskFinishTime(LocalDateTime.now());
        LambdaQueryWrapper<ExportTask> queryWrapper = new QueryWrapper<ExportTask>().lambda();
        queryWrapper.eq(ExportTask::getId, task.getId())
                .eq(ExportTask::getExportStatus, ExportStatusEnum.RUNNING.getCode());
        return mapper.update(task, queryWrapper);
    }

    @AutoFill(autoFillType = AutoFillTypeEnum.INSERT)
    public Boolean insert(ExportTask task) {
        return mapper.insert(task) > 0;
    }

    public ExportTask getExportTaskByUserId(Long taskId, Long userId) {
        LambdaQueryWrapper<ExportTask> queryWrapper = new QueryWrapper<ExportTask>().lambda();
        queryWrapper.eq(ExportTask::getId, taskId)
                .eq(ExportTask::getExportStatus, ExportStatusEnum.FINISHED.getCode())
                .eq(ExportTask::getCreaterId, userId)
                .last("limit 1");
        return mapper.selectOne(queryWrapper);
    }

    public IPage<ExportTask> getExportTaskListByQuery(ExportTaskPageQueryParam param, Long userId) {
        Page<ExportTask> page = new Page<>(param.getPageIndex(), param.getPageSize());
        LambdaQueryWrapper<ExportTask> queryWrapper = new QueryWrapper<ExportTask>().lambda();
        queryWrapper.eq(ExportTask::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .eq(ExportTask::getCreaterId, userId);
        if (param.getGroupId() != null) {
            queryWrapper.eq(ExportTask::getGroupId, param.getGroupId());
        }
        if (param.getProjectId() != null) {
            queryWrapper.eq(ExportTask::getProjectId, param.getProjectId());
        }
        if (param.getExportStatus() != null) {
            queryWrapper.eq(ExportTask::getExportStatus, param.getExportStatus());
        }
        if (!StringUtils.isEmpty(param.getTaskName())) {
            queryWrapper.like(ExportTask::getTaskName, param.getTaskName());
        }
        if (param.getTaskTimeStart() != null) {
            queryWrapper.ge(ExportTask::getTaskCreateTime, param.getTaskTimeStart());
        }
        if (param.getTaskTimeEnd() != null) {
            queryWrapper.le(ExportTask::getTaskCreateTime, param.getTaskTimeEnd());
        }
        queryWrapper.orderByDesc(ExportTask::getId);
        var pageResult = mapper.selectPage(page, queryWrapper);
        var total = mapper.selectCount(queryWrapper);
        pageResult.setTotal(total);
        return pageResult;
    }

    public ExportTask getExportTaskById(Long taskId) {
        LambdaQueryWrapper<ExportTask> queryWrapper = new QueryWrapper<ExportTask>().lambda();
        queryWrapper.eq(ExportTask::getId, taskId).last("limit 1");
        return mapper.selectOne(queryWrapper);
    }

    @Desensitized
    public List<MemberGroupExport> selectMemberExport(ExportTaskQueryParam param, DesensitizeSetting setting) {
        if (param.getProjectId() != null && param.getBonusPoolId() == null) {
            Project project = projectMapper.selectById(param.getProjectId());
            param.setBonusPoolId(project == null ? null : project.getBonusPoolId());
        }
        return mapper.selectMemberExport(param);
    }

    /**
     * 查询集团下最大的会员Id
     *
     * @param groupId 集团Id
     * @return
     */
    public long selectMaxMemberId(long groupId) {
        return mapper.selectMaxMemberId(groupId);
    }

    public Integer getRunningCount() {
        LambdaQueryWrapper<ExportTask> queryWrapper = new QueryWrapper<ExportTask>().lambda();
        queryWrapper.eq(ExportTask::getExportStatus, ExportStatusEnum.RUNNING.getCode());
        return mapper.selectCount(queryWrapper);
    }

    /**
     * 查询导出用户列表（集团）
     *
     * @param param
     * @return
     */
    @Desensitized
    public List<UserInfoExport> selectGroupUserExport(ExportTaskQueryParam param, DesensitizeSetting setting) {
        return mapper.selectGroupUserExport(param);
    }

    /**
     * 查询导出用户可用积分列表
     *
     * @param param
     * @return
     */
    @Desensitized
    public List<UserBonusExport> selectUserBonusExport(ExportTaskQueryParam param, DesensitizeSetting setting) {
        return mapper.selectUserBonusExport(param);
    }

    /**
     * 查询导出升降级记录列表
     *
     * @param param
     * @return
     */
    @Desensitized
    public List<GradeRecordGroupExport> selectGradeRecordExport(ExportTaskQueryParam param, DesensitizeSetting setting) {
        return mapper.selectGradeRecordExport(param);
    }

    /**
     * 查询导出积分变更记录列表
     *
     * @param param
     * @return
     */
    @Desensitized
    public List<BonusHistoryUserGroupExport> selectBonusHistoryUserExport(ExportTaskQueryParam param, DesensitizeSetting setting) {
        return mapper.selectBonusHistoryUserExport(param);
    }

    /**
     * 查询导出消费积分记录列表
     *
     * @param param
     * @return
     */
    @Desensitized
    public List<ConsBonusHistoryExportWrapper> selectConsBonusHistoryExport(ExportTaskQueryParam param, DesensitizeSetting setting) {
        return mapper.selectConsBonusHistoryExport(param);
    }

    /**
     * 查询支付详情列表
     *
     * @param tradeIds
     * @return
     */
    public List<ConsumePayExportWrapper> selectConsumePayList(List<String> tradeIds, List<Long> projectIds) {
        return mapper.selectConsumePayList(tradeIds, projectIds);
    }

    /**
     * 查询优惠详情列表
     *
     * @param tradeIds
     * @return
     */
    public List<ConsumePromotionExportWrapper> selectConsumePromotionList(List<String> tradeIds, List<Long> projectIds) {
        return mapper.selectConsumePromotionList(tradeIds, projectIds);
    }

    /**
     * 查询导出退货退积分记录列表
     *
     * @param param
     * @return
     */
    @Desensitized
    public List<ReturnBonusHistoryGroupExport> selectReturnBonusHistoryExport(ExportTaskQueryParam param, DesensitizeSetting setting) {
        return mapper.selectReturnBonusHistoryExport(param);
    }

    /**
     * 查询导出客服台积分记录列表
     *
     * @param param
     * @return
     */
    @Desensitized
    public List<CsTicketBonusExportWrapper> selectCsTicketBonusExport(ExportTaskQueryParam param, DesensitizeSetting setting) {
        return mapper.selectCsTicketBonusExport(param);
    }

    /**
     * 查询导出异常积分审核记录列表
     *
     * @param param
     * @return
     */
    @Desensitized
    public List<BonusHistoryAuditExport> selectBonusHistoryAuditExport(ExportTaskQueryParam param, DesensitizeSetting setting) {
        return mapper.selectBonusHistoryAuditExport(param);
    }

    /**
     * 查询积分对账单列表
     *
     * @param param
     * @return
     */
    public List<PointStatementExport> selectPointStatementList(ExportTaskQueryParam param) {
        return mapper.selectPointStatementList(param);
    }

    public List<PointCollectExport> selectProjectBonusList(ExportTaskQueryParam param) {
        return mapper.selectProjectBonusList(param);
    }

    public List<BonusPreClearingCollect> selectBonusPreClearingList(ExportTaskQueryParam param) {
        return mapper.selectBonusPreClearingList(param);
    }

    /**
     * 查询导出业态列表
     *
     * @param param
     * @return
     */
    @Desensitized
    public List<CategoryExport> selectCategoryListExport(ExportTaskQueryParam param, DesensitizeSetting setting) {
        return mapper.selectCategoryListExport(param);
    }

    /**
     * 查询导出商户列表
     *
     * @param param
     * @return
     */
    @Desensitized
    public List<ShopExport> selectShopListExport(ExportTaskQueryParam param, DesensitizeSetting setting) {
        return mapper.selectShopListExport(param);
    }

    /**
     * 查询会员降级进度列表
     *
     * @param param
     * @param setting
     * @return
     */
    @Desensitized
    public List<MemberPreDeExport> selectMemberPreDeListExport(ExportTaskQueryParam param, DesensitizeSetting setting) {
        return mapper.selectMemberPreDeListExport(param);
    }


    /**
     * 导出降级白名单
     *
     * @param param
     * @return
     */
    @Desensitized
    public List<GradeWhiteExport> selectGradeWhiteListExport(ExportTaskQueryParam param, DesensitizeSetting setting) {
        return mapper.selectGradeWhiteListExport(param);
    }

    /**
     * 查询积分清零明细列表
     *
     * @param bonusHistoryUserIds 积分变更记录Id集合
     * @return
     */
    public List<BonusClearDetail> getBonusClearDetails(List<Long> bonusHistoryUserIds) {
        return mapper.getBonusClearDetails(bonusHistoryUserIds);
    }

    @Desensitized
    public List<RiskUserRecordExport> selectRiskUserRecordExport(ExportTaskQueryParam param, DesensitizeSetting setting) {
        var list= mapper.selectRiskUserRecordExport(param);
        return list;
    }
}
