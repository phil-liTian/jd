package com.jd.mallcoo.crm.mp.repository;

import com.alibaba.excel.util.StringUtils;
import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.core.metadata.IPage;
import com.baomidou.mybatisplus.extension.plugins.pagination.Page;
import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.enums.ExportStatusEnum;
import com.jd.mallcoo.crm.mp.aspect.AutoFill;
import com.jd.mallcoo.crm.mp.aspect.AutoFillTypeEnum;
import com.jd.mallcoo.crm.mp.domain.ExportTaskPageQueryParam;
import com.jd.mallcoo.crm.mp.repository.dao.ExportTaskMpMapper;
import com.jd.mallcoo.crm.pojo.ExportTask;
import org.springframework.stereotype.Repository;

import javax.annotation.Resource;

@Repository
public class ExportTaskMpRepository extends ServiceImpl<ExportTaskMpMapper, ExportTask> {
    @Resource
    private ExportTaskMpMapper mapper;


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
}
