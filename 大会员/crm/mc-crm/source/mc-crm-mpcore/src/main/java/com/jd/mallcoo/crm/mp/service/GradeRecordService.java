package com.jd.mallcoo.crm.mp.service;

import com.jd.mallcoo.crm.code.mp.MpBizCodeEnum;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.enums.ExportStatusEnum;
import com.jd.mallcoo.crm.enums.ExportTaskTypeEnum;
import com.jd.mallcoo.crm.exception.BizException;
import com.jd.mallcoo.crm.mp.contract.response.dto.Page;
import com.jd.mallcoo.crm.mp.desensitize.DesensitizeCheckUtils;
import com.jd.mallcoo.crm.mp.domain.GradeRecordSimple;
import com.jd.mallcoo.crm.mp.domain.GradeRecordSimplePageQueryParam;
import com.jd.mallcoo.crm.mp.es.context.GradeRecordRepoContext;
import com.jd.mallcoo.crm.mp.repository.ExportTaskMpRepository;
import com.jd.mallcoo.crm.mp.repository.GradeRecordRepository;
import com.jd.mallcoo.crm.mp.repository.OrganizeRepository;
import com.jd.mallcoo.crm.mp.repository.ProjectRepository;
import com.jd.mallcoo.crm.pojo.ExportTask;
import com.jd.mallcoo.crm.pojo.Organize;
import com.jd.mallcoo.crm.pojo.Project;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import javax.annotation.Resource;
import java.text.MessageFormat;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

/**
 * 会员卡等级变更记录
 *
 * @author YUANCHENGMAN
 * @date 2020-09-09
 */
@Service
public class GradeRecordService {

    @Resource
    private GradeRecordRepository gradeRecordRepository;
    @Resource
    private OrganizeRepository organizeRepository;
    @Resource
    private ExportTaskMpRepository exportTaskMpRepository;
    @Resource
    private ProjectRepository projectRepository;
    @Autowired
    private GradeRecordRepoContext gradeRecordRepoContext;

    /**
     * 分页查询等级变更记录（用户或会员）
     *
     * @param param 查询参数
     * @return
     */
    public Page<GradeRecordSimple> getSimplePage(GradeRecordSimplePageQueryParam param) {
        if (param.getProjectId() != null) {
            Project project = projectRepository.selectById(param.getProjectId());
            if (project == null || project.getBizStatus().equals(BizStatusEnum.DELETED.getCode())) {
                throw new BizException(MpBizCodeEnum.PROJECT_NOT_EXISTS);
            }

            param.setMemberPoolId(project.getMemberPoolId());
        }

        GradeRecordRepository gradeRecordRepo = gradeRecordRepoContext.getInstance(param);
        long totalCount = gradeRecordRepo.selectSimpleCount(param);

        List<GradeRecordSimple> list = new ArrayList<>();
        if (totalCount > 0) {
            list = gradeRecordRepo.selectSimpleList(param);
        }

        return new Page<>(param.getPageIndex(), param.getPageSize(), totalCount, list);
    }

    public boolean ExportGradeRecordList(GradeRecordSimplePageQueryParam param) {
        Organize organize = organizeRepository.selectById(param.getGroupId());
        if (organize == null) {
            throw new BizException(MpBizCodeEnum.ORGANIZE_NOT_EXISTS.getCode(), MpBizCodeEnum.ORGANIZE_NOT_EXISTS.getDesc());
        }
        StringBuilder sqlBuilder = new StringBuilder();

        Project project = new Project();
        if (param.getProjectId() != null && param.getProjectId() != 0L) {
            project = projectRepository.selectById(param.getProjectId());
            if (project == null) {
                throw new BizException(MpBizCodeEnum.PROJECT_NOT_EXISTS.getCode(), MpBizCodeEnum.PROJECT_NOT_EXISTS.getDesc());
            }

            param.setMemberPoolId(project.getMemberPoolId());
        }


        if (param.getUserId() != null) {
            sqlBuilder.append(MessageFormat.format(" and gr.user_id={0}", param.getUserId().toString()));
        }
        if (param.getMemberId() != null) {
            sqlBuilder.append(MessageFormat.format(" and gr.member_id={0}", param.getMemberId().toString()));
        }
        if (param.getMemberPoolId() != null) {
            sqlBuilder.append(MessageFormat.format(" and gr.member_pool_id={0}", param.getMemberPoolId().toString()));
        }
        if (param.getGradeChangeType() != null) {
            sqlBuilder.append(MessageFormat.format(" and gr.grade_change_type={0}", param.getGradeChangeType().toString()));
        }
        if (StringUtils.isNotEmpty(param.getCardNo())) {
            sqlBuilder.append(MessageFormat.format(" and gr.card_no=''{0}''", param.getCardNo()));
        }
        if (StringUtils.isNotEmpty(param.getMobile())) {
            sqlBuilder.append(MessageFormat.format(" and gr.mobile=''{0}''", param.getMobile()));
        }
        if (param.getCardTypeAfterId() != null) {
            sqlBuilder.append(MessageFormat.format(" and gr.card_type_after_id={0}", param.getCardTypeAfterId().toString()));
        }
        if (param.getCardTypeBeforeId() != null) {
            sqlBuilder.append(MessageFormat.format(" and gr.card_type_before_id={0}", param.getCardTypeBeforeId().toString()));
        }
        if (param.getCreateTimeStart() != null) {
            sqlBuilder.append(MessageFormat.format(" and gr.create_time>=''{0}''", param.getCreateTimeStart()));
        }
        if (param.getCreateTimeEnd() != null) {
            sqlBuilder.append(MessageFormat.format(" and gr.create_time<''{0}''", param.getCreateTimeEnd()));
        }
        if (param.getGradeType() != null) {
            sqlBuilder.append(MessageFormat.format(" and gr.grade_type={0}", param.getGradeType().toString()));
        }
        ExportTask task = new ExportTask();
        task.setExportStatus(ExportStatusEnum.WAIT.getCode());
        task.setSqlWhere(sqlBuilder.toString());
        task.setGroupId(param.getGroupId());
        task.setProjectId(param.getProjectId());
        if (param.getProjectId() != null && param.getProjectId() != 0L) {
            task.setTaskType(ExportTaskTypeEnum.GRADERECORDLISTPROJECT.getCode());
            task.setTaskName(ExportTaskTypeEnum.GRADERECORDLISTPROJECT.getDesc());
            task.setExportDataSource(MessageFormat.format("{0}-{1}", organize.getName(), project.getPjName()));
        } else {
            task.setTaskType(ExportTaskTypeEnum.GRADERECORDLISTGROUP.getCode());
            task.setTaskName(ExportTaskTypeEnum.GRADERECORDLISTGROUP.getDesc());
            task.setExportDataSource(organize.getName());
        }
        task.setPageSize(2000);
        task.setExportCount(param.getPageSize());
        task.setBizStatus(BizStatusEnum.NORMAL.getCode());
        task.setTaskCreateTime(LocalDateTime.now());
        task.setDataControl(DesensitizeCheckUtils.getDataControl());
        return exportTaskMpRepository.insert(task);
    }
}
