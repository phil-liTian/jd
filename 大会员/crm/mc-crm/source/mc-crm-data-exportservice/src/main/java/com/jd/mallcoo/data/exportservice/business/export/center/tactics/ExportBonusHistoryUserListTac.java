package com.jd.mallcoo.data.exportservice.business.export.center.tactics;

import cn.hutool.core.collection.CollUtil;
import com.alibaba.excel.ExcelWriter;
import com.google.common.base.Joiner;
import com.jd.mallcoo.crm.enums.BonusActionEnum;
import com.jd.mallcoo.crm.enums.ExportTaskTypeEnum;
import com.jd.mallcoo.crm.mp.desensitize.DesensitizeSetting;
import com.jd.mallcoo.crm.mp.domain.BonusClearDetail;
import com.jd.mallcoo.crm.mp.domain.ExportTaskQueryParam;
import com.jd.mallcoo.crm.mp.export.BonusHistoryUserGroupExport;
import com.jd.mallcoo.crm.mp.export.BonusHistoryUserProjectExport;
import com.jd.mallcoo.crm.mp.objmapping.BonusHistoryUserMapping;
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
import java.text.MessageFormat;
import java.util.*;
import java.util.stream.Collectors;

/**
 * @Author: GYH
 * @Date: 2020/11/25 16:54
 */
