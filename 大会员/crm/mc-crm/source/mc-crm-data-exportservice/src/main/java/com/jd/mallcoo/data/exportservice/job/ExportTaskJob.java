package com.jd.mallcoo.data.exportservice.job;

import com.jd.mallcoo.data.exportservice.service.ExportTaskService;
import org.quartz.DisallowConcurrentExecution;
import org.quartz.JobExecutionContext;
import org.quartz.JobExecutionException;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.scheduling.quartz.QuartzJobBean;
import org.springframework.stereotype.Component;

import javax.annotation.Resource;

@Component
@DisallowConcurrentExecution
public class ExportTaskJob extends QuartzJobBean {
    private static final Logger logger = LoggerFactory.getLogger(ExportTaskJob.class);
    @Resource
    private ExportTaskService exportTaskService;

    //@Async
    //@Scheduled(fixedDelay = (1000 * 3))
    //public void ExecExport() {
    //    try {
    //        exportTaskService.ExecuteExportTask();
    //    } catch (Exception ex) {
    //        logger.error("ExecExport", ex);
    //    }
    //}

    @Override
    protected void executeInternal(JobExecutionContext context) throws JobExecutionException {
        try {
            exportTaskService.ExecuteExportTask();
        } catch (Exception ex) {
            logger.error("ExecExport", ex);
        }
    }
}
