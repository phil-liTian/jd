package com.jd.mallcoo.crm.job.quartz;

import cn.hutool.core.util.StrUtil;
import com.baomidou.mybatisplus.core.conditions.Wrapper;
import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.extension.plugins.pagination.Page;
import com.jd.mallcoo.crm.job.quartz.entity.CronTriggers;
import com.jd.mallcoo.crm.job.quartz.entity.JobDetails;
import com.jd.mallcoo.crm.job.quartz.entity.Triggers;
import com.jd.mallcoo.crm.job.quartz.repo.CronTriggerRepo;
import com.jd.mallcoo.crm.job.quartz.repo.JobDetailRepo;
import com.jd.mallcoo.crm.job.quartz.repo.TriggerRepo;
import com.jd.mallcoo.crm.job.quartz.vo.JobAndTrigger;
import org.quartz.*;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.stereotype.Service;

import java.util.ArrayList;
import java.util.List;
import java.util.Map;

@Service
public class QuartzServiceImpl implements QuartzService {

    @Value("${spring.quartz.properties.org.quartz.scheduler.instanceName}")
    private String schedName;

    @Autowired
    private Scheduler scheduler;

    @Autowired
    private TriggerRepo triggerRepo;

    @Autowired
    private CronTriggerRepo cronTriggerRepo;

    @Autowired
    private JobDetailRepo jobDetailRepo;

    private static final Logger logger = LoggerFactory.getLogger(QuartzServiceImpl.class);

    @Override
    public void addJob(Class clazz, String name, String groupName, String cronExp, Map<String, Object> param) {
        try {
            JobDetail jobDetail = JobBuilder.newJob(clazz).withIdentity(name, groupName).build();
            CronScheduleBuilder scheduleBuilder = CronScheduleBuilder.cronSchedule(cronExp);
            CronTrigger trigger = TriggerBuilder.newTrigger().withIdentity(name, groupName).withSchedule(scheduleBuilder).build();
            if (param != null) {
                trigger.getJobDataMap().putAll(param);
            }
            //if (scheduler.checkExists(trigger.getKey())) {
            //    scheduler.unscheduleJob(trigger.getKey());
            //    scheduler.deleteJob(jobDetail.getKey());
            //}
            scheduler.scheduleJob(jobDetail, trigger);
        } catch (Exception e) {
            logger.error("addJobErr", e);
        }
    }

    /**
     * 暂停job
     *
     * @param name      任务名称
     * @param groupName 任务所在组名称
     */
    @Override
    public void pauseJob(String name, String groupName) {
        try {
            scheduler.pauseJob(JobKey.jobKey(name, groupName));
        } catch (SchedulerException e) {
            logger.error("pauseJobErr", e);
        }
    }

    /**
     * 恢复job
     *
     * @param name      任务名称
     * @param groupName 任务所在组名称
     */
    @Override
    public void resumeJob(String name, String groupName) {
        try {
            scheduler.resumeJob(JobKey.jobKey(name, groupName));
        } catch (SchedulerException e) {
            logger.error("resumeJobErr", e);
        }
    }


    @Override
    public void updateJob(String name, String groupName, String cronExp, Map<String, Object> param) {
        try {
            TriggerKey triggerKey = TriggerKey.triggerKey(name, groupName);
            CronTrigger trigger = (CronTrigger) scheduler.getTrigger(triggerKey);
            if (cronExp != null) {
                // 表达式调度构建器
                CronScheduleBuilder scheduleBuilder = CronScheduleBuilder.cronSchedule(cronExp);
                // 按新的cronExpression表达式重新构建trigger
                trigger = trigger.getTriggerBuilder().withIdentity(triggerKey).withSchedule(scheduleBuilder).build();
            }

            //修改map
            if (param != null) {
                trigger.getJobDataMap().putAll(param);
            }
            // 按新的trigger重新设置job执行
            scheduler.rescheduleJob(triggerKey, trigger);
        } catch (Exception e) {
            logger.error("updateJobErr", e);
        }
    }

    @Override
    public void deleteJob(String name, String groupName) {
        try {
            scheduler.pauseTrigger(TriggerKey.triggerKey(name, groupName));
            scheduler.unscheduleJob(TriggerKey.triggerKey(name, groupName));
            scheduler.deleteJob(JobKey.jobKey(name, groupName));
        } catch (Exception e) {
            logger.error("deleteJobErr", e);
        }
    }


    /**
     * 启动所有定时任务
     */
    @Override
    public void startAllJobs() {
        try {
            scheduler.start();
        } catch (Exception e) {
            logger.error("startAllJobsErr", e);
        }
    }

    /**
     * 关闭所有定时任务
     */
    @Override
    public void shutdownAllJobs() {
        try {
            if (!scheduler.isShutdown()) {
                // scheduler生命周期结束，无法再 start() 启动
                scheduler.shutdown();
            }
        } catch (Exception e) {
            logger.error("shutdownAllJobsErr", e);
        }
    }

    @Override
    public Page<JobAndTrigger> getTriggerList(int pageIndex, int pageSize) {
        Page<Triggers> page = new Page<>(pageIndex, pageSize);
        Wrapper<Triggers> queryWrapper = new LambdaQueryWrapper<Triggers>().eq(Triggers::getSchedName, schedName);
        Page<Triggers> pageData = triggerRepo.page(page, queryWrapper);
        if (pageData.getSize() == 0L) {
            return new Page<>();
        }

        List<JobAndTrigger> list = new ArrayList<>();

        List<Triggers> records = pageData.getRecords();
        for (Triggers item : records) {
            JobAndTrigger jobAndTrigger = JobMapping.INSTANCE.toJobAndTrigger(item);
            jobAndTrigger.setTriggerStateStr(getTriggerStateStr(item.getTriggerState()));
            CronTriggers cronTrigger = cronTriggerRepo.getByName(item.getSchedName(), item.getTriggerName());
            if (cronTrigger != null) {
                jobAndTrigger.setCronExpression(cronTrigger.getCronExpression());
                jobAndTrigger.setTimeZoneId(cronTrigger.getTimeZoneId());
            }
            JobDetails jobDetail = jobDetailRepo.getByName(item.getSchedName(), item.getJobName(), item.getJobGroup());
            if (jobDetail != null) {
                jobAndTrigger.setJobClassName(jobDetail.getJobClassName());
            }
            list.add(jobAndTrigger);
        }
        Page<JobAndTrigger> resultPage = new Page<>(pageIndex, pageSize, pageData.getTotal());
        resultPage.setRecords(list);
        return resultPage;
    }

    @Override
    public void triggerJob(String jogName, String groupName) throws SchedulerException {
        scheduler.triggerJob(JobKey.jobKey(jogName, groupName));
    }

    private String getTriggerStateStr(String triggerState) {
        if (StrUtil.isEmpty(triggerState)) {
            return "";
        }
        switch (triggerState) {
            case "WAITING":
                return "等待中";
            case "PAUSED":
                return "暂停";
            case "ACQUIRED":
                return "执行中";
            case "BLOCKED":
                return "阻塞";
            case "ERROR":
                return "错误";
        }
        return "";
    }
}
