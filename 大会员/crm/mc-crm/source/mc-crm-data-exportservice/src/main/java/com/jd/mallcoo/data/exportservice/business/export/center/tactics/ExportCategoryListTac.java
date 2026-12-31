package com.jd.mallcoo.data.exportservice.business.export.center.tactics;

import com.jd.mallcoo.crm.mp.desensitize.DesensitizeSetting;
import com.jd.mallcoo.crm.mp.domain.ExportTaskQueryParam;
import com.jd.mallcoo.crm.mp.export.CategoryExport;
import com.jd.mallcoo.crm.pojo.Category;
import com.jd.mallcoo.crm.pojo.ExportTask;
import com.jd.mallcoo.data.exportservice.business.export.center.AbstractExportTaskTacticSuper;
import com.jd.mallcoo.data.exportservice.repository.CategoryExportRepository;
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
public class ExportCategoryListTac extends AbstractExportTaskTacticSuper {
    private Logger logger = LoggerFactory.getLogger(getClass());
    @Resource
    private ExportTaskRepository exportTaskRepository;
    @Resource
    private CategoryExportRepository categoryExportRepository;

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
            LinkedList<CategoryExport> categoryExportList = new LinkedList<>();
            List<CategoryExport> list = exportTaskRepository.selectCategoryListExport(param, JsonUtil.parseObject(task.getDataControl(), DesensitizeSetting.class));
            if (CollectionUtils.isEmpty(list)) {
                task.setDownloadDesc(String.format("总条数:%s条", totalCount));
                exportTaskRepository.updateFinished(task);
                return;
            } else {
                list.forEach(x ->{
                    if (x.getLevel() == 2) {
                        Category parentCategory = categoryExportRepository.selectParent(x.getGroupId(), x.getProjectId(), x.getParentId());
                        if (parentCategory != null) {
                            x.setParentName(parentCategory.getName());
                        }
                    }
                });
                var filePath = getFilePath(task.getTaskName());
                var fileName = getFileName(fileNum, filePath, task.getTaskName());
                var excelWriter = getExcelWriter(fileName, CategoryExport.class);
                var writeSheet = getWriteSheet();
                categoryExportList.addAll(list);
                param.setLastId(list.get(list.size() - 1).getId());
                while (flag) {
                    List<CategoryExport> _list = exportTaskRepository.selectCategoryListExport(param, JsonUtil.parseObject(task.getDataControl(), DesensitizeSetting.class));
                    if (!CollectionUtils.isEmpty(_list)) {
                        _list.forEach(x ->{
                            if (x.getLevel() == 2) {
                                Category parentCategory = categoryExportRepository.selectParent(x.getGroupId(), x.getProjectId(), x.getParentId());
                                if (parentCategory != null) {
                                    x.setParentName(parentCategory.getName());
                                }
                            }
                        });
                        if (fileCount >= task.getExportCount()) {
                            excelWriter.finish();
                            fileNum++;
                            fileCount = 0;
                            fileName = getFileName(fileNum, filePath, task.getTaskName());
                            excelWriter = getExcelWriter(fileName, CategoryExport.class);
                            writeSheet = getWriteSheet();
                        }
                        categoryExportList.addAll(_list);
                        param.setLastId(_list.get(_list.size() - 1).getId());
                        if (categoryExportList.size() >= writeCount) {
                            fileCount += categoryExportList.size();
                            totalCount += categoryExportList.size();

                            excelWriter.write(categoryExportList, writeSheet);
                            categoryExportList.clear();
                        }
                    } else {
                        flag = false;
                    }
                }
                if (!CollectionUtils.isEmpty(categoryExportList)) {
                    totalCount += categoryExportList.size();
                    excelWriter.write(categoryExportList, writeSheet);
                    categoryExportList.clear();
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
}
