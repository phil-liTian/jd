package com.jd.mallcoo.data.exportservice.business.export.center.tactics;

import cn.hutool.core.collection.ListUtil;
import cn.hutool.core.util.RandomUtil;
import com.jd.mallcoo.data.exportservice.business.export.center.AbstractExportTaskTacticSuper;
import com.jd.mallcoo.crm.mp.domain.ExportTaskQueryParam;
import com.jd.mallcoo.crm.mp.repository.CrmReportFormsExportRepository;
import com.jd.mallcoo.crm.pojo.BonusPreClearingCollect;
import com.jd.mallcoo.crm.pojo.CrmReportFormsExport;
import com.jd.mallcoo.crm.pojo.ExportTask;
import com.jd.mallcoo.data.exportservice.repository.ExportTaskRepository;
import org.apache.ibatis.exceptions.PersistenceException;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.context.annotation.Scope;
import org.springframework.dao.DataAccessException;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import java.io.FileNotFoundException;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.ArrayList;
import java.util.Comparator;
import java.util.List;
import java.util.Map;
import java.util.stream.Collectors;

/**
 * @author yuanchengman
 * @date 2021-01-21
 */

@Service
@Scope("prototype")
public class ExportBonusPreClearingBeforTimeTac extends AbstractExportTaskTacticSuper {
    private Logger logger = LoggerFactory.getLogger(getClass());
    @Autowired
    private ExportTaskRepository exportTaskRepository;

    @Autowired
    private CrmReportFormsExportRepository crmReportFormsExportRepository;

    private String filePath;

    private CrmReportFormsExport crmReportFormsExport;

    /**
     * sql条件数组
     */
    private String[] sqlWhereArray = new String[2];

    @Override
    protected void handling(ExportTask task) {
        initFilePath(task);
        buildSqlWhereArray(task.getSqlWhere());
        initReport();

        try {
            List<List<Object>> list = buildExportData(task);
            writeFile(task, list);
            finishTask(task);
        }
        catch (PersistenceException ex){
            logger.error("persistence异常:", ex.toString());
            task.setErrorReason("下载失败，数据库异常");
            exportTaskRepository.updateError(task);
        }catch (DataAccessException ex){
            logger.error("mybatis异常:", ex.toString());
            task.setErrorReason("下载失败，数据库异常");
            exportTaskRepository.updateError(task);
        }
        catch (FileNotFoundException e) {
            task.setErrorReason("文件不存在，" + e.toString());
            exportTaskRepository.updateError(task);
        } catch (Exception e) {
            task.setErrorReason(e.toString());
            exportTaskRepository.updateError(task);
        }
    }

    private List<List<Object>> buildExportData(ExportTask task) {
        List<BonusPreClearingCollect> list = getData(task);
        Map<Long, List<BonusPreClearingCollect>> projectDataList = list.stream().collect(Collectors.groupingBy(t -> t.getProjectId()));

        List<Object> headerColumnList = buildHeader();
        List<List<Object>> contentList = new ArrayList<>();

        projectDataList.forEach((key, value) -> {
            List<BonusPreClearingCollect> sortedList = value.stream()
                    .sorted(Comparator.comparing(BonusPreClearingCollect::getCollectTime, Comparator.nullsFirst(LocalDateTime::compareTo)))
                    .collect(Collectors.toList());

            List<Object> rowData = buildRowData(sortedList);
            contentList.add(rowData);
        });

        List<List<Object>> data = new ArrayList<>();
        data.add(headerColumnList);
        data.addAll(contentList);

        data.add(new ArrayList<>());
        data.add(ListUtil.of("截止日期：" + getDateString()));
        data.add(ListUtil.of("生成日期：" + getCreateTime()));

        return data;
    }

    private List<BonusPreClearingCollect> getData(ExportTask task) {
        ExportTaskQueryParam param = new ExportTaskQueryParam();
        param.setProjectId(task.getProjectId());
        param.setGroupId(task.getGroupId());
        param.setSqlWhere(sqlWhereArray[0]);

        List<BonusPreClearingCollect> list = exportTaskRepository.selectBonusPreClearingList(param);
        return list;
    }

    private List<Object> buildHeader() {
        return ListUtil.of("商场", "剩余可用总积分", "截止日期前要清零积分");
    }

    private List<Object> buildRowData(List<BonusPreClearingCollect> bonusPreClearingCollectList) {
        if (CollectionUtils.isEmpty(bonusPreClearingCollectList)) {
            return new ArrayList<>();
        }

        List<Object> list = new ArrayList<>();
        list.add(bonusPreClearingCollectList.get(0).getProjectName());
        for (BonusPreClearingCollect collect : bonusPreClearingCollectList) {
            list.add(collect.getBonus());
        }
        return list;
    }

    /**
     * 初始化文件路径
     *
     * @param task
     */
    private void initFilePath(ExportTask task) {
        String timeString = LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyyMMddHHmmss"));
        int randomInt = RandomUtil.randomInt(1000, 9999);
        filePath = String.format("temp/%s%s%s", task.getTaskName(), timeString, randomInt);
    }

    private void initReport() {
        crmReportFormsExport = crmReportFormsExportRepository.getById(Long.valueOf(sqlWhereArray[1]));
    }

    /**
     * 构建sql条件数组。
     *
     * @param sqlWhereString sql条件字符串，多个sql必须用@分割。
     */
    private void buildSqlWhereArray(String sqlWhereString) {
        if (sqlWhereString != null) {
            String[] sqlWhereArrayTemp = sqlWhereString.split("@");
            System.arraycopy(sqlWhereArrayTemp, 0, sqlWhereArray, 0, sqlWhereArrayTemp.length);
        }
    }

    private void writeFile(ExportTask task, List<List<Object>> list) throws FileNotFoundException {
        super.SaveFile(list, "将清零积分预计算（指定统计时间）", 1, filePath, task.getTaskName(), null);
    }

    private void finishTask(ExportTask task) throws FileNotFoundException {
        String downloadUrl = super.FileZip(filePath);
        task.setDownloadUrl(downloadUrl);
        exportTaskRepository.updateFinished(task);
    }

    private String getDateString() {
        if (crmReportFormsExport == null) {
            return "";
        }

        DateTimeFormatter dateTimeFormatter = DateTimeFormatter.ofPattern("yyyy-MM-dd");
        return crmReportFormsExport.getEndTime().format(dateTimeFormatter);
    }

    private String getCreateTime() {
        if (crmReportFormsExport == null) {
            return "";
        }

        DateTimeFormatter dateTimeFormatter = DateTimeFormatter.ofPattern("yyyy-MM-dd");
        return crmReportFormsExport.getCreateTime().format(dateTimeFormatter);
    }
}
