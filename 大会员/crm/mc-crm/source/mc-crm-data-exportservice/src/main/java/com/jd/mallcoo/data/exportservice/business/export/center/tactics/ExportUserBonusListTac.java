package com.jd.mallcoo.data.exportservice.business.export.center.tactics;

import com.jd.mallcoo.data.exportservice.business.export.center.AbstractExportTaskTacticSuper;
import com.jd.mallcoo.crm.mp.desensitize.DesensitizeSetting;
import com.jd.mallcoo.crm.mp.domain.ExportTaskQueryParam;
import com.jd.mallcoo.crm.mp.domain.UserExpiredBouns;
import com.jd.mallcoo.crm.mp.export.UserBonusExport;
import com.jd.mallcoo.crm.mp.service.BonusService;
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
public class ExportUserBonusListTac extends AbstractExportTaskTacticSuper {
    private Logger logger = LoggerFactory.getLogger(getClass());
    @Resource
    private ExportTaskRepository exportTaskRepository;
    @Resource
    private BonusService bonusService;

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
            LinkedList<UserBonusExport> userBonusExportList = new LinkedList<>();
            List<UserBonusExport> list = exportTaskRepository.selectUserBonusExport(param, JsonUtil.parseObject(task.getDataControl(), DesensitizeSetting.class));
            if (CollectionUtils.isEmpty(list)) {
                task.setDownloadDesc(String.format("总条数:%s条", totalCount));
                exportTaskRepository.updateFinished(task);
                return;
            } else {
                list.forEach(x -> {
                    UserExpiredBouns userExpiredBouns = bonusService.getUserExpiredBouns(x.getBonusPoolId(), x.getUserId());
                    x.setClearBonus(userExpiredBouns.getBonus());
                    x.setClearTime(userExpiredBouns.getClearTime());
                });
                var filePath = getFilePath(task.getTaskName());
                var fileName = getFileName(fileNum, filePath, task.getTaskName());
                var excelWriter = getExcelWriter(fileName, UserBonusExport.class);
                var writeSheet = getWriteSheet();
                userBonusExportList.addAll(list);
                param.setLastId(list.get(list.size() - 1).getId());
                while (flag) {
                    List<UserBonusExport> _list = exportTaskRepository.selectUserBonusExport(param, JsonUtil.parseObject(task.getDataControl(), DesensitizeSetting.class));
                    if (!CollectionUtils.isEmpty(_list)) {
                        _list.forEach(x -> {
                            UserExpiredBouns userExpiredBouns = bonusService.getUserExpiredBouns(x.getBonusPoolId(), x.getUserId());
                            x.setClearBonus(userExpiredBouns.getBonus());
                            x.setClearTime(userExpiredBouns.getClearTime());
                        });
                        if (fileCount >= task.getExportCount()) {
                            excelWriter.finish();
                            fileNum++;
                            fileCount = 0;
                            fileName=getFileName(fileNum, filePath, task.getTaskName());
                            excelWriter=getExcelWriter(fileName, UserBonusExport.class);
                            writeSheet=getWriteSheet();
                        }
                        userBonusExportList.addAll(_list);
                        param.setLastId(_list.get(_list.size() - 1).getId());
                        if (userBonusExportList.size() >= writeCount) {
                            fileCount += userBonusExportList.size();
                            totalCount += userBonusExportList.size();

                            excelWriter.write(userBonusExportList,writeSheet);
                            userBonusExportList.clear();
                        }
                    } else {
                        flag = false;
                    }
                }
                if (!CollectionUtils.isEmpty(userBonusExportList)) {
                    totalCount += userBonusExportList.size();
                    excelWriter.write(userBonusExportList,writeSheet);
                    userBonusExportList.clear();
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
