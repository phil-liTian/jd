package com.jd.mallcoo.data.exportservice.business.export.center.tactics;

import com.alibaba.excel.ExcelWriter;
import com.jd.mallcoo.crm.enums.ExportTaskTypeEnum;
import com.jd.mallcoo.data.exportservice.business.export.center.AbstractExportTaskTacticSuper;
import com.jd.mallcoo.crm.mp.desensitize.DesensitizeSetting;
import com.jd.mallcoo.crm.mp.domain.ConsBonusHistoryExportWrapper;
import com.jd.mallcoo.crm.mp.domain.ConsumePayExportWrapper;
import com.jd.mallcoo.crm.mp.domain.ConsumePromotionExportWrapper;
import com.jd.mallcoo.crm.mp.domain.ExportTaskQueryParam;
import com.jd.mallcoo.crm.mp.export.ConsBonusHistoryGroupExport;
import com.jd.mallcoo.crm.mp.export.ConsBonusHistoryProjectExport;
import com.jd.mallcoo.crm.mp.export.ConsumePayExport;
import com.jd.mallcoo.crm.mp.export.ConsumePromotionExport;
import com.jd.mallcoo.crm.mp.objmapping.ConsBonusHistoryMapping;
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
import java.util.ArrayList;
import java.util.LinkedList;
import java.util.List;
import java.util.stream.Collectors;

@Service
public class ExportConsBonusHistoryListTac extends AbstractExportTaskTacticSuper {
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
            var consBonusHistoryExportList = new LinkedList<>();
            List<ConsBonusHistoryExportWrapper> list = exportTaskRepository.selectConsBonusHistoryExport(param, JsonUtil.parseObject(task.getDataControl(), DesensitizeSetting.class));
            if (CollectionUtils.isEmpty(list)) {
                task.setDownloadDesc(String.format("总条数:%s条", totalCount));
                exportTaskRepository.updateFinished(task);
                return;
            } else {
                var filePath = getFilePath(task.getTaskName());
                var fileName = getFileName(fileNum, filePath, task.getTaskName());
                var excelWriter = getThisExcelWriter(fileName, task.getTaskType());
                var writeSheet = getWriteSheet();

                List<ConsBonusHistoryGroupExport> groupExports = getConsHistoryGroupExport(list);
                if (task.getTaskType() == ExportTaskTypeEnum.CONSBONUSHISTORYLISTPROJECT.getCode()) {
                    List<ConsBonusHistoryProjectExport> projectList = ConsBonusHistoryMapping.INSTANCE.toProjectList(groupExports);
                    consBonusHistoryExportList.addAll(projectList);
                }
                if (task.getTaskType() == ExportTaskTypeEnum.CONSBONUSHISTORYLISTGROUP.getCode()) {
                    consBonusHistoryExportList.addAll(groupExports);
                }
                param.setLastId(list.get(list.size() - 1).getId());
                while (flag) {
                    List<ConsBonusHistoryExportWrapper> _list = exportTaskRepository.selectConsBonusHistoryExport(param, JsonUtil.parseObject(task.getDataControl(), DesensitizeSetting.class));
                    if (!CollectionUtils.isEmpty(_list)) {
                        if (fileCount >= task.getExportCount()) {
                            excelWriter.finish();
                            fileNum++;
                            fileCount = 0;
                            fileName = getFileName(fileNum, filePath, task.getTaskName());
                            excelWriter = getThisExcelWriter(fileName, task.getTaskType());
                            writeSheet = getWriteSheet();
                        }
                        List<ConsBonusHistoryGroupExport> _groupExports = getConsHistoryGroupExport(_list);
                        if (task.getTaskType() == ExportTaskTypeEnum.CONSBONUSHISTORYLISTPROJECT.getCode()) {
                            List<ConsBonusHistoryProjectExport> _projectList = ConsBonusHistoryMapping.INSTANCE.toProjectList(_groupExports);
                            consBonusHistoryExportList.addAll(_projectList);
                        }
                        if (task.getTaskType() == ExportTaskTypeEnum.CONSBONUSHISTORYLISTGROUP.getCode()) {
                            consBonusHistoryExportList.addAll(_groupExports);
                        }
                        param.setLastId(_list.get(_list.size() - 1).getId());
                        if (consBonusHistoryExportList.size() >= writeCount) {
                            fileCount += consBonusHistoryExportList.size();
                            totalCount += consBonusHistoryExportList.size();

                            excelWriter.write(consBonusHistoryExportList, writeSheet);
                            consBonusHistoryExportList.clear();
                        }
                    } else {
                        flag = false;
                    }
                }
                if (!CollectionUtils.isEmpty(consBonusHistoryExportList)) {
                    totalCount += consBonusHistoryExportList.size();
                    excelWriter.write(consBonusHistoryExportList, writeSheet);
                    consBonusHistoryExportList.clear();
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

    private List<ConsBonusHistoryGroupExport> getConsHistoryGroupExport(List<ConsBonusHistoryExportWrapper> list) {
        List<String> tradeIds = new ArrayList<>();
        List<Long> tempProjectIds = new ArrayList<>();
        list.stream().forEach(t -> {
            tradeIds.add(t.getTradeId());
            tempProjectIds.add(t.getProjectId());
        });
        List<Long> projectIds = tempProjectIds.stream().distinct().collect(Collectors.toList());
        List<ConsumePayExportWrapper> consumePayList = exportTaskRepository.selectConsumePayList(tradeIds, projectIds);
        List<ConsumePromotionExportWrapper> consumePromotionList = exportTaskRepository.selectConsumePromotionList(tradeIds, projectIds);
        list.forEach(x ->
                x.setConsumePayList(JsonUtil.serialize(consumePayList.stream().filter(f -> f.getTradeId().equals(x.getTradeId()) && f.getProjectId().equals(x.getProjectId())).map(m -> new ConsumePayExport(m.getPayNo(), m.getAmount(), m.getPayType())).collect(Collectors.toList())))
        );
        list.forEach(x ->
                x.setConsumePromotionList(JsonUtil.serialize(consumePromotionList.stream().filter(f -> f.getTradeId().equals(x.getTradeId()) && f.getProjectId().equals(x.getProjectId())).map(m -> new ConsumePromotionExport(m.getNo(), m.getRuleNo(), m.getAmount(), m.getPromotionType(), m.getCpDesc())).collect(Collectors.toList())))
        );
        List<ConsBonusHistoryGroupExport> groupExports = ConsBonusHistoryMapping.INSTANCE.toGroupList(list);
        return groupExports;
    }

    private ExcelWriter getThisExcelWriter(String fileName, Integer taskType) {
        if (taskType == ExportTaskTypeEnum.CONSBONUSHISTORYLISTPROJECT.getCode()) {
            return getExcelWriter(fileName, ConsBonusHistoryProjectExport.class);
        }
        if (taskType == ExportTaskTypeEnum.CONSBONUSHISTORYLISTGROUP.getCode()) {
            return getExcelWriter(fileName, ConsBonusHistoryGroupExport.class);
        }
        return getExcelWriter(fileName, ConsBonusHistoryGroupExport.class);
    }
}
