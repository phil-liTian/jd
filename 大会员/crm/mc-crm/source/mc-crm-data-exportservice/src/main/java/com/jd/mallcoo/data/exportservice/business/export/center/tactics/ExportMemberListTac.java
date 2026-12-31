package com.jd.mallcoo.data.exportservice.business.export.center.tactics;

import com.alibaba.excel.ExcelWriter;
import com.jd.mallcoo.crm.enums.ExportTaskTypeEnum;
import com.jd.mallcoo.crm.mp.desensitize.DesensitizeSetting;
import com.jd.mallcoo.crm.mp.domain.ExportTaskQueryParam;
import com.jd.mallcoo.crm.mp.export.MemberGroupExport;
import com.jd.mallcoo.crm.mp.export.MemberProjectExport;
import com.jd.mallcoo.crm.mp.objmapping.MemberMapping;
import com.jd.mallcoo.crm.pojo.ExportTask;
import com.jd.mallcoo.data.exportservice.business.export.center.AbstractExportTaskTacticSuper;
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
public class ExportMemberListTac extends AbstractExportTaskTacticSuper {
    private Logger LOGGER = LoggerFactory.getLogger(getClass());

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
        int totalCount = 0;
        int fileCount = 0;
        try {
            var memberExportList = new LinkedList<>();
            long maxMemberId = exportTaskRepository.selectMaxMemberId(param.getGroupId());
            //List<MemberGroupExport> list = exportTaskRepository.selectMemberExport(param, JsonUtil.parseObject(task.getDataControl(), DesensitizeSetting.class));
            //if (CollectionUtils.isEmpty(list)) {
            //    task.setDownloadDesc(String.format("总条数:%s条", totalCount));
            //    exportTaskRepository.updateFinished(task);
            //    return;
            //} else {
            var filePath = getFilePath(task.getTaskName());
            var fileName = getFileName(fileNum, filePath, task.getTaskName());
            var excelWriter = getThisExcelWriter(fileName, task.getTaskType(), task.getGroupId());
            var writeSheet = getWriteSheet();
            //if (task.getTaskType() == ExportTaskTypeEnum.MEMBERLISTPROJECT.getCode()) {
            //    List<MemberProjectExport> projectList = MemberMapping.INSTANCE.toProjectList(list);
            //    memberExportList.addAll(projectList);
            //}
            //if (task.getTaskType() == ExportTaskTypeEnum.MEMBERLISTGROUP.getCode()) {
            //    memberExportList.addAll(list);
            //}
            //param.setLastId(list.get(list.size() - 1).getId());
            while (flag) {
                List<MemberGroupExport> _list = exportTaskRepository.selectMemberExport(param, JsonUtil.parseObject(task.getDataControl(), DesensitizeSetting.class));
                if (!CollectionUtils.isEmpty(_list)) {
                    if (fileCount >= task.getExportCount()) {
                        excelWriter.finish();
                        fileNum++;
                        fileCount = 0;
                        fileName = getFileName(fileNum, filePath, task.getTaskName());
                        excelWriter = getThisExcelWriter(fileName, task.getTaskType(), task.getGroupId());
                        writeSheet = getWriteSheet();
                    }
                    if (task.getTaskType() == ExportTaskTypeEnum.MEMBERLISTPROJECT.getCode()) {
                        List<MemberProjectExport> _projectList = MemberMapping.INSTANCE.toProjectList(_list);
                        memberExportList.addAll(_projectList);
                    }
                    if (task.getTaskType() == ExportTaskTypeEnum.MEMBERLISTGROUP.getCode()) {
                        memberExportList.addAll(_list);
                    }
                    param.setLastId(_list.get(_list.size() - 1).getId());
                    if (memberExportList.size() >= writeCount) {
                        fileCount += memberExportList.size();
                        totalCount += memberExportList.size();

                        excelWriter.write(memberExportList, writeSheet);
                        memberExportList.clear();
                    }
                } else {
                    param.setLastId(param.getLastId() + 50000L);
                }

                flag = param.getLastId() < maxMemberId;
            }
            if (!CollectionUtils.isEmpty(memberExportList)) {
                totalCount += memberExportList.size();
                excelWriter.write(memberExportList, writeSheet);
                memberExportList.clear();
            }
            excelWriter.finish();
            var downloadUrl = super.FileZip(filePath);
            task.setDownloadUrl(downloadUrl);
            task.setDownloadDesc(String.format("总条数:%s条", totalCount));
            exportTaskRepository.updateFinished(task);
            //}
        }
        catch (PersistenceException ex){
            LOGGER.error("persistence异常:", ex.toString());
            task.setErrorReason("下载失败，数据库异常");
            exportTaskRepository.updateError(task);
        }
        catch (DataAccessException ex){
            LOGGER.error("mybatis异常:", ex.toString());
            task.setErrorReason("下载失败，数据库异常");
            exportTaskRepository.updateError(task);
        }catch (Exception ex) {
            LOGGER.error("导出会员列表异常", ex);
            task.setErrorReason(ex.toString());
            exportTaskRepository.updateError(task);
        }
    }

    private ExcelWriter getThisExcelWriter(String fileName, Integer taskType, Long groupId) {
        if (taskType == ExportTaskTypeEnum.MEMBERLISTPROJECT.getCode()) {
            return getExcelWriter(fileName, rebuildExcelPropertyValue(groupId, MemberProjectExport.class));
        }
        if (taskType == ExportTaskTypeEnum.MEMBERLISTGROUP.getCode()) {
            return getExcelWriter(fileName, rebuildExcelPropertyValue(groupId, MemberGroupExport.class));
        }
        return getExcelWriter(fileName, rebuildExcelPropertyValue(groupId, MemberGroupExport.class));
    }
}
