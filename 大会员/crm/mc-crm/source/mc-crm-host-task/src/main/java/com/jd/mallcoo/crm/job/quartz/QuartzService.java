package com.jd.mallcoo.crm.job.quartz;

import com.baomidou.mybatisplus.extension.plugins.pagination.Page;
import com.jd.mallcoo.crm.job.quartz.vo.JobAndTrigger;
import org.quartz.SchedulerException;

import java.util.Map;

public interface QuartzService {
    /**
     * 添加任务可以传参数
     *
     * @param clazz
     * @param jobName
     * @param groupName
     * @param cronExp
     * @param param
     */
    void addJob(Class clazz, String jobName, String groupName, String cronExp, Map<String, Object> param);

    /**
     * 暂停任务
     *
     * @param name
     * @param groupName
     */
    void pauseJob(String name, String groupName);

    /**
     * 恢复任务
     *
     * @param name
     * @param groupName
     */
    void resumeJob(String name, String groupName);

    /**
     * 更新任务
     *
     * @param name
     * @param groupName
     * @param cronExp
     * @param param
     */
    void updateJob(String name, String groupName, String cronExp, Map<String, Object> param);

    /**
     * 删除任务
     *
     * @param name
     * @param groupName
     */
    void deleteJob(String name, String groupName);

    /**
     * 启动所有任务
     */
    void startAllJobs();

    /**
     * 关闭所有任务
     */
    void shutdownAllJobs();

    /**
     * 查询触发器列表
     *
     * @param pageIndex 页索引
     * @param pageSize  页大小
     * @return
     */
    Page<JobAndTrigger> getTriggerList(int pageIndex, int pageSize);

    /**
     * 立即触发任务
     *
     * @param jogName
     * @param groupName
     */
    void triggerJob(String jogName, String groupName) throws SchedulerException;
}
