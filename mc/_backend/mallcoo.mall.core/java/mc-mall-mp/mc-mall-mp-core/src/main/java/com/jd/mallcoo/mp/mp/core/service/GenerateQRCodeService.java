package com.jd.mallcoo.mp.mp.core.service;

import com.jd.mallcoo.mp.common.client.opservice.OPServiceClient;
import com.jd.mallcoo.mp.common.client.opservice.dto.request.GetWxQrListRequest;
import com.jd.mallcoo.mp.common.client.opservice.dto.response.QrModel;
import com.jd.mallcoo.mp.common.enums.ExportExcelStatus;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mall.DeliveryPointRepository;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mall.GenerateQRCodeRepository;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mall.SmallTicketQrCodeInfoRepository;
import com.jd.mallcoo.mp.pojo.entity.pqrtcode.DeliveryPoint;
import com.jd.mallcoo.mp.pojo.entity.pqrtcode.SmallTicketQrCodeInfo;
import com.jd.mallcoo.mp.pojo.entity.pqrttask.GenerateQRCode;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.time.temporal.ChronoUnit;
import java.util.List;
import java.util.UUID;

/**
 * 生成二维码服务
 * 对应 mc-mall-platform: com.jd.mallcoo.mall.core.mp.spmall.service.GenerateQRCodeService
 * 原 C#: GenerateQRCodeController Task.Run 内逻辑
 */
@Service
@Slf4j
public class GenerateQRCodeService {

    /** 每次调用微信接口获取数量 */
    private static final int PAGE_NUMBER = 100;
    /** 允许错误次数，超过即终止 */
    private static final int ADMIT_ERR_COUNT = 3;

    @Autowired
    private GenerateQRCodeRepository generateQRCodeRepository;

    @Autowired
    private DeliveryPointRepository deliveryPointRepository;

    @Autowired
    private SmallTicketQrCodeInfoRepository smallTicketQrCodeInfoRepository;

    @Autowired
    private OPServiceClient opServiceClient;

    /**
     * 生成二维码
     * 对齐老版 GenerateQRCodeService.generateQRCode
     */
    public void generateQRCode() {
        List<GenerateQRCode> list = generateQRCodeRepository.getListSync();
        log.info("开始处理二维码 list:{}", list);
        if (list != null && !list.isEmpty()) {
            for (GenerateQRCode item : list) {
                log.info("开始处理二维码id：{}", item.getId());
                // 把状态更改为导出中
                boolean isModify = generateQRCodeRepository.modifyStatusQueue(item.getId(), ExportExcelStatus.EXPORT_IN);
                if (isModify) {
                    log.info("开始处理二维码：{}", item.getId());
                    try {
                        callWx(item);
                    } catch (Exception e) {
                        log.error("生成二维码异常 id={} : {}", item.getId(), e.getMessage(), e);
                    }
                }
            }
        }
    }

    /**
     * 调用微信接口
     * 对齐老版 GenerateQRCodeService.callWx
     */
    private void callWx(GenerateQRCode entity) {
        int sureDownL = 0; // 可生成数量
        DeliveryPoint pointEntity = deliveryPointRepository.getById(entity.getDeliveryPointID()); // 获取投放点信息
        if (pointEntity != null) {
            long crateCodeCount = smallTicketQrCodeInfoRepository.getCountByPointId(entity.getDeliveryPointID()); // 已生成二维码的数量
            LocalDateTime now = LocalDateTime.now();
            LocalDateTime endTime = entity.getEndTime();
            long expireSecondsLong = ChronoUnit.SECONDS.between(now, endTime);
            int expireSeconds = (int) expireSecondsLong;
            sureDownL = pointEntity.getStoreCount() - (int) crateCodeCount; // 可生成数量
            boolean isSuccess = true; // 是否全部生成成功
            if (expireSeconds <= 0) {
                generateQRCodeRepository.modifyState(entity.getId(), "二维码有效时间已经过期", true);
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

                    GetWxQrListRequest request = new GetWxQrListRequest();
                    request.setMallId(pointEntity.getMallID());
                    request.setIsTemp(true);
                    request.setNum(dlcount);
                    request.setQbt(101);

                    try {
                        ResultVO<List<QrModel>> res = opServiceClient.getWxQrList(request);
                        log.info("调用微信接口返回结果：{}", res);
                        if (res == null || res.code != 1 || res.data == null) {
                            boolean isSure = generateQRCodeRepository.modifyStateErr(entity.getId(),
                                    "错误:" + (res != null ? res.msg : "null"), ADMIT_ERR_COUNT, (forIn - i));
                            if (isSure) {
                                return;
                            }
                            isSuccess = false;
                        }
                        if (res != null && res.data != null && !res.data.isEmpty()) {
                            for (QrModel child : res.data) {
                                pageIndex++;
                                currentIndex++;
                                SmallTicketQrCodeInfo smallTicketInfo = new SmallTicketQrCodeInfo();
                                smallTicketInfo.setSmallTicketQrCodeID(pointEntity.getSmallTicketQrCodeID());
                                smallTicketInfo.setDeliveryPointID(pointEntity.getId());
                                smallTicketInfo.setIsGeneratePDF(false);
                                smallTicketInfo.setGenerateIndex(pageIndex);
                                smallTicketInfo.setPutInChannelID(entity.getPutInCouponManageID());
                                smallTicketInfo.setMallID(pointEntity.getMallID());
                                smallTicketInfo.setQrID(child.getQrId());
                                smallTicketInfo.setQrString(child.getQrString());

                                addSmallTicketQrCodeInfo(smallTicketInfo);
                            }
                        }
                    } catch (Exception ex) {
                        log.error("CallWX_Sync", ex);
                        isSuccess = false;
                        boolean isSure = generateQRCodeRepository.modifyStateErr(entity.getId(),
                                "异常" + ex.getMessage(), ADMIT_ERR_COUNT, (forIn - i));
                        if (isSure) {
                            return;
                        }
                    }
                }
                if (isSuccess && sureDownL == currentIndex) {
                    log.info("二维码生成成功:{}", entity.getId());
                    generateQRCodeRepository.modifyStatusSync(entity.getId(), "", ExportExcelStatus.EXPORT_SUCCESS, true);
                }
            } else {
                generateQRCodeRepository.modifyStatusSync(entity.getId(), "", ExportExcelStatus.EXPORT_SUCCESS, true);
            }
        } else {
            generateQRCodeRepository.modifyStatusSync(entity.getId(), "", ExportExcelStatus.EXPORT_SUCCESS, true);
        }
    }

    /**
     * 新增小票二维码详情
     * 对齐老版 SmallTicketQrCodeInfoService.add（生成16位ID）
     */
    private void addSmallTicketQrCodeInfo(SmallTicketQrCodeInfo entity) {
        entity.setId(generateId());
        smallTicketQrCodeInfoRepository.insert(entity);
    }

    /**
     * 生成16位ID（不含横线）
     * 对齐老版 SmallTicketQrCodeInfoService.getBy16
     */
    private String generateId() {
        String id = UUID.randomUUID().toString().replace("-", "").substring(0, 16);
        while (id.contains("-")) {
            id = UUID.randomUUID().toString().replace("-", "").substring(0, 16);
        }
        return id;
    }
}
