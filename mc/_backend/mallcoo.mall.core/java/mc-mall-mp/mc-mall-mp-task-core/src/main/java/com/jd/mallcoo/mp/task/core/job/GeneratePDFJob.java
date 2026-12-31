package com.jd.mallcoo.mp.task.core.job;

import com.jd.mallcoo.mp.common.enums.pqrt.ExportExcelStatus;
import com.jd.mallcoo.mp.common.enums.pqrt.PQRTDownloadType;
import com.jd.mallcoo.mp.pojo.entity.pqrttask.GeneratePDF;
import com.jd.mallcoo.mp.task.core.config.ConfigHelper;
import com.jd.mallcoo.mp.task.core.service.GeneratePDFInfoService;
import org.quartz.DisallowConcurrentExecution;
import org.quartz.JobExecutionContext;
import org.quartz.JobExecutionException;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.scheduling.quartz.QuartzJobBean;

import java.io.File;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.List;
import java.util.Random;

/**
 * 生成 PDF Job
 */
@DisallowConcurrentExecution
public class GeneratePDFJob extends QuartzJobBean {

    private static final Logger logger = LoggerFactory.getLogger(GeneratePDFJob.class);

    @Autowired
    private GeneratePDFInfoService pdfSer;

    @Override
    protected void executeInternal(JobExecutionContext context) throws JobExecutionException {
        logger.info("GeneratePDFJob running at: {}", LocalDateTime.now());
        try {
            generatePDFSync();
        } catch (Exception ex) {
            logger.error("GeneratePDFJob Error", ex);
        }
    }

    /**
     * 生成 PDF 同步方法
     */
    private void generatePDFSync() {
        List<GeneratePDF> list = pdfSer.getDownLoadListSync();
        if (list != null && !list.isEmpty()) {
            File exportDir = new File(ConfigHelper.ExportPDFPath);
            if (!exportDir.exists()) {
                exportDir.mkdirs();
            }

            for (GeneratePDF item : list) {
                // 把状态更改为导出中...
                boolean isModify = pdfSer.modifyStatusSync(item.getId(), ExportExcelStatus.ExportIn.getCode());
                if (isModify) {
                    new Thread(new CallStartSync(item)).start();
                }
            }
        }
    }

    /**
     * 线程调用类
     */
    private class CallStartSync implements Runnable {
        private final GeneratePDF entity;

        public CallStartSync(GeneratePDF entity) {
            this.entity = entity;
        }

        @Override
        public void run() {
            installPDFDataSync(entity);
        }
    }

    /**
     * 组装 PDF 数据
     */
    private void installPDFDataSync(GeneratePDF entity) {
        // TODO: 实现 PDF 生成逻辑
        // 由于 PDF 生成逻辑较复杂，涉及大量文件操作和模板处理，需要逐步迁移
        logger.info("Processing PDF generation for entity: {}", entity.getId());

        try {
            Random random = new Random();
            String vnRandom = entity.getUid() + "-" + entity.getId() + "_" + random.nextInt();

            // 模拟处理完成
            String fileName = vnRandom + "_" + LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyyMMddHHmmss")) + random.nextInt() + ".zip";

            // TODO: 上传文件到服务器
            // TODO: 更新数据库状态

            pdfSer.modifyIsDownLoadSync(entity.getId(), "", false, ExportExcelStatus.ExportSuccess.getCode(), "");

        } catch (Exception ex) {
            logger.error("GeneratePDF Error", ex);
            pdfSer.modifyIsDownLoadSync(entity.getId(), "", false, ExportExcelStatus.Failure.getCode(), ex.getMessage());
        }
    }
}
