package com.jd.mallcoo.mp.task.core.job;

import com.jd.mallcoo.mp.task.core.service.DayuechengShopService;
import org.quartz.DisallowConcurrentExecution;
import org.quartz.JobExecutionContext;
import org.quartz.JobExecutionException;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.scheduling.quartz.QuartzJobBean;

import java.time.LocalDateTime;

/**
 * 大悦城商铺导入定时任务
 * 对应 .NET: DayuechengShopJob.ShopService
 * 功能：读取Excel文件，导入商铺数据到数据库
 */
@DisallowConcurrentExecution
public class DayuechengShopJob extends QuartzJobBean {

    private static final Logger logger = LoggerFactory.getLogger(DayuechengShopJob.class);

    @Autowired
    private DayuechengShopService dayuechengShopService;

    @Override
    protected void executeInternal(JobExecutionContext context) throws JobExecutionException {
        logger.info("DayuechengShopJob running at: {}", LocalDateTime.now());
        try {
            dayuechengShopService.processExcelFiles();
        } catch (Exception ex) {
            logger.error("DayuechengShopJob Error", ex);
        }
    }
}
