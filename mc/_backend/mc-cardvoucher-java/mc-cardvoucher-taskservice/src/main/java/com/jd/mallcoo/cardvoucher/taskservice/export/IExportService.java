package com.jd.mallcoo.cardvoucher.taskservice.export;

import com.jd.mallcoo.cardvoucher.entity.task.UserExportTask;

/**
 * Excel导出服务接口
 */
public interface IExportService {

    /**
     * 执行导出任务
     *
     * @param task 用户导出任务
     */
    void export(UserExportTask task);
}
