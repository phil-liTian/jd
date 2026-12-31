package com.jd.mallcoo.crm.mp.service;

import com.baomidou.mybatisplus.core.metadata.IPage;
import com.jd.mallcoo.crm.mp.domain.ExportTaskPageQueryParam;
import com.jd.mallcoo.crm.mp.repository.DownloadRecordMpRepository;
import com.jd.mallcoo.crm.mp.repository.ExportTaskMpRepository;
import com.jd.mallcoo.crm.pojo.DownloadRecord;
import com.jd.mallcoo.crm.pojo.ExportTask;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import org.springframework.stereotype.Service;

import javax.annotation.Resource;
import java.util.List;

@Service
public class ExportTaskMpService {
    @Resource
    private ExportTaskMpService self;
    @Resource
    private ExportTaskMpRepository exportTaskMpRepository;
    @Resource
    private DownloadRecordMpRepository downloadRecordMpRepository;


    public IPage<ExportTask> getExportTaskList(ExportTaskPageQueryParam param) {
        var userId = AuthContextUtil.getCurrentUser().getId();
        return exportTaskMpRepository.getExportTaskListByQuery(param, userId);
    }

    public ExportTask getExportTaskDetail(Long taskId) {
        return exportTaskMpRepository.getExportTaskById(taskId);
    }

    public List<DownloadRecord> getDownloadRecordList(Long taskId) {
        return downloadRecordMpRepository.getDownloadRecordListByTaskId(taskId);
    }

}
