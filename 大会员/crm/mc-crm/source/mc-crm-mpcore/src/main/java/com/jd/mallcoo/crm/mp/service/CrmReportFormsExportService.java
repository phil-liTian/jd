package com.jd.mallcoo.crm.mp.service;

import com.jd.mallcoo.crm.code.mp.MpBizCodeEnum;
import com.jd.mallcoo.crm.enums.CreaterStatusEnum;
import com.jd.mallcoo.crm.enums.CreaterTypeEnum;
import com.jd.mallcoo.crm.enums.ExportStatusEnum;
import com.jd.mallcoo.crm.enums.ExportTaskTypeEnum;
import com.jd.mallcoo.crm.exception.BizException;
import com.jd.mallcoo.crm.mp.contract.request.BonusStatementExportTaskInsertRequest;
import com.jd.mallcoo.crm.mp.contract.response.dto.Page;
import com.jd.mallcoo.crm.mp.domain.CrmReportFormsExportPageQueryParam;
import com.jd.mallcoo.crm.mp.domain.CrmReportFormsExportWrapper;
import com.jd.mallcoo.crm.mp.repository.*;
import com.jd.mallcoo.crm.pojo.*;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.text.MessageFormat;
import java.time.LocalDate;
import java.time.LocalDateTime;
import java.time.LocalTime;
import java.util.ArrayList;
import java.util.List;
import java.util.Optional;

/**
 * @author YUANCHENGMAN
 * @date 2020-10-10
 */
@Service
public class CrmReportFormsExportService {

    @Autowired
    private CrmReportFormsExportRepository crmReportFormsExportRepository;

    @Autowired
    private ExportTaskMpRepository exportTaskMpRepository;

    @Autowired
    private OrganizeRepository organizeRepository;

    @Autowired
    private BusinessPoolRepository businessPoolRepository;

    @Autowired
    private ProjectRepository projectRepository;

    public boolean insert(Long groupId, Long bonusPoolId, Integer createrType, LocalDateTime beginTime, LocalDateTime endTime, Long projectId, Long memberPoolId) {
        CrmReportFormsExport export = new CrmReportFormsExport();
        export.setGroupId(groupId);
        if (createrType == 4) {
            Project project = projectRepository.getById(projectId);
            if (project == null) {
                return false;
            }
            export.setBonusPoolId(project.getBonusPoolId());
        } else {
            export.setBonusPoolId(bonusPoolId);
        }

        if (memberPoolId == null) {
            export.setMemberPoolId(0L);
        } else {
            export.setMemberPoolId(memberPoolId);
        }

        export.setCreaterType(createrType);
        export.setCreaterStatus(CreaterStatusEnum.NOT_GENERATE.getCode());
        export.setBeginTime(beginTime);
        export.setEndTime(createrType == CreaterTypeEnum.CLEAR_PRE_BY_STANDARD_TIME.getCode()
                ? LocalDate.now().atTime(0, 0, 0)
                : endTime.toLocalDate().atTime(23, 59, 59, 999));
        if (projectId == null) {
            export.setProjectId(0L);
        } else {
            export.setProjectId(projectId);
        }
        crmReportFormsExportRepository.insert(export);
        return true;
    }

    public Page<CrmReportFormsExportWrapper> getPage(CrmReportFormsExportPageQueryParam param) {
        if (param.getType() == 4 && param.getProjectId() != null) {
            Project project = projectRepository.getById(param.getProjectId());
            if (project != null) {
                param.setBonusPoolId(project.getBonusPoolId());
            } else {
                param.setBonusPoolId(0L);
            }
        }
        long totalCount = crmReportFormsExportRepository.selectCountByCondition(param);
        List<CrmReportFormsExportWrapper> list = new ArrayList<>();

        if (totalCount > 0) {
            list = crmReportFormsExportRepository.selectListByCondition(param);
        }

        return new Page<>(param.getPageIndex(), param.getPageSize(), totalCount, list);
    }

