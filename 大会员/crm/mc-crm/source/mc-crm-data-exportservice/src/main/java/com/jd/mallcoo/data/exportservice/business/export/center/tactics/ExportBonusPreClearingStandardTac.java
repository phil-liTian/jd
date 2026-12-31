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
import org.springframework.dao.DataAccessException;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import java.io.FileNotFoundException;
import java.text.MessageFormat;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.ArrayList;
import java.util.Comparator;
import java.util.List;
import java.util.Map;
import java.util.stream.Collectors;

/**
 * 积分清零预计算（按标准时间清零）
 *
 * @author yuanchengman
 * @date 2021-01-21
 */
@Service
public class ExportBonusPreClearingStandardTac extends AbstractExportTaskTacticSuper {
    private Logger logger = LoggerFactory.getLogger(getClass());

    @Autowired
    private ExportTaskRepository exportTaskRepository;

    @Autowired
    private CrmReportFormsExportRepository crmReportFormsExportRepository;

    private String filePath;

    /**
     * sql条件数组
     */
    private String[] sqlWhereArray = new String[2];

    @Override
    protected void handling(ExportTask task) {
        initFilePath(task);
        buildSqlWhereArray(task.getSqlWhere());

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
        } catch (FileNotFoundException e) {
            task.setErrorReason("文件不存在，" + e.toString());
            exportTaskRepository.updateError(task);
        } catch (Exception e) {
            task.setErrorReason(e.toString());
            exportTaskRepository.updateError(task);
        }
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
        super.SaveFile(list, "将清零积分预计算（按标准清零时间）", 1, filePath, task.getTaskName(), null);
    }

    private List<List<Object>> buildExportData(ExportTask task) {
        List<BonusPreClearingCollect> list = getData(task);
        Map<Long, List<BonusPreClearingCollect>> projectDataList = list.stream().collect(Collectors.groupingBy(t -> t.getProjectId()));

        List<Object> headerColumnList = new ArrayList<>();
        List<List<Object>> contentList = new ArrayList<>();

        projectDataList.forEach((key, value) -> {
            List<BonusPreClearingCollect> sortedList = value.stream()
                    .sorted(Comparator.comparing(BonusPreClearingCollect::getCollectTime, Comparator.nullsFirst(LocalDateTime::compareTo)))
                    .collect(Collectors.toList());

            buildHeader(headerColumnList, sortedList);
            List<Object> rowData = buildRowData(sortedList);
            contentList.add(rowData);
        });

        List<List<Object>> data = new ArrayList<>();
        data.add(headerColumnList);
        data.addAll(contentList);

        data.add(new ArrayList<>());
        data.add(ListUtil.of("生成日期：" + getDateString(Long.valueOf(sqlWhereArray[1]))));

        return data;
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

    private void buildHeader(List<Object> headerColumnList, List<BonusPreClearingCollect> bonusPreClearingCollectList) {
        if (!CollectionUtils.isEmpty(headerColumnList)) {
            return;
        }

        headerColumnList.add("商场");

        for (BonusPreClearingCollect collect : bonusPreClearingCollectList) {
            if (collect.getCollectTime() == null) {
                headerColumnList.add("剩余可用总积分");
            } else {
                headerColumnList.add(MessageFormat.format("{0}清零",
                        collect.getCollectTime().format(DateTimeFormatter.ofPattern("yyyy-MM-dd"))));
            }
        }
    }

    private List<BonusPreClearingCollect> getData(ExportTask task) {
        ExportTaskQueryParam param = new ExportTaskQueryParam();
        param.setProjectId(task.getProjectId());
        param.setGroupId(task.getGroupId());
        param.setSqlWhere(sqlWhereArray[0]);

        List<BonusPreClearingCollect> list = exportTaskRepository.selectBonusPreClearingList(param);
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

    private void finishTask(ExportTask task) throws FileNotFoundException {
        String downloadUrl = super.FileZip(filePath);
        task.setDownloadUrl(downloadUrl);
        exportTaskRepository.updateFinished(task);
    }

    private String getDateString(Long reportId) {
        CrmReportFormsExport exportTask = crmReportFormsExportRepository.getById(reportId);
        DateTimeFormatter dateTimeFormatter = DateTimeFormatter.ofPattern("yyyy-MM-dd");
        String beginStr = exportTask.getCreateTime().format(dateTimeFormatter);

        return beginStr;
    }
}
