package com.jd.mallcoo.mp.task.core.job;

import com.jd.mallcoo.mp.common.enums.pqrt.ExportExcelType;
import com.jd.mallcoo.mp.pojo.entity.ExportExcel;
import com.jd.mallcoo.mp.task.core.config.ConfigHelper;
import com.jd.mallcoo.mp.task.core.service.ExportExcelMethodService;
import org.quartz.DisallowConcurrentExecution;
import org.quartz.JobExecutionContext;
import org.quartz.JobExecutionException;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.scheduling.quartz.QuartzJobBean;

import java.io.File;
import java.time.LocalDateTime;
import java.util.List;
import java.util.UUID;

/**
 * 导出投放点数据 Job
 */
@DisallowConcurrentExecution
public class DeliveryPointListJob extends QuartzJobBean {

    private static final Logger logger = LoggerFactory.getLogger(DeliveryPointListJob.class);

    @Autowired
    private ExportExcelMethodService exportExcelSer;

    private static String tempPath = ConfigHelper.ExportPath;
    private static String saveRelativePath = "";
    private static String saveAbsolutePath = "";
    private static String yaSuoFileName = "";

    @Override
    protected void executeInternal(JobExecutionContext context) throws JobExecutionException {
        logger.info("DeliveryPointListJob running at: {}", LocalDateTime.now());
        try {
            export();
        } catch (Exception ex) {
            logger.error("DeliveryPointListJob Error", ex);
        }
    }

    /**
     * 导出数据
     */
    private void export() {
        List<ExportExcel> list = exportExcelSer.getList(ExportExcelType.DeliveryPointList.getCode());
        if (list != null && !list.isEmpty()) {
            File exportDir = new File(ConfigHelper.ExportPath);
            if (!exportDir.exists()) {
                exportDir.mkdirs();
            }

            try {
                for (ExportExcel item : list) {
                    if (item.getFilterExp() == null || item.getFilterExp().isEmpty()) {
                        exportExcelSer.failure(item.getId(), "未检测到查询条件");
                        continue;
                    }

                    // 把数据改为导出中
                    boolean isExportIn = exportExcelSer.checkExportIn(item.getId());
                    if (!isExportIn) {
                        continue;
                    }

                    LocalDateTime dt = LocalDateTime.now();
                    saveRelativePath = "";
                    saveAbsolutePath = ConfigHelper.ExportPath;
                    saveRelativePath = dt.getYear() + "/" + dt.getMonthValue() + "/" + dt.getDayOfMonth() + "/" + item.getUid() + "/DeliveryPoint/";
                    tempPath = saveRelativePath;

                    yaSuoFileName = UUID.randomUUID().toString().replace("-", "");
                    saveRelativePath += "Release/" + yaSuoFileName + "/";
                    saveAbsolutePath += saveRelativePath;
                    tempPath += yaSuoFileName + "/";

                    // TODO: 实现导出逻辑
                    // 1. 查询投放点数据
                    // 2. 生成 Excel 文件
                    // 3. 压缩文件
                    // 4. 上传到服务器
                    // 5. 更新状态

                    logger.info("Processing delivery point export for task: {}", item.getId());
                }
            } catch (Exception ex) {
                logger.error("Export Error", ex);
            }
        }
    }
}
