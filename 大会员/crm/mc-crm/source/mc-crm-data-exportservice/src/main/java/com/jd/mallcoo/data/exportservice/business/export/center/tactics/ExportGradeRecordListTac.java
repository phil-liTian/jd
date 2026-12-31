package com.jd.mallcoo.data.exportservice.business.export.center.tactics;

import com.alibaba.excel.ExcelWriter;
import com.jd.mallcoo.crm.enums.ExportTaskTypeEnum;
import com.jd.mallcoo.data.exportservice.business.export.center.AbstractExportTaskTacticSuper;
import com.jd.mallcoo.crm.mp.desensitize.DesensitizeSetting;
import com.jd.mallcoo.crm.mp.domain.ExportTaskQueryParam;
import com.jd.mallcoo.crm.mp.export.GradeRecordGroupExport;
import com.jd.mallcoo.crm.mp.export.GradeRecordProjectExport;
import com.jd.mallcoo.crm.mp.objmapping.GradeRecordMapping;
import com.jd.mallcoo.crm.pojo.ExportTask;
import com.jd.mallcoo.data.exportservice.repository.ExportTaskRepository;
import com.jd.mallcoo.framework.utils.JsonUtil;
import org.apache.ibatis.exceptions.PersistenceException;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.dao.DataAccessException;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import javax.annotation.Resource;
import java.util.LinkedList;
import java.util.List;

@Service
public class ExportGradeRecordListTac extends AbstractExportTaskTacticSuper {
    private Logger logger = LoggerFactory.getLogger(getClass());
    @Resource
    private ExportTaskRepository exportTaskRepository;

    @Override
    public void handling(ExportTask task) {
        ExportTaskQueryParam param = new ExportTaskQueryParam();
        param.setProjectId(task.getProjectId());
        param.setGroupId(task.getGroupId());
        param.setSqlWhere(task.getSqlWhere());
        param.setLastId(0L);
        param.setPageSize(2000);
        boolean flag = true;
        int fileNum = 1;
        int totalCount=0;
        int fileCount = 0;
        try {
            var gradeRecordExportList = new LinkedList<>();
            List<GradeRecordGroupExport> list = exportTaskRepository.selectGradeRecordExport(param, JsonUtil.parseObject(task.getDataControl(), DesensitizeSetting.class));
            if (CollectionUtils.isEmpty(list)) {
                task.setDownloadDesc(String.format("总条数:%s条", totalCount));
                exportTaskRepository.updateFinished(task);
                return;
            } else {
                var filePath = getFilePath(task.getTaskName());
                var fileName = getFileName(fileNum, filePath, task.getTaskName());
                var excelWriter = getThisExcelWriter(fileName, task.getTaskType());
                var writeSheet = getWriteSheet();
                if (task.getTaskType() == ExportTaskTypeEnum.GRADERECORDLISTPROJECT.getCode()) {
                    List<GradeRecordProjectExport> projectList= GradeRecordMapping.INSTANCE.toProjectList(list);
                    gradeRecordExportList.addAll(projectList);
                }
                if (task.getTaskType() == ExportTaskTypeEnum.GRADERECORDLISTGROUP.getCode()) {
                    gradeRecordExportList.addAll(list);
                }
                param.setLastId(list.get(list.size() - 1).getId());
                while (flag) {
                    List<GradeRecordGroupExport> _list = exportTaskRepository.selectGradeRecordExport(param, JsonUtil.parseObject(task.getDataControl(), DesensitizeSetting.class));
                    if (!CollectionUtils.isEmpty(_list)) {
                        if (fileCount >= task.getExportCount()) {
                            excelWriter.finish();
                            fileNum++;
                            fileCount = 0;
                            fileName = getFileName(fileNum, filePath, task.getTaskName());
                            excelWriter = getThisExcelWriter(fileName, task.getTaskType());
                            writeSheet = getWriteSheet();
                        }
                        if (task.getTaskType() == ExportTaskTypeEnum.GRADERECORDLISTPROJECT.getCode()) {
                            List<GradeRecordProjectExport> _projectList= GradeRecordMapping.INSTANCE.toProjectList(_list);
                            gradeRecordExportList.addAll(_projectList);
                        }
                        if (task.getTaskType() == ExportTaskTypeEnum.GRADERECORDLISTGROUP.getCode()) {
                            gradeRecordExportList.addAll(_list);
                        }
                        param.setLastId(_list.get(_list.size() - 1).getId());
                        if (gradeRecordExportList.size() >= writeCount) {
                            fileCount += gradeRecordExportList.size();
                            totalCount += gradeRecordExportList.size();

                            excelWriter.write(gradeRecordExportList, writeSheet);
                            gradeRecordExportList.clear();
                        }
                    } else {
                        flag = false;
                    }
                }
                if (!CollectionUtils.isEmpty(gradeRecordExportList)) {
                    totalCount += gradeRecordExportList.size();
                    excelWriter.write(gradeRecordExportList, writeSheet);
                    gradeRecordExportList.clear();
                }
                excelWriter.finish();
                var downloadUrl = super.FileZip(filePath);
                task.setDownloadUrl(downloadUrl);
                task.setDownloadDesc(String.format("总条数:%s条", totalCount));
                exportTaskRepository.updateFinished(task);
            }
        }
        catch (PersistenceException ex){
            logger.error("persistence异常:", ex.toString());
            task.setErrorReason("下载失败，数据库异常");
            exportTaskRepository.updateError(task);
        }
        catch (DataAccessException ex){
            logger.error("mybatis异常:", ex.toString());
            task.setErrorReason("下载失败，数据库异常");
            exportTaskRepository.updateError(task);
        }catch (Exception ex) {
            task.setErrorReason(ex.toString());
            exportTaskRepository.updateError(task);
        }
    }
    private ExcelWriter getThisExcelWriter(String fileName, Integer taskType) {
        if (taskType == ExportTaskTypeEnum.GRADERECORDLISTPROJECT.getCode()) {
            return getExcelWriter(fileName, GradeRecordProjectExport.class);
        }
        if (taskType == ExportTaskTypeEnum.GRADERECORDLISTGROUP.getCode()) {
            return getExcelWriter(fileName, GradeRecordGroupExport.class);
        }
        return getExcelWriter(fileName, GradeRecordGroupExport.class);
    }
}
