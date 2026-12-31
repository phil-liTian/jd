package com.jd.mallcoo.mp.task.core.job;


import com.jd.mallcoo.mp.common.enums.pqrt.ExportExcelStatus;
import com.jd.mallcoo.mp.pojo.entity.pqrtcode.DeliveryPoint;
import com.jd.mallcoo.mp.pojo.entity.pqrttask.GenerateQRCode;
import com.jd.mallcoo.mp.task.core.config.ConfigHelper;
import com.jd.mallcoo.mp.task.core.service.DeliveryPointService;
import com.jd.mallcoo.mp.task.core.service.GenerateQRCodeService;
import com.jd.mallcoo.mp.task.core.service.SmallTicketQrCodeInfoService;
import org.quartz.DisallowConcurrentExecution;
import org.quartz.JobExecutionContext;
import org.quartz.JobExecutionException;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.scheduling.quartz.QuartzJobBean;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 回调二维码 Job
 * 查询因特殊原因一段时间都没有生成的数据
 */
@DisallowConcurrentExecution
public class CallBackQRCodeJob extends QuartzJobBean {

    private static final Logger logger = LoggerFactory.getLogger(CallBackQRCodeJob.class);

    @Autowired
    private GenerateQRCodeService createCodeSer;

    @Autowired
    private SmallTicketQrCodeInfoService ticketInfoSer;

    @Autowired
    private DeliveryPointService dpSer;

    @Override
    protected void executeInternal(JobExecutionContext context) throws JobExecutionException {
        logger.info("CallBackQRCodeJob running at: {}", LocalDateTime.now());
        try {
            getQRCode();
        } catch (Exception ex) {
            logger.error("CallBackQRCodeJob Error", ex);
        }
    }

    /**
     * 查询由于其他原因导致一直导出中的数据
     */
    private void getQRCode() {
        // 查询导出中，并且未完成的数据(每次查询10条)
        List<GenerateQRCode> list = createCodeSer.getExportInList();
        if (list != null && !list.isEmpty()) {
            for (GenerateQRCode item : list) {
                try {
                    callFun(item);
                } catch (Exception ex) {
                    logger.error("CallFun Error for item: {}", item.getId(), ex);
                }
            }
        }
    }

    /**
     * 调用方法
     */
    private void callFun(GenerateQRCode entity) {
        DeliveryPoint pointEntity = dpSer.getById(entity.getDeliveryPointID()); // 获取投放点信息
        if (pointEntity != null) {
            // 查询已经生成券的数量
            long crateCodeCount = ticketInfoSer.getCountByPointId(entity.getDeliveryPointID()); // 已生成二维码的数量
            int sureDownL = (int) (pointEntity.getStoreCount() - crateCodeCount); // 可生成数量

            if (sureDownL > 0) {
                LocalDateTime currentDTime = LocalDateTime.now().minusSeconds(ConfigHelper.GenerateCodeRestartTime);
                // (特殊关闭未生成完的数据数据)判断一段时间内是否有数据生成
                boolean isTrue = ticketInfoSer.hasCreateTimeByPointId(entity.getDeliveryPointID(), currentDTime);
                if (isTrue) {
                    // 更改状态为排队中
                    createCodeSer.modifyStatuByIDAIsCom(entity.getId(), ExportExcelStatus.Queue.getCode());
                }
            } else {
                createCodeSer.modifyStatus(entity.getId(), ExportExcelStatus.ExportSuccess.getCode(), "", true);
            }
        } else {
            createCodeSer.modifyStatus(entity.getId(), ExportExcelStatus.ExportSuccess.getCode(), "", true);
        }
    }
}
