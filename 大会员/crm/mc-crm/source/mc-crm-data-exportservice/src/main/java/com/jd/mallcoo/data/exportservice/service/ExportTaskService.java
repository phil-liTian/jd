package com.jd.mallcoo.data.exportservice.service;

import cn.hutool.core.net.URLDecoder;
import com.baomidou.mybatisplus.core.metadata.IPage;
import com.jd.mallcoo.data.exportservice.business.export.center.ExportTaskTacticContext;
import com.jd.mallcoo.crm.mp.domain.ExportTaskPageQueryParam;
import com.jd.mallcoo.crm.mp.repository.*;
import com.jd.mallcoo.crm.pojo.*;
import com.jd.mallcoo.data.exportservice.repository.DownloadRecordRepository;
import com.jd.mallcoo.data.exportservice.repository.ExportTaskRepository;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import org.apache.commons.lang3.StringUtils;
import org.apache.poi.util.StringUtil;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.stereotype.Service;
import org.springframework.transaction.annotation.Transactional;
import org.springframework.util.CollectionUtils;
import org.springframework.util.ResourceUtils;

import javax.annotation.Resource;
import java.io.File;
import java.io.FileNotFoundException;
import java.io.IOException;
import java.nio.charset.StandardCharsets;
import java.text.MessageFormat;
import java.time.LocalDateTime;
import java.util.List;

@Service
public class ExportTaskService {
    @Resource
    private ExportTaskService self;
    @Resource
    private ExportTaskRepository exportTaskRepository;
    @Resource
    private ExportTaskTacticContext exportTaskTacticContext;
    @Resource
    private DownloadRecordRepository downloadRecordRepository;
    @Value("${crm.filepath}")
    private String dirFilepath;
    @Value("${task.runingcount:10}")
    private Integer runingcount;
    @Resource
    private UserRepository userRepository;
    @Resource
    private UserInfoRepository userInfoRepository;
    @Resource
    private UserActiveRepository userActiveRepository;

    public void ExecuteExportTask() {
        var taskRuningCount = exportTaskRepository.getRunningCount();
        if (taskRuningCount >=this.runingcount) {
            return;
        }
        List<ExportTask> taskList = exportTaskRepository.getWaitTask();
        if (!CollectionUtils.isEmpty(taskList)) {
            if (self.updateRuning(taskList)) {
                taskList.forEach(x -> {
                    exportTaskTacticContext.execExport(x);
                });
            }
        }
    }

    @Transactional(rollbackFor = Exception.class)
    public boolean updateRuning(List<ExportTask> taskList) {
        try {
            taskList.forEach(x -> {
                exportTaskRepository.updateRunning(x);
            });
            return true;
        } catch (Exception ex) {
            return false;
        }
    }

    public File getDownloadFile(Long taskId) throws FileNotFoundException {
        var userId = AuthContextUtil.getCurrentUser().getId();
        ExportTask task = exportTaskRepository.getExportTaskByUserId(taskId, userId);
        if (task == null || StringUtils.isEmpty(task.getDownloadUrl())) {
            return null;
        }
        File file = new File(this.dirFilepath, task.getDownloadUrl());
        return file;
    }

    public IPage<ExportTask> getExportTaskList(ExportTaskPageQueryParam param) {
        var userId = AuthContextUtil.getCurrentUser().getId();
        return exportTaskRepository.getExportTaskListByQuery(param, userId);
    }

    public ExportTask getExportTaskDetail(Long taskId) {
        return exportTaskRepository.getExportTaskById(taskId);
    }

    public List<DownloadRecord> getDownloadRecordList(Long taskId) {
        return downloadRecordRepository.getDownloadRecordListByTaskId(taskId);
    }

    public void insertDownloadRecord(DownloadRecord downloadRecord) {
        downloadRecordRepository.insertDownloadRecord(downloadRecord);
    }
}
