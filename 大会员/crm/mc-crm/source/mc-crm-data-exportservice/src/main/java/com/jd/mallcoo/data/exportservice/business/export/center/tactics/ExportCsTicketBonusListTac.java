package com.jd.mallcoo.data.exportservice.business.export.center.tactics;

import com.jd.mallcoo.data.exportservice.business.export.center.AbstractExportTaskTacticSuper;
import com.jd.mallcoo.crm.mp.desensitize.DesensitizeSetting;
import com.jd.mallcoo.crm.mp.domain.ConsumePayExportWrapper;
import com.jd.mallcoo.crm.mp.domain.ConsumePromotionExportWrapper;
import com.jd.mallcoo.crm.mp.domain.CsTicketBonusExportWrapper;
import com.jd.mallcoo.crm.mp.domain.ExportTaskQueryParam;
import com.jd.mallcoo.crm.mp.export.ConsumePayExport;
import com.jd.mallcoo.crm.mp.export.ConsumePromotionExport;
import com.jd.mallcoo.crm.mp.export.CsTicketBonusExport;
import com.jd.mallcoo.crm.mp.objmapping.CsTicketBonusMapping;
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
public class ExportCsTicketBonusListTac extends AbstractExportTaskTacticSuper {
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
            var csTicketBonusExportList = new LinkedList<>();
            List<CsTicketBonusExportWrapper> list = exportTaskRepository.selectCsTicketBonusExport(param, JsonUtil.parseObject(task.getDataControl(), DesensitizeSetting.class));
            if (CollectionUtils.isEmpty(list)) {
                task.setDownloadDesc(String.format("总条数:%s条", totalCount));
                exportTaskRepository.updateFinished(task);
                return;
            } else {
                var filePath = getFilePath(task.getTaskName());
                var fileName = getFileName(fileNum, filePath, task.getTaskName());
                var excelWriter = getExcelWriter(fileName, CsTicketBonusExport.class);
                var writeSheet = getWriteSheet();

                List<CsTicketBonusExport> csTicketBonusExports = this.getCsTicketBonusExport(list);
                csTicketBonusExportList.addAll(csTicketBonusExports);
                param.setLastId(list.get(list.size() - 1).getId());
                while (flag) {
                    List<CsTicketBonusExportWrapper> _list = exportTaskRepository.selectCsTicketBonusExport(param, JsonUtil.parseObject(task.getDataControl(), DesensitizeSetting.class));
                    if (!CollectionUtils.isEmpty(_list)) {
                        if (fileCount >= task.getExportCount()) {
                            excelWriter.finish();
                            fileNum++;
                            fileCount = 0;
                            fileName=getFileName(fileNum, filePath, task.getTaskName());
                            excelWriter=getExcelWriter(fileName, CsTicketBonusExport.class);
                            writeSheet=getWriteSheet();
                        }
                        List<CsTicketBonusExport> _csTicketBonusExports = this.getCsTicketBonusExport(_list);
                        csTicketBonusExportList.addAll(_csTicketBonusExports);
                        param.setLastId(_list.get(_list.size() - 1).getId());
                        if (csTicketBonusExportList.size() >= writeCount) {
                            fileCount += csTicketBonusExportList.size();
                            totalCount += csTicketBonusExportList.size();

                            excelWriter.write(csTicketBonusExportList,writeSheet);
                            csTicketBonusExportList.clear();
                        }
                    } else {
                        flag = false;
                    }
                }
                if (!CollectionUtils.isEmpty(csTicketBonusExportList)) {
                    totalCount += csTicketBonusExportList.size();
                    excelWriter.write(csTicketBonusExportList,writeSheet);
                    csTicketBonusExportList.clear();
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
        }catch (DataAccessException ex){
            logger.error("mybatis异常:", ex.toString());
            task.setErrorReason("下载失败，数据库异常");
            exportTaskRepository.updateError(task);
        } catch (Exception ex) {
            task.setErrorReason(ex.toString());
            exportTaskRepository.updateError(task);
        }
    }

    private List<CsTicketBonusExport> getCsTicketBonusExport(List<CsTicketBonusExportWrapper> list) {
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
        List<CsTicketBonusExport> csTicketBonusExports = CsTicketBonusMapping.INSTANCE.toExportList(list);
        return csTicketBonusExports;
    }
}
