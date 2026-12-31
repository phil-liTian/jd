package com.jd.mallcoo.data.exportservice.business.export.center.tactics;

import cn.hutool.core.util.RandomUtil;
import cn.hutool.core.util.StrUtil;
import com.alibaba.excel.ExcelWriter;
import com.alibaba.fastjson.JSON;
import com.jd.mallcoo.crm.mp.export.UserPreClearBonusCollectExport;
import com.jd.mallcoo.crm.mp.repository.CrmReportFormsExportRepository;
import com.jd.mallcoo.crm.mp.repository.MemberCardConfigRepository;
import com.jd.mallcoo.crm.mp.repository.ProjectRepository;
import com.jd.mallcoo.crm.mp.repository.UserPreClearBonusCollectRepository;
import com.jd.mallcoo.crm.pojo.*;
import com.jd.mallcoo.data.exportservice.business.export.center.AbstractExportTaskTacticSuper;
import com.jd.mallcoo.data.exportservice.repository.ExportTaskRepository;
import com.mysql.cj.util.StringUtils;
import org.apache.ibatis.exceptions.PersistenceException;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.dao.DataAccessException;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.*;
import java.util.stream.Collectors;

@Service
public class ExportUserPreClearBonsTac extends AbstractExportTaskTacticSuper {
    private Logger logger = LoggerFactory.getLogger(getClass());
    @Autowired
    private ExportTaskRepository exportTaskRepository;
    @Autowired
    private CrmReportFormsExportRepository crmReportFormsExportRepository;
    @Autowired
    private UserPreClearBonusCollectRepository userPreClearBonusCollectRepository;
    @Autowired
    private ProjectRepository projectRepository;
    @Autowired
    private MemberCardConfigRepository memberCardConfigRepository;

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
        doListSaveFile(task);
    }

    private void doListSaveFile(ExportTask task) {
        int fileCount = 0;
        int fileTotalCount = 100000;
        task.setExportCount(fileTotalCount);
        //task.setTaskName("会员积分清零预计算报表");
        int fileNum = 1;
        int totalCount = 0;
        if (crmReportFormsExport == null) {
            task.setErrorReason("无下载数据");
            exportTaskRepository.updateError(task);
            return;
        }

        if (!StrUtil.isEmpty(crmReportFormsExport.getFilepath())) {
            task.setDownloadUrl(crmReportFormsExport.getFilepath());
            task.setDownloadDesc("导出成功");
            exportTaskRepository.updateFinished(task);
            return;
        }

        long minid = userPreClearBonusCollectRepository.getMinid(crmReportFormsExport.getId());
        if (minid > 1) {
            minid = minid - 1;
        }

        long maxId = userPreClearBonusCollectRepository.getMaxId(crmReportFormsExport.getId());
        if (maxId == 0) {
            task.setErrorReason("无下载数据");
            exportTaskRepository.updateError(task);
            return;
        }
        Map<Long, Project> dicProject = new LinkedHashMap<>();
        List<Project> projectList = projectRepository.queryListByGroupId(crmReportFormsExport.getGroupId());
        if (!CollectionUtils.isEmpty(projectList)) {
            dicProject = projectList.stream().collect(Collectors.toMap(p -> p.getId(), p -> p, (p1, p2) -> p1));
        }
        Map<Long, MemberCardConfig> dicMemberCardConfig = new LinkedHashMap<>();
        if (crmReportFormsExport.getMemberPoolId() != null && crmReportFormsExport.getMemberPoolId() > 0) {
            List<MemberCardConfig> memberCardConfigs = memberCardConfigRepository.getMemberCardConfig(crmReportFormsExport.getMemberPoolId());
            dicMemberCardConfig = memberCardConfigs.stream().collect(Collectors.toMap(p -> p.getId(), p -> p, (p1, p2) -> p1));
        }

        try {
            var fileName = getFileName(fileNum, filePath, task.getTaskName());
            var excelWriter = getThisExcelWriter(fileName);
            var writeSheet = getWriteSheet();

            List<UserPreClearBonusCollectExport> listExport = new LinkedList<>();
            while (true) {
                List<UserPreClearBonusCollect> list = userPreClearBonusCollectRepository.getUserPreClearBonusCollectList(crmReportFormsExport.getId(), minid, (minid + 500));
                if (!CollectionUtils.isEmpty(list)) {
                    if (fileCount >= task.getExportCount()) {
                        excelWriter.finish();
                        fileNum++;
                        fileCount = 0;
                        fileName = getFileName(fileNum, filePath, task.getTaskName());
                        excelWriter = getThisExcelWriter(fileName);
                        writeSheet = getWriteSheet();
                    }
                    //region UserPreClearBonusCollectExport

                    for (var item : list) {
                        UserPreClearBonusCollectExport myUPB = new UserPreClearBonusCollectExport();
                        myUPB.setUserName(item.getUserName());
                        myUPB.setMobile(item.getMobile());
                        myUPB.setBonusPoolTotalBonus(item.getBonusPoolTotalBonus());
                        myUPB.setProjectTotalBonus(item.getProjectTotalBonus());
                        myUPB.setBonusPoolClearBonus(item.getBonusPoolClearBonus());
                        myUPB.setProjectClearBonus(item.getProjectClearBonus());
                        if (dicMemberCardConfig.containsKey(item.getMemberCardConfigId())) {
                            myUPB.setCardTypeTitle(dicMemberCardConfig.get(item.getMemberCardConfigId()).getTitle());
                        } else {
                            myUPB.setCardTypeTitle("");
                        }
                        if (dicProject.containsKey(item.getSourceProjectId())) {
                            myUPB.setSourceMallName(dicProject.get(item.getSourceProjectId()).getPjName());
                        } else {
                            myUPB.setSourceMallName("");
                        }
                        StringBuilder projectNames = new StringBuilder();
                        List<Long> listPorject = toListLong(item.getClearSourceProjectIds());
                        if (!CollectionUtils.isEmpty(listPorject)) {
                            listPorject = listPorject.stream().distinct().sorted(Comparator.comparing(o -> o)).collect(Collectors.toList());
                            int i = 0;
                            for (var pid : listPorject) {
                                if (dicProject.containsKey(pid)) {
                                    if (i == 0) {
                                        projectNames.append(dicProject.get(pid).getPjName());
                                    } else {
                                        projectNames.append("、"+dicProject.get(pid).getPjName());
                                    }
                                    i++;
                                }
                            }

                        }
                        myUPB.setClearSourceMallName(projectNames.toString());
                        listExport.add(myUPB);

                    }

                    //endregion
//                    List<UserPreClearBonusCollectExport> _list = UserPreClearBonusCollectorMapping.INSTANCE.toExport(list);
//                    listExport.addAll(_list);

                    if (listExport.size() >= writeCount) {
                        fileCount += listExport.size();
                        totalCount += listExport.size();
                        excelWriter.write(listExport, writeSheet);
                        listExport.clear();
                    }
                }

                minid = (minid + 500);
                if (minid >= maxId) {
                    break;
                }
            }

            listExport.add(new UserPreClearBonusCollectExport());
            UserPreClearBonusCollectExport end1 = new UserPreClearBonusCollectExport();
            end1.setMobile("截止日期：" + getEndTimeString());
            UserPreClearBonusCollectExport end2 = new UserPreClearBonusCollectExport();
            end2.setMobile("生成日期：" + getCreateTimeString());
            listExport.add(end1);
            listExport.add(end2);
            if (!CollectionUtils.isEmpty(listExport)) {
                totalCount += listExport.size();
                excelWriter.write(listExport, writeSheet);
                listExport.clear();
            }
            excelWriter.finish();
            var downloadUrl = super.FileZip(filePath);
            task.setDownloadUrl(downloadUrl);
            //task.setDownloadDesc(String.format("总条数:%s条", totalCount));
            task.setDownloadDesc("导出成功");
            exportTaskRepository.updateFinished(task);
            crmReportFormsExportRepository.updatePath(crmReportFormsExport.getId(), downloadUrl);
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

    //region toListLong
    private List<Long> toListLong(String strJosn) {
        if (StringUtils.isNullOrEmpty(strJosn)) {
            return new ArrayList<>();
        }
        try {
            return JSON.parseArray(strJosn, Long.class);
        } catch (Exception ex) {
            return new ArrayList<>();
        }
    }
    //endregion

    private ExcelWriter getThisExcelWriter(String fileName) {
        return getExcelWriter(fileName, UserPreClearBonusCollectExport.class);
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

    private String getEndTimeString() {
        if (crmReportFormsExport == null) {
            return "";
        }
        if (crmReportFormsExport.getEndTime() == null) {
            return "";
        }

        DateTimeFormatter dateTimeFormatter = DateTimeFormatter.ofPattern("yyyy-MM-dd");
        return crmReportFormsExport.getEndTime().format(dateTimeFormatter);
    }

    private String getCreateTimeString() {
        if (crmReportFormsExport == null) {
            return "";
        }
        if (crmReportFormsExport.getCreateTime() == null) {
            return "";
        }

        DateTimeFormatter dateTimeFormatter = DateTimeFormatter.ofPattern("yyyy-MM-dd");
        return crmReportFormsExport.getCreateTime().format(dateTimeFormatter);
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
}