    public boolean insertBonusStatementExportTask(BonusStatementExportTaskInsertRequest request) {
        CrmReportFormsExport export = crmReportFormsExportRepository.getById(request.getReportId());
        if (export == null) {
            throw new BizException(MpBizCodeEnum.CRM_REPORT_FORMS_EXPORT_DATA_NOT_EXIST);
        }

        Organize organize = organizeRepository.getById(export.getGroupId());
        organize = Optional.ofNullable(organize).orElse(new Organize());
        BusinessPool businessPool = businessPoolRepository.getById(export.getBonusPoolId());
        businessPool = Optional.ofNullable(businessPool).orElse(new BusinessPool());

        StringBuilder sqlWhereBuilder = new StringBuilder();
        sqlWhereBuilder.append(MessageFormat.format("AND report_id = {0} AND biz_status = 1 ", export.getId()));
        sqlWhereBuilder.append("@");
        sqlWhereBuilder.append(MessageFormat.format("AND report_id = {0} AND biz_status = 1 ", export.getId()));
        sqlWhereBuilder.append("@");
        sqlWhereBuilder.append(export.getId());

        ExportTask exportTask = new ExportTask();
        exportTask.setGroupId(export.getGroupId());
        exportTask.setProjectId(0L);
        exportTask.setTaskName(getTaskName(export.getCreaterType()));
        exportTask.setExportDataSource(organize.getName() + " - " + businessPool.getName());
        exportTask.setTaskType(getTaskType(export.getCreaterType()));
        exportTask.setSqlWhere(sqlWhereBuilder.toString());
        exportTask.setExportCount(1);
        exportTask.setExportStatus(ExportStatusEnum.WAIT.getCode());
        exportTask.setTaskCreateTime(LocalDateTime.now());

        return exportTaskMpRepository.insert(exportTask);
    }

    public boolean insertBonusClearingExportTask(BonusStatementExportTaskInsertRequest request) {
        CrmReportFormsExport export = crmReportFormsExportRepository.getById(request.getReportId());
        if (export == null) {
            throw new BizException(MpBizCodeEnum.CRM_REPORT_FORMS_EXPORT_DATA_NOT_EXIST);
        }

        Organize organize = organizeRepository.getById(export.getGroupId());
        organize = Optional.ofNullable(organize).orElse(new Organize());
        BusinessPool businessPool = businessPoolRepository.getById(export.getBonusPoolId());
        businessPool = Optional.ofNullable(businessPool).orElse(new BusinessPool());

        StringBuilder sqlWhereBuilder = new StringBuilder();
        sqlWhereBuilder.append(MessageFormat.format("AND report_id = {0} AND biz_status = 1 ", export.getId()));
        sqlWhereBuilder.append("@");
        sqlWhereBuilder.append(export.getId());

        ExportTask exportTask = new ExportTask();
        exportTask.setGroupId(export.getGroupId());
        exportTask.setProjectId(export.getProjectId());
        exportTask.setTaskName(getTaskName(export.getCreaterType()));
        exportTask.setExportDataSource(organize.getName() + " - " + businessPool.getName());
        exportTask.setTaskType(getTaskType(export.getCreaterType()));
        exportTask.setSqlWhere(sqlWhereBuilder.toString());
        exportTask.setExportCount(1);
        exportTask.setExportStatus(ExportStatusEnum.WAIT.getCode());
        exportTask.setTaskCreateTime(LocalDateTime.now());

        return exportTaskMpRepository.insert(exportTask);
    }

    private Integer getTaskType(Integer createrType) {
        if (CreaterTypeEnum.BONUS_STATEMENT.getCode() == createrType) {
            return ExportTaskTypeEnum.POINT_STATEMENT.getCode();
        }

        if (CreaterTypeEnum.CLEAR_PRE_BY_STANDARD_TIME.getCode() == createrType) {
            return ExportTaskTypeEnum.BONUS_PRE_CLEARING_STANDARD.getCode();
        }

        if (CreaterTypeEnum.CLEAR_PRE_BY_BEFORE_TIME.getCode() == createrType) {
            return ExportTaskTypeEnum.BONUS_PRE_CLEARING_BEFOR_TIME.getCode();
        }

        if (CreaterTypeEnum.USER_PRE_CLEAR_BONUS.getCode() == createrType) {
            return ExportTaskTypeEnum.USER_PRE_CLEAR_BONUS.getCode();
        }

        return 0;
    }

    private String getTaskName(Integer createrType) {
        if (CreaterTypeEnum.BONUS_STATEMENT.getCode() == createrType) {
            return "积分对账单";
        }

        if (CreaterTypeEnum.CLEAR_PRE_BY_STANDARD_TIME.getCode() == createrType) {
            return "将清零积分预计算（按标准清零时间）";
        }

        if (CreaterTypeEnum.CLEAR_PRE_BY_BEFORE_TIME.getCode() == createrType) {
            return "将清零积分预计算（指定统计时间）";
        }
        if (CreaterTypeEnum.USER_PRE_CLEAR_BONUS.getCode() == createrType) {
            return "用户积分清零预计算报表";
        }

        return "";
    }
}
