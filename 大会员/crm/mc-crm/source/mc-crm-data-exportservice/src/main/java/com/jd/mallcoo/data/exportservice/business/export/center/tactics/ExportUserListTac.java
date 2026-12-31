package com.jd.mallcoo.data.exportservice.business.export.center.tactics;

import com.jd.mallcoo.crm.mp.desensitize.DesensitizeSetting;
import com.jd.mallcoo.crm.mp.domain.ExportTaskQueryParam;
import com.jd.mallcoo.crm.mp.domain.ProjectBase;
import com.jd.mallcoo.crm.mp.export.UserInfoExport;
import com.jd.mallcoo.crm.pojo.ExportTask;
import com.jd.mallcoo.data.exportservice.business.export.center.AbstractExportTaskTacticSuper;
import com.jd.mallcoo.data.exportservice.repository.ExportTaskRepository;
import com.jd.mallcoo.data.exportservice.repository.ProjectExportRepository;
import com.jd.mallcoo.framework.utils.JsonUtil;
import org.apache.commons.beanutils.ConvertUtils;
import org.apache.commons.lang3.StringUtils;
import org.apache.ibatis.exceptions.PersistenceException;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.dao.DataAccessException;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import javax.annotation.Resource;
import java.util.Arrays;
import java.util.LinkedList;
import java.util.List;
import java.util.stream.Collectors;

@Service
public class ExportUserListTac extends AbstractExportTaskTacticSuper {
    private Logger logger = LoggerFactory.getLogger(getClass());
    @Resource
    private ExportTaskRepository exportTaskRepository;
    @Resource
    private ProjectExportRepository projectExportRepository;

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
            LinkedList<UserInfoExport> userExportList = new LinkedList<>();
            List<UserInfoExport> list = exportTaskRepository.selectGroupUserExport(param, JsonUtil.parseObject(task.getDataControl(), DesensitizeSetting.class));
            if (CollectionUtils.isEmpty(list)) {
                task.setDownloadDesc(String.format("总条数:%s条", totalCount));
                exportTaskRepository.updateFinished(task);
                return;
            } else {
                var filePath = getFilePath(task.getTaskName());
                var fileName = getFileName(fileNum, filePath, task.getTaskName());
                var excelWriter = getExcelWriter(fileName, rebuildExcelPropertyValue(task.getGroupId(), UserInfoExport.class));
                var writeSheet = getWriteSheet();
                var newList = getProjectNameUserList(list);
                userExportList.addAll(newList);
                param.setLastId(list.get(list.size() - 1).getUserId());
                while (flag) {
                    List<UserInfoExport> _list = exportTaskRepository.selectGroupUserExport(param, JsonUtil.parseObject(task.getDataControl(), DesensitizeSetting.class));
                    if (!CollectionUtils.isEmpty(_list)) {
                        if (fileCount >= task.getExportCount()) {
                            excelWriter.finish();
                            fileNum++;
                            fileCount = 0;
                            fileName = getFileName(fileNum, filePath, task.getTaskName());
                            excelWriter = getExcelWriter(fileName, UserInfoExport.class);
                            writeSheet = getWriteSheet();
                        }
                        var _newList = getProjectNameUserList(_list);
                        userExportList.addAll(_newList);
                        param.setLastId(_list.get(_list.size() - 1).getUserId());
                        if (userExportList.size() >= writeCount) {
                            fileCount += userExportList.size();
                            totalCount += userExportList.size();

                            excelWriter.write(userExportList, writeSheet);
                            userExportList.clear();
                        }
                    } else {
                        flag = false;
                    }
                }
                if (!CollectionUtils.isEmpty(userExportList)) {
                    totalCount += userExportList.size();
                    excelWriter.write(userExportList, writeSheet);
                    userExportList.clear();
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

    private List<UserInfoExport> getProjectNameUserList(List<UserInfoExport> userList) {
        var notNullUserList = userList.stream().filter(t -> StringUtils.isNotBlank(t.getProjectIds())).collect(Collectors.toList());
        String strProjectIds = notNullUserList.stream().map(t -> t.getProjectIds()).collect(Collectors.joining(","));
        String[] projectIds = Arrays.stream(strProjectIds.split(",")).distinct().collect(Collectors.toList()).toArray(String[]::new);
        if (projectIds.length > 0) {
            List<Long> ids = Arrays.asList((Long[]) ConvertUtils.convert(projectIds, Long.class));
            List<ProjectBase> projectBases = projectExportRepository.selectProjectNamesById(ids);
            for (UserInfoExport user : notNullUserList) {
                String[] userStrProjectIds = user.getProjectIds().split(",");
                List<Long> userProjectIds = Arrays.asList((Long[]) ConvertUtils.convert(userStrProjectIds, Long.class));
                user.setProjectName(projectBases.stream().filter(t -> userProjectIds.contains(t.getId())).map(t -> t.getName()).collect(Collectors.joining(",")));
            }
        }
        return userList;
    }
}