@Service
public class ExportBonusHistoryUserListTac extends AbstractExportTaskTacticSuper {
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
        int totalCount = 0;
        int fileCount = 0;
        try {
            var bonusHistoryUserExportList = new LinkedList<>();
            List<BonusHistoryUserGroupExport> list = exportTaskRepository.selectBonusHistoryUserExport(param, JsonUtil.parseObject(task.getDataControl(), DesensitizeSetting.class));
            if (CollectionUtils.isEmpty(list)) {
                task.setDownloadDesc(String.format("总条数:%s条", totalCount));
                exportTaskRepository.updateFinished(task);
                return;
            } else {
                setBonusClearDetail(task, list);

                var filePath = getFilePath(task.getTaskName());
                var fileName = getFileName(fileNum, filePath, task.getTaskName());
                var excelWriter = getThisExcelWriter(fileName, task.getTaskType());
                var writeSheet = getWriteSheet();
                if (task.getTaskType() == ExportTaskTypeEnum.BONUSHISTORYLISTUSERPROJECT.getCode()) {
                    List<BonusHistoryUserProjectExport> projectList = BonusHistoryUserMapping.INSTANCE.toProjectList(list);
                    bonusHistoryUserExportList.addAll(projectList);
                }
                if (task.getTaskType() == ExportTaskTypeEnum.BONUSHISTORYLISTUSERGROUP.getCode()) {
                    bonusHistoryUserExportList.addAll(list);
                }
                param.setLastId(list.get(list.size() - 1).getId());
                while (flag) {
                    List<BonusHistoryUserGroupExport> _list = exportTaskRepository.selectBonusHistoryUserExport(param, JsonUtil.parseObject(task.getDataControl(), DesensitizeSetting.class));
                    if (!CollectionUtils.isEmpty(_list)) {
                        setBonusClearDetail(task, _list);
                        if (fileCount >= task.getExportCount()) {
                            excelWriter.finish();
                            fileNum++;
                            fileCount = 0;
                            fileName = getFileName(fileNum, filePath, task.getTaskName());
                            excelWriter = getThisExcelWriter(fileName, task.getTaskType());
                            writeSheet = getWriteSheet();
                        }
                        if (task.getTaskType() == ExportTaskTypeEnum.BONUSHISTORYLISTUSERPROJECT.getCode()) {
                            List<BonusHistoryUserProjectExport> _projectList = BonusHistoryUserMapping.INSTANCE.toProjectList(_list);
                            bonusHistoryUserExportList.addAll(_projectList);
                        }
                        if (task.getTaskType() == ExportTaskTypeEnum.BONUSHISTORYLISTUSERGROUP.getCode()) {
                            bonusHistoryUserExportList.addAll(_list);
                        }
                        param.setLastId(_list.get(_list.size() - 1).getId());
                        if (bonusHistoryUserExportList.size() >= writeCount) {
                            fileCount += bonusHistoryUserExportList.size();
                            totalCount += bonusHistoryUserExportList.size();

                            excelWriter.write(bonusHistoryUserExportList, writeSheet);
                            bonusHistoryUserExportList.clear();
                        }
                    } else {
                        flag = false;
                    }
                }
                if (!CollectionUtils.isEmpty(bonusHistoryUserExportList)) {
                    totalCount += bonusHistoryUserExportList.size();
                    excelWriter.write(bonusHistoryUserExportList, writeSheet);
                    bonusHistoryUserExportList.clear();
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

    private void setBonusClearDetail(ExportTask task, List<BonusHistoryUserGroupExport> list) {
        List<BonusHistoryUserGroupExport> bonusClearList = list.stream()
                .filter(t -> t.getBonusAction() == BonusActionEnum.BONUS_CLEAR_REDU.getCode() && t.getProjectId() == 0L)
                .collect(Collectors.toList());

        List<Long> bonusHistoryIds = bonusClearList.stream()
                .map(BonusHistoryUserProjectExport::getId).distinct()
                .collect(Collectors.toList());
        List<BonusClearDetail> bonusClearDetails = getBonusClearDetails(bonusHistoryIds);
        bonusClearList.forEach(t -> {
            List<BonusClearDetail> tempList = bonusClearDetails.stream().filter(p -> Objects.equals(p.getBonusHistoryUserId(), t.getId())).collect(Collectors.toList());
            List<String> detailStringList = tempList.stream().map(p -> MessageFormat.format("项目：{0}({1})，清零积分：{2}；", p.getProjectName(), p.getProjectId().toString(), p.getClearBonus().toString()))
                    .collect(Collectors.toList());
            t.setBonusClearDetails(Joiner.on(",").join(detailStringList));
            t.setProjectId(null);

            if (task.getProjectId() != null && task.getProjectId() > 0L) {
                Optional<BonusClearDetail> first = tempList.stream().filter(p -> Objects.equals(p.getProjectId(), task.getProjectId())).findFirst();
                first.ifPresent(p -> t.setBonus(p.getClearBonus()));
                first.ifPresent(p -> t.setProjectId(p.getProjectId()));
                first.ifPresent(p -> t.setProjectName(p.getProjectName()));
            }
        });
    }

    private ExcelWriter getThisExcelWriter(String fileName, Integer taskType) {
        if (taskType == ExportTaskTypeEnum.BONUSHISTORYLISTUSERPROJECT.getCode()) {
            return getExcelWriter(fileName, BonusHistoryUserProjectExport.class);
        }
        if (taskType == ExportTaskTypeEnum.BONUSHISTORYLISTUSERGROUP.getCode()) {
            return getExcelWriter(fileName, BonusHistoryUserGroupExport.class);
        }
        return getExcelWriter(fileName, BonusHistoryUserGroupExport.class);
    }

    private List<BonusClearDetail> getBonusClearDetails(List<Long> bonusHistoryUserIds) {
        //每500个id查询一次

        if (CollUtil.isEmpty(bonusHistoryUserIds)) {
            return new ArrayList<>();
        }

        List<BonusClearDetail> bonusClearDetails = new ArrayList<>();
        long index = 0;
        List<Long> ids;
        do {
            ids = bonusHistoryUserIds.stream().skip(index * 500L).limit(500L).collect(Collectors.toList());
            if (CollUtil.isNotEmpty(ids)) {
                List<BonusClearDetail> tempList = exportTaskRepository.getBonusClearDetails(ids);
                bonusClearDetails.addAll(tempList);
                index++;
            }
        } while (CollUtil.isNotEmpty(ids));

        return bonusClearDetails;
    }
}
