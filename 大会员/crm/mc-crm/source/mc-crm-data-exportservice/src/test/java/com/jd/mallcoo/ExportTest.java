package com.jd.mallcoo;

import com.jd.mallcoo.crm.enums.ExportTaskTypeEnum;
import com.jd.mallcoo.data.exportservice.business.export.center.ExportTaskTacticContext;
import com.jd.mallcoo.crm.mp.repository.UserActiveRepository;
import com.jd.mallcoo.crm.mp.repository.UserInfoRepository;
import com.jd.mallcoo.crm.mp.repository.UserRepository;
import com.jd.mallcoo.crm.pojo.ExportTask;
import com.jd.mallcoo.crm.pojo.User;
import com.jd.mallcoo.crm.pojo.UserActive;
import com.jd.mallcoo.crm.pojo.UserInfo;
import com.jd.mallcoo.data.exportservice.ServiceInitializer;
import com.jd.mallcoo.data.exportservice.repository.ExportTaskRepository;
import org.junit.Test;
import org.junit.runner.RunWith;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.boot.test.context.SpringBootTest;
import org.springframework.test.context.junit4.SpringRunner;

import java.time.LocalDateTime;

/**
 * @author yuanchengman
 * @date 2021-01-12
 */
@SpringBootTest(classes = ServiceInitializer.class)
@RunWith(SpringRunner.class)
public class ExportTest {

    @Autowired
    private ExportTaskTacticContext exportTaskTacticContext;

    @Autowired
    private ExportTaskRepository exportTaskRepository;

    @Autowired
    private UserRepository userRepository;
    @Autowired
    private UserActiveRepository userActiveRepository;
    @Autowired
    private UserInfoRepository userInfoRepository;

    @Test
    public void test100()
    {
        ExportTask task=exportTaskRepository.getExportTaskById(1094L);
        task.setExportStatus(1);
        exportTaskTacticContext.execExport(task);
    }

    /**
     * 积分对账单导出
     */
    @Test
    public void test1() {
        StringBuilder sqlWhereBuilder = new StringBuilder();
        sqlWhereBuilder.append("AND report_id = 1 AND biz_status = 1 ");
        sqlWhereBuilder.append("@");
        sqlWhereBuilder.append("AND report_id = 1 AND biz_status = 1 ");
        sqlWhereBuilder.append("@");
        sqlWhereBuilder.append("1");

        ExportTask task = new ExportTask();
        task.setId(0L);
        task.setGroupId(179L);
        task.setProjectId(0L);
        task.setTaskName(ExportTaskTypeEnum.POINT_STATEMENT.getDesc());
        task.setTaskType(ExportTaskTypeEnum.POINT_STATEMENT.getCode());
        task.setSqlWhere(sqlWhereBuilder.toString());
        task.setPageSize(0);
        task.setExportCount(0);
        task.setExportDataSource("");
        task.setExportStatus(0);
        task.setErrorReason("");
        task.setTaskCreateTime(LocalDateTime.now());
        task.setTaskFinishTime(LocalDateTime.now());
        task.setDownloadDesc("");
        task.setDownloadUrl("");
        task.setCreaterId(0L);
        task.setCreater("");
        task.setCreateTime(LocalDateTime.now());
        task.setBizStatus(1);
        task.setIsDelete(0);

        exportTaskTacticContext.execExport(task);
    }

    @Test
    public void test2() {
        ExportTask exportTask = exportTaskRepository.getById(73);
        exportTaskTacticContext.execExport(exportTask);
    }

    /**
     * 将清零积分预计算（按标准清零时间）
     */
    @Test
    public void test3() {
        StringBuilder sqlWhereBuilder = new StringBuilder();
        sqlWhereBuilder.append("AND report_id = 7 AND biz_status = 1 ");
        sqlWhereBuilder.append("@");
        sqlWhereBuilder.append("7");

        ExportTask task = new ExportTask();
        task.setId(0L);
        task.setGroupId(179L);
        task.setProjectId(0L);
        task.setTaskName(ExportTaskTypeEnum.BONUS_PRE_CLEARING_STANDARD.getDesc());
        task.setTaskType(ExportTaskTypeEnum.BONUS_PRE_CLEARING_STANDARD.getCode());
        task.setSqlWhere(sqlWhereBuilder.toString());
        task.setPageSize(0);
        task.setExportCount(0);
        task.setExportDataSource("");
        task.setExportStatus(0);
        task.setErrorReason("");
        task.setTaskCreateTime(LocalDateTime.now());
        task.setTaskFinishTime(LocalDateTime.now());
        task.setDownloadDesc("");
        task.setDownloadUrl("");
        task.setCreaterId(0L);
        task.setCreater("");
        task.setCreateTime(LocalDateTime.now());
        task.setBizStatus(1);
        task.setIsDelete(0);

        exportTaskTacticContext.execExport(task);
    }

    /**
     * 将清零积分预计算（指定统计时间）
     */
    @Test
    public void test4() {
        StringBuilder sqlWhereBuilder = new StringBuilder();
        sqlWhereBuilder.append("AND report_id = 8 AND biz_status = 1 ");
        sqlWhereBuilder.append("@");
        sqlWhereBuilder.append("6");

        ExportTask task = new ExportTask();
        task.setId(0L);
        task.setGroupId(179L);
        task.setProjectId(0L);
        task.setTaskName(ExportTaskTypeEnum.BONUS_PRE_CLEARING_BEFOR_TIME.getDesc());
        task.setTaskType(ExportTaskTypeEnum.BONUS_PRE_CLEARING_BEFOR_TIME.getCode());
        task.setSqlWhere(sqlWhereBuilder.toString());
        task.setPageSize(0);
        task.setExportCount(0);
        task.setExportDataSource("");
        task.setExportStatus(0);
        task.setErrorReason("");
        task.setTaskCreateTime(LocalDateTime.now());
        task.setTaskFinishTime(LocalDateTime.now());
        task.setDownloadDesc("");
        task.setDownloadUrl("");
        task.setCreaterId(0L);
        task.setCreater("");
        task.setCreateTime(LocalDateTime.now());
        task.setBizStatus(1);
        task.setIsDelete(0);

        exportTaskTacticContext.execExport(task);
    }
    @Test
    public void testCreateUser() {
        for (int i = 0; i < 300000; i++) {
            User newUser=new User();
            newUser.setGroupId(219L);
            newUser.setProjectId(281L);
            newUser.setMobile("15555555555");
            newUser.setBizStatus(1);
            newUser.setIsDelete(0);
            newUser.setDataSource(17L);
            userRepository.insertUser(newUser);
            UserInfo ui=new UserInfo();
            ui.setUserId(newUser.getId());
            ui.setGroupId(219L);
            ui.setUserName("测试导出");
            ui.setAddress("测试地址");
            ui.setAge(10);
            userInfoRepository.insert(ui);
            UserActive ua=new UserActive();
            ua.setUserId(newUser.getId());
            ua.setGroupId(219L);
            ua.setProjectId(281L);
            ua.setActiveTime(LocalDateTime.now());
            ua.setBizStatus(1);
            ua.setIsDelete(0);
            userActiveRepository.insert(ua);
        }

    }
}
