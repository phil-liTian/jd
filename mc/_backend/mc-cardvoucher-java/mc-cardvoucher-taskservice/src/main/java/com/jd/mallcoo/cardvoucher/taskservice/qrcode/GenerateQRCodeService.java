//package com.jd.mallcoo.cardvoucher.taskservice.qrcode;
//
//import com.jd.mallcoo.cardvoucher.entity.DeliveryPoint;
//import com.jd.mallcoo.cardvoucher.entity.GenerateQRCode;
//import com.jd.mallcoo.cardvoucher.entity.SmallTicketQrCodeInfo;
//import com.jd.mallcoo.cardvoucher.enums.Task.ExportTaskStatus;
//import com.jd.mallcoo.cardvoucher.mp.service.smallticketqrcode.CreateRCodeService;
//import com.jd.mallcoo.cardvoucher.mp.service.smallticketqrcode.DeliveryPointService;
//import com.jd.mallcoo.cardvoucher.mp.service.smallticketqrcode.SmallTicketQrCodeInfoService;
//import com.jd.mallcoo.opservice.contractmodel.WxQrRequest;
//import com.jd.mallcoo.opservice.enums.QrBusinessType;
//import org.springframework.beans.factory.annotation.Autowired;
//import org.springframework.stereotype.Service;
//
//import java.time.Duration;
//import java.time.LocalDateTime;
//import java.util.*;
//
//@Service
//public class GenerateQRCodeService {
//
//    @Autowired
//    private CreateRCodeService createCodeSer;
//
//    @Autowired
//    private SmallTicketQrCodeInfoService ticketInfoSer;
//
//    @Autowired
//    private DeliveryPointService dpSer;
//
//    private static int pageNumber = 100;
//    private static int admitErrCount = 3;
//
//    public void invoke() {
//        generateQRCodeSync();
//    }
//
//    private void generateQRCodeSync() {
//        List<GenerateQRCode> list = createCodeSer.getListSync();
//        if (list != null && !list.isEmpty()) {
//            for (GenerateQRCode item : list) {
//                boolean isModify = createCodeSer.modifyStatusQuSync(item.getId(), ExportTaskStatus.EXPORT_IN);
//                if (isModify) {
//                    Thread myThread = new Thread(new CallStartSync(item));
//                    myThread.setDaemon(true);
//                    myThread.start();
//                }
//            }
//        }
//    }
//
//    private class CallStartSync implements Runnable {
//        private final GenerateQRCode parameter;
//
//        public CallStartSync(GenerateQRCode parameter) {
//            this.parameter = parameter;
//        }
//
//        @Override
//        public void run() {
//            callWxSync(parameter);
//        }
//    }
//
//    private void callWxSync(GenerateQRCode entity) {
//        int sureDownL = 0;
//        DeliveryPoint pointEntity = dpSer.getByIdSync(entity.getDeliveryPointId());
//
//        if (pointEntity != null) {
//            Long crateCodeCount = ticketInfoSer.getByPointIdSync(entity.getDeliveryPointId());
//            Duration dtime = Duration.between(LocalDateTime.now(), entity.getEndTime());
//            int expireSeconds = (int) dtime.getSeconds();
//            sureDownL = pointEntity.getStoreCount() - crateCodeCount.intValue();
//            boolean isSuccess = true;
//
//            if (expireSeconds <= 0) {
//                createCodeSer.modifyStateSync(entity.getId(), "二维码有效时间已经过期", true);
//                return;
//            }
//
//            if (sureDownL > 0) {
//                int currentIndex = 0;
//                int pageIndex = crateCodeCount.intValue();
//                int forIn = sureDownL / pageNumber;
//                int forYu = sureDownL % pageNumber;
//                if (forYu > 0) {
//                    forIn = forIn + 1;
//                }
//
//                for (int i = 0; i < forIn; i++) {
//                    int dlcount = pageNumber;
//                    if (i == (forIn - 1)) {
//                        dlcount = sureDownL;
//                    } else {
//                        sureDownL = sureDownL - pageNumber;
//                    }
//
//                    WxQrRequest request = new WxQrRequest();
//                    request.setMallId(pointEntity.getMallId());
//                    request.setTemp(true);
//                    request.setNum(dlcount);
//                    request.setExpireSeconds(expireSeconds);
//                    request.setQbt(QrBusinessType.CARD_VOUCHER_SMALL_TICKET);
//
//                    try {
//                        var res = com.jd.mallcoo.opservice.client.ApiClient.getInstance().getWxQrList(request, 40000);
//                        if (res == null || res.getCode() != com.jd.mallcoo.opservice.code.CodeEnum.SUCCESS || res.getData() == null) {
//                            boolean isSure = createCodeSer.modifyStateErrSync(entity.getId(), "错误:" + res.getMessage(), admitErrCount, (forIn - i));
//                            if (isSure) {
//                                return;
//                            }
//                            isSuccess = false;
//                        }
//
//                        if (res != null && res.getData() != null && !res.getData().isEmpty()) {
//                            for (var child : res.getData()) {
//                                pageIndex++;
//                                currentIndex++;
//                                SmallTicketQrCodeInfo smallTicketInfo = new SmallTicketQrCodeInfo();
//                                smallTicketInfo.setSmallTicketQrCodeId(pointEntity.getSmallTicketQrCodeId());
//                                smallTicketInfo.setDeliveryPointId(pointEntity.getId());
//                                smallTicketInfo.setGeneratePdf(false);
//                                smallTicketInfo.setGenerateIndex(pageIndex);
//                                smallTicketInfo.setPutInChannelId(entity.getPutInCouponManageId());
//                                smallTicketInfo.setMallId(pointEntity.getMallId());
//                                smallTicketInfo.setQrId(child.getQrId());
//                                smallTicketInfo.setQrString(child.getQrString());
//                                ticketInfoSer.addSync(smallTicketInfo);
//                            }
//                        }
//                    } catch (Exception ex) {
//                        isSuccess = false;
//                        boolean isSure = createCodeSer.modifyStateErrSync(entity.getId(), "异常" + ex.getMessage(), admitErrCount, (forIn - i));
//                        if (isSure) {
//                            return;
//                        }
//                    }
//                }
//
//                if (isSuccess && sureDownL == currentIndex) {
//                    createCodeSer.modifyStatusSync(entity.getId(), ExportTaskStatus.EXPORT_SUCCESS, "", true);
//                }
//            } else {
//                createCodeSer.modifyStatusSync(entity.getId(), ExportTaskStatus.EXPORT_SUCCESS, "", true);
//            }
//        } else {
//            createCodeSer.modifyStatusSync(entity.getId(), ExportTaskStatus.EXPORT_SUCCESS, "", true);
//        }
//    }
//}