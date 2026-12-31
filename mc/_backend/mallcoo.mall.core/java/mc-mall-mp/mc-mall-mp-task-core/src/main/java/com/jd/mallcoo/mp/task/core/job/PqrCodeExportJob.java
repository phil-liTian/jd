package com.jd.mallcoo.mp.task.core.job;

import com.jd.mallcoo.mp.task.core.service.PqrCodeExportService;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.scheduling.annotation.Scheduled;
import org.springframework.stereotype.Component;

/**
 * 带参二维码导出 Job（ExportType=905）
 * 对应 mc-mall-platform: ExportTaskJob.execExport
 */
@Component
public class PqrCodeExportJob {

    private static final Logger logger = LoggerFactory.getLogger(PqrCodeExportJob.class);

    @Autowired
    private PqrCodeExportService pqrCodeExportService;

    @Scheduled(fixedDelay = 3000)
    public void execExport() {
        try {
            pqrCodeExportService.executeExportTask();
        } catch (Exception e) {
            logger.error("PqrCodeExportJob error", e);
        }
    }
}
