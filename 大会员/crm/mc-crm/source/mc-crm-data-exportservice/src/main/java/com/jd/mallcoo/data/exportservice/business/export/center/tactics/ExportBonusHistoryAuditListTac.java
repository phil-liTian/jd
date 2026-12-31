package com.jd.mallcoo.data.exportservice.business.export.center.tactics;

import com.jd.mallcoo.data.exportservice.business.export.center.AbstractExportTaskTacticSuper;
import com.jd.mallcoo.crm.mp.desensitize.DesensitizeSetting;
import com.jd.mallcoo.crm.mp.domain.ExportTaskQueryParam;
import com.jd.mallcoo.crm.mp.export.BonusHistoryAuditExport;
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

/**
 * @Author: GYH
 * @Date: 2020/11/25 16:54
 */
@Service
public class ExportBonusHistoryAuditListTac extends AbstractExportTaskTacticSuper {
    @Resource
    private ExportTaskRepository exportTaskRepository;

    private Logger logger = LoggerFactory.getLogger(getClass());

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
            var bonusHistoryAuditExportList = new LinkedList<>();
            List<BonusHistoryAuditExport> list = exportTaskRepository.selectBonusHistoryAuditExport(param, JsonUtil.parseObject(task.getDataControl(), DesensitizeSetting.class));
            if (CollectionUtils.isEmpty(list)) {
                task.setDownloadDesc(String.format("总条数:%s条", totalCount));
                exportTaskRepository.updateFinished(task);
                return;
            } else {
                var filePath = getFilePath(task.getTaskName());
                var fileName = getFileName(fileNum, filePath, task.getTaskName());
                var excelWriter = getExcelWriter(fileName, BonusHistoryAuditExport.class);
                var writeSheet = getWriteSheet();
                bonusHistoryAuditExportList.addAll(list);
                param.setLastId(list.get(list.size() - 1).getId());
                while (flag) {
                    List<BonusHistoryAuditExport> _list = exportTaskRepository.selectBonusHistoryAuditExport(param, JsonUtil.parseObject(task.getDataControl(), DesensitizeSetting.class));
                    if (!CollectionUtils.isEmpty(_list)) {
                        if (fileCount >= task.getExportCount()) {
                            excelWriter.finish();
                            fileNum++;
                            fileCount = 0;
                            fileName = getFileName(fileNum, filePath, task.getTaskName());
                            excelWriter = getExcelWriter(fileName, BonusHistoryAuditExport.class);
                            writeSheet = getWriteSheet();
                        }
                        bonusHistoryAuditExportList.addAll(_list);
                        param.setLastId(_list.get(_list.size() - 1).getId());
                        if (bonusHistoryAuditExportList.size() >= writeCount) {
                            fileCount += bonusHistoryAuditExportList.size();
                            totalCount += bonusHistoryAuditExportList.size();

                            excelWriter.write(bonusHistoryAuditExportList, writeSheet);
                            bonusHistoryAuditExportList.clear();
                        }
                    } else {
                        flag = false;
                    }
                }
                if (!CollectionUtils.isEmpty(bonusHistoryAuditExportList)) {
                    totalCount += bonusHistoryAuditExportList.size();
                    excelWriter.write(bonusHistoryAuditExportList,writeSheet);
                    bonusHistoryAuditExportList.clear();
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
}
