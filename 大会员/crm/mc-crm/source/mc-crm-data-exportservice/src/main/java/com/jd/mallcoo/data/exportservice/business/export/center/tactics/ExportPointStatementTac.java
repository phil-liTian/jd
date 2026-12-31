package com.jd.mallcoo.data.exportservice.business.export.center.tactics;

import cn.hutool.core.collection.ListUtil;
import cn.hutool.core.util.RandomUtil;
import com.jd.mallcoo.data.exportservice.business.export.center.AbstractExportTaskTacticSuper;
import com.jd.mallcoo.crm.mp.domain.ExportTaskQueryParam;
import com.jd.mallcoo.crm.mp.export.PointCollectExport;
import com.jd.mallcoo.crm.mp.export.PointStatementExport;
import com.jd.mallcoo.crm.mp.repository.CrmReportFormsExportRepository;
import com.jd.mallcoo.crm.pojo.CrmReportFormsExport;
import com.jd.mallcoo.crm.pojo.ExportTask;
import com.jd.mallcoo.data.exportservice.repository.ExportTaskRepository;
import org.apache.ibatis.exceptions.PersistenceException;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.dao.DataAccessException;
import org.springframework.stereotype.Service;

import java.io.FileNotFoundException;
import java.io.IOException;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

/**
 * 积分对账单导出。
 * 该任务一共有2个sql，需要严格按照顺序来执行sql。<br/>
 * 1. 积分对账单sql <br/>
 * 2. 按商场统计积分sql <br/>
 * 3. reportId
 *
 * @author yuanchengman
 * @date 2021-01-11
 */
@Service
public class ExportPointStatementTac extends AbstractExportTaskTacticSuper {
    private Logger logger = LoggerFactory.getLogger(getClass());

    @Autowired
    private ExportTaskRepository exportTaskRepository;

    @Autowired
    private CrmReportFormsExportRepository crmReportFormsExportRepository;

    /**
     * sql条件数组
     */
    private String[] sqlWhereArray = new String[3];

    private String filePath;

    @Override
    protected void handling(ExportTask task) {
        initFilePath(task);

        buildSqlWhereArray(task.getSqlWhere());

        try {
            exportData(task);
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

    private void exportData(ExportTask task) throws IOException {
        List<List<Object>> pointStatementExports = generatePointStatementSheet(task);
        List<List<Object>> exportList = generateProjectPointSheet(task);

        Map<String, List<List<Object>>> dataMap = new HashMap<>() {{
            put("积分对账单", pointStatementExports);
            put("按项目统计积分情况", exportList);
        }};
        super.saveMultiSheet(dataMap, filePath, task.getTaskName());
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

    private void finishTask(ExportTask task) throws FileNotFoundException {
        String downloadUrl = super.FileZip(filePath);
        task.setDownloadUrl(downloadUrl);
        exportTaskRepository.updateFinished(task);
    }

    /**
     * 生成积分对账单sheet
     *
     * @param task
     * @return
     */
    private List<List<Object>> generatePointStatementSheet(ExportTask task) throws IOException {
        ExportTaskQueryParam param = new ExportTaskQueryParam();
        param.setProjectId(task.getProjectId());
        param.setGroupId(task.getGroupId());
        param.setSqlWhere(sqlWhereArray[0]);

        List<PointStatementExport> exportList = exportTaskRepository.selectPointStatementList(param);

        List<List<Object>> data = new ArrayList<>();
        data.add(ListUtil.of("积分获得商场", "积分使用商场", "本期使用的积分"));
        for (PointStatementExport export : exportList) {
            List<Object> row = new ArrayList<>();
            row.add(export.getPointOriginProjectName());
            row.add(export.getPointUsedProjectName());
            row.add(export.getBonus());
            data.add(row);
        }

        data.add(new ArrayList<>());
        String dateRange = getDateRange(Long.valueOf(sqlWhereArray[2]));
        data.add(ListUtil.of("报表统计时间: " + dateRange));

        return data;
    }

    private String getDateRange(Long reportId) {
        CrmReportFormsExport exportTask = crmReportFormsExportRepository.getById(reportId);
        DateTimeFormatter dateTimeFormatter = DateTimeFormatter.ofPattern("yyyy-MM-dd");
        String beginStr = exportTask.getBeginTime().format(dateTimeFormatter);
        String endStr = exportTask.getEndTime().format(dateTimeFormatter);

        return beginStr + " - " + endStr;
    }

    /**
     * 生成商场统计积分sheet
     *
     * @param task
     * @return
     */
    private List<List<Object>> generateProjectPointSheet(ExportTask task) throws IOException {
        ExportTaskQueryParam param = new ExportTaskQueryParam();
        param.setProjectId(task.getProjectId());
        param.setGroupId(task.getGroupId());
        param.setSqlWhere(sqlWhereArray[1]);

        List<PointCollectExport> exportList = exportTaskRepository.selectProjectBonusList(param);

        List<List<Object>> data = new ArrayList<>();
        data.add(ListUtil.of("商场", "本期获得总积分", "本期消耗总积分", "本期清零积分", "本期差额"));
        for (PointCollectExport export : exportList) {
            List<Object> row = new ArrayList<>();
            row.add(export.getProjectName());
            row.add(export.getTotalBonus());
            row.add(export.getUsedBonus());
            row.add(export.getClearingBonus());
            row.add(export.getDifferenceBonus());
            data.add(row);
        }

        data.add(new ArrayList<>());
        String dateRange = getDateRange(Long.valueOf(sqlWhereArray[2]));
        data.add(ListUtil.of("报表统计时间: " + dateRange));
        data.add(new ArrayList<>(3));
        data.addAll(getTips());

        return data;
    }

    private List<List<Object>> getTips() {
        List<List<Object>> tipList = new ArrayList<>();
        tipList.add(ListUtil.of("1.本期获得总积分：是在“报表统计时间”范围内，在该商场发放的总积分。这个值可以理解为该商场在“报表统计时间”范围内，新增加的积分负债（不考虑使用的）。"));
        tipList.add(ListUtil.of("2.本期消耗总积分：是在“报表统计时间”范围内，消耗（使用）的总积分（不包含清零）为该商场发放的积分值。消耗积分值可以理解为在“报表统计时间”范围内，各商场通过积分扣减业务发生的值。"));
        tipList.add(ListUtil.of("3.本期清零积分：是在“报表统计时间”范围内，该商场发放的积分中被清零的积分值。这个值可以理解为该商场在“报表统计时间”范围内，通过积分清零减少的积分负债。"));
        tipList.add(ListUtil.of("4.本期差额：是在“报表统计时间”范围内，获得总积分减去消耗总积分和清零积分值。这个值可以理解为该商场在“报表统计时间”范围内，积分负债整体增减情况。"));
        return tipList;
    }
}
