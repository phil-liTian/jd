package com.jd.mallcoo.mp.task.core.job;


import com.jd.mallcoo.mp.common.enums.pqrt.ExportExcelStatus;
import com.jd.mallcoo.mp.pojo.entity.pqrtcode.DeliveryPoint;
import com.jd.mallcoo.mp.pojo.entity.pqrtcode.SmallTicketQrCodeInfo;
import com.jd.mallcoo.mp.pojo.entity.pqrttask.GenerateQRCode;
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
import java.time.temporal.ChronoUnit;
import java.util.List;

/**
 * 生成二维码 Job
 */
@DisallowConcurrentExecution
public class GenerateQRCodeJob extends QuartzJobBean {

    private static final Logger logger = LoggerFactory.getLogger(GenerateQRCodeJob.class);

    @Autowired
    private GenerateQRCodeService createCodeSer;

    @Autowired
    private SmallTicketQrCodeInfoService ticketInfoSer;

    @Autowired
    private DeliveryPointService dpSer;

    private static final int PAGE_NUMBER = 100;
    private static final int ADMIT_ERR_COUNT = 3;

    @Override
    protected void executeInternal(JobExecutionContext context) throws JobExecutionException {
        logger.info("GenerateQRCodeJob running at: {}", LocalDateTime.now());
        try {
            generateQRCodeSync();
        } catch (Exception ex) {
            logger.error("GenerateQRCodeJob Error", ex);
        }
    }

    /**
     * 多线程调用生成二维码方法
     */
    private void generateQRCodeSync() {
        List<GenerateQRCode> list = createCodeSer.getListSync();
        if (list != null && !list.isEmpty()) {
            for (GenerateQRCode item : list) {
                // 把状态更改为导出中...
                boolean isModify = createCodeSer.modifyStatusQuSync(item.getId(), ExportExcelStatus.ExportIn.getCode());
                if (isModify) {
                    Thread myThread = new Thread(new CallStartSync(item));
                    myThread.setDaemon(true);
                    myThread.start();
                }
            }
        }
    }

    /**
     * 线程调用类
     */
    private class CallStartSync implements Runnable {
        private final GenerateQRCode parameterList;

        public CallStartSync(GenerateQRCode list) {
            this.parameterList = list;
        }

        @Override
        public void run() {
            callWXSync(parameterList);
        }
    }

    /**
     * 调用微信接口
     */
    private void callWXSync(GenerateQRCode entity) {
        int sureDownL = 0; // 可生成数量
        DeliveryPoint pointEntity = dpSer.getById(entity.getDeliveryPointID()); // 获取投放点信息
        if (pointEntity != null) {
            long crateCodeCount = ticketInfoSer.getCountByPointId(entity.getDeliveryPointID()); // 已生成二维码的数量
            LocalDateTime now = LocalDateTime.now();
            LocalDateTime endTime = entity.getEndTime();
            long expireSeconds = ChronoUnit.SECONDS.between(now, endTime);
            sureDownL = (int) (pointEntity.getStoreCount() - crateCodeCount); // 可生成数量
            boolean isSuccess = true; // 是否全部生成成功

            if (expireSeconds <= 0) {
                createCodeSer.modifyStateSync(entity.getId(), "二维码有效时间已经过期", true);
                return;
            }

            if (sureDownL > 0) {
                int currentIndex = 0; // 当前已生成的数量
                int pageIndex = (int) crateCodeCount;
                int forIn = sureDownL / PAGE_NUMBER; // 取整数
                int forYu = sureDownL % PAGE_NUMBER; // 取余数
                if (forYu > 0) {
                    forIn = forIn + 1;
                }

                for (int i = 0; i < forIn; i++) {
                    int dlcount = PAGE_NUMBER;
                    if (i == (forIn - 1)) {
                        dlcount = sureDownL;
                    } else {
                        sureDownL = sureDownL - PAGE_NUMBER;
                    }

                    // TODO: 调用 OPService 获取微信二维码列表
                    // Mc.OPService.ContractModel.WxQrRequest request = new Mc.OPService.ContractModel.WxQrRequest();
                    // request.setMallID(pointEntity.getMallId());
                    // request.setIsTemp(true);
                    // request.setNum(dlcount);
                    // request.setExpireSeconds((int) expireSeconds);
                    // request.setQbt(QrBusinessType.CardVoucher_SmallTicket);

                    try {
                        // TODO: 调用微信接口获取二维码
                        // var res = Mc.OPService.Client.APIClient.GetInstance.GetWxQrList(request, 40000);
                        // 临时简化处理
                        logger.info("Generate QR code for point: {}, count: {}", pointEntity.getId(), dlcount);

                        // 模拟生成二维码
                        for (int j = 0; j < dlcount; j++) {
                            pageIndex++;
                            currentIndex++;
                            SmallTicketQrCodeInfo smallTicketInfo = new SmallTicketQrCodeInfo();
                            smallTicketInfo.setSmallTicketQrCodeID(pointEntity.getSmallTicketQrCodeID());
                            smallTicketInfo.setDeliveryPointID(pointEntity.getId());
                            smallTicketInfo.setIsGeneratePDF(false);
                            smallTicketInfo.setGenerateIndex(pageIndex);
                            smallTicketInfo.setPutInChannelID(entity.getPutInCouponManageID());
                            smallTicketInfo.setMallID(pointEntity.getMallID());
                            smallTicketInfo.setQrID("QR_" + System.currentTimeMillis() + "_" + j);
                            smallTicketInfo.setQrString("QR_STRING_" + pageIndex);
                            ticketInfoSer.add(smallTicketInfo);
                        }
                    } catch (Exception ex) {
                        logger.error("CallWX_Sync Error", ex);
                        isSuccess = false;
                        boolean isSure = createCodeSer.modifyStateErrSync(entity.getId(),
                                "异常" + ex.getMessage(), ADMIT_ERR_COUNT, (forIn - i));
                        if (isSure) {
                            return;
                        }
                    }
                }

                if (isSuccess) {
                    createCodeSer.modifyStatusSync(entity.getId(), "", ExportExcelStatus.ExportSuccess.getCode(), true);
                }
            } else {
                createCodeSer.modifyStatusSync(entity.getId(), "", ExportExcelStatus.ExportSuccess.getCode(), true);
            }
        } else {
            createCodeSer.modifyStatusSync(entity.getId(), "", ExportExcelStatus.ExportSuccess.getCode(), true);
        }
    }
}
