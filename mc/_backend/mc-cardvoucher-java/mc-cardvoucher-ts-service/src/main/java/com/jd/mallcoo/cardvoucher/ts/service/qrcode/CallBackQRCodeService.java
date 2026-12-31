//package com.jd.mallcoo.cardvoucher.ts.service.qrcode;
//
//import com.jd.mallcoo.cardvoucher.entity.Task.GenerateQRCode;
//import com.jd.mallcoo.cardvoucher.mp.service.smallticketqrcode.CreateRCodeService;
//import com.jd.mallcoo.cardvoucher.mp.service.smallticketqrcode.DeliveryPointService;
//import com.jd.mallcoo.cardvoucher.mp.service.smallticketqrcode.SmallTicketQrCodeInfoService;
//import com.jd.mallcoo.cardvoucher.enums.Enum;
//import org.slf4j.Logger;
//import org.slf4j.LoggerFactory;
//import org.springframework.beans.factory.annotation.Autowired;
//import org.springframework.beans.factory.annotation.Value;
//import org.springframework.stereotype.Service;
//
//import java.time.LocalDateTime;
//import java.util.List;
//
//@Service
//public class CallBackQRCodeService {
//
//    private static final Logger logger = LoggerFactory.getLogger(CallBackQRCodeService.class);
//
//    @Autowired
//    private CreateRCodeService createRCodeService;
//
//    @Autowired
//    private SmallTicketQrCodeInfoService smallTicketQrCodeInfoService;
//
//    @Autowired
//    private DeliveryPointService deliveryPointService;
//
//    @Value("${task.generateCodeRestartTime:300}")
//    private int generateCodeRestartTime;
//
//    public void invok() {
//        getQRCode();
//    }
//
//    private void getQRCode() {
//        try {
//            List<GenerateQRCode> list = createRCodeService.getExportInList();
//            if (list != null && !list.isEmpty()) {
//                for (GenerateQRCode item : list) {
//                    callFun(item);
//                }
//            }
//        } catch (Exception ex) {
//            logger.error("GetQRCode 执行失败: {}", ex.getMessage(), ex);
//        }
//    }
//
//    private void callFun(GenerateQRCode entity) {
//        try {
//            var pointEntity = deliveryPointService.getListByID(entity.getDeliveryPointID());
//            if (pointEntity != null) {
//                Long crateCodeCount = smallTicketQrCodeInfoService.getByPointID(entity.getDeliveryPointID());
//                int sureDownL = pointEntity.getStoreCount() - crateCodeCount.intValue();
//
//                if (sureDownL > 0) {
//                    LocalDateTime currentDTime = LocalDateTime.now().minusSeconds(generateCodeRestartTime);
//                    boolean isTrue = smallTicketQrCodeInfoService.getCreateTimeByPointID(
//                        entity.getDeliveryPointID(), currentDTime);
//
//                    if (isTrue) {
//                        createRCodeService.modifyStatuByIDAIsCom(entity.getID(), Enum.ExportTaskStatus.Queue);
//                    }
//                } else {
//                    createRCodeService.modifyStatus(entity.getID(), "", Enum.ExportTaskStatus.ExportSuccess, true);
//                }
//            } else {
//                createRCodeService.modifyStatus(entity.getID(), "", Enum.ExportTaskStatus.ExportSuccess, true);
//            }
//        } catch (Exception ex) {
//            logger.error("CallFun 执行失败: {}", ex.getMessage(), ex);
//        }
//    }
//}