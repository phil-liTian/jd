package com.jd.mallcoo.data.exportservice.business.export.center.tactics;

import com.jd.mallcoo.crm.mp.desensitize.DesensitizeSetting;
import com.jd.mallcoo.crm.mp.domain.ExportTaskQueryParam;
import com.jd.mallcoo.crm.mp.export.MemberPreDeExport;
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

/**
 * 导出会员降级进度列表
 *
 * @author yuanchengman
 * @date 2022-04-13
 */
@Service
public class ExportMemberPreDeListTac extends AbstractExportTaskTacticSuper {
    private final Logger logger = LoggerFactory.getLogger(getClass());

    @Resource
    private ExportTaskRepository exportTaskRepository;

    @Override
    protected void handling(ExportTask task) {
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
            var memberPreDeExportList = new LinkedList<>();
            List<MemberPreDeExport> list = exportTaskRepository.selectMemberPreDeListExport(param, JsonUtil.parseObject(task.getDataControl(), DesensitizeSetting.class));
            if (CollectionUtils.isEmpty(list)) {
                task.setDownloadDesc(String.format("总条数:%s条", totalCount));
                exportTaskRepository.updateFinished(task);
            } else {
                var filePath = getFilePath(task.getTaskName());
                var fileName = getFileName(fileNum, filePath, task.getTaskName());
                var excelWriter = getExcelWriter(fileName, MemberPreDeExport.class);
                var writeSheet = getWriteSheet();
                memberPreDeExportList.addAll(list);
                param.setLastId(list.get(list.size() - 1).getId());
                while (flag) {
                    List<MemberPreDeExport> _list = exportTaskRepository.selectMemberPreDeListExport(param, JsonUtil.parseObject(task.getDataControl(), DesensitizeSetting.class));
                    if (!CollectionUtils.isEmpty(_list)) {
                        if (fileCount >= task.getExportCount()) {
                            excelWriter.finish();
                            fileNum++;
                            fileCount = 0;
                            fileName = getFileName(fileNum, filePath, task.getTaskName());
                            excelWriter = getExcelWriter(fileName, MemberPreDeExport.class);
                            writeSheet = getWriteSheet();
                        }
                        memberPreDeExportList.addAll(_list);
                        param.setLastId(_list.get(_list.size() - 1).getId());
                        if (memberPreDeExportList.size() >= writeCount) {
                            fileCount += memberPreDeExportList.size();
                            totalCount += memberPreDeExportList.size();

                            excelWriter.write(memberPreDeExportList, writeSheet);
                            memberPreDeExportList.clear();
                        }
                    } else {
                        flag = false;
                    }
                }
                if (!CollectionUtils.isEmpty(memberPreDeExportList)) {
                    totalCount += memberPreDeExportList.size();
                    excelWriter.write(memberPreDeExportList, writeSheet);
                    memberPreDeExportList.clear();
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
            logger.error("导出会员降级进度列表异常", ex);
            task.setErrorReason(ex.toString());
            exportTaskRepository.updateError(task);
        }
    }
}
