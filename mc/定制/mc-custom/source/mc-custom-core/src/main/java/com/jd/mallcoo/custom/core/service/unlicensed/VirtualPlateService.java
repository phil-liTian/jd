package com.jd.mallcoo.custom.core.service.unlicensed;

import com.jd.mallcoo.custom.common.exception.UnlicensedException;
import com.jd.mallcoo.custom.core.repository.mongo.unlicensed.VirtualPlateRepository;
import com.jd.mallcoo.custom.core.util.VirtualPlateGenerator;
import com.jd.mallcoo.custom.pojo.mongo.custom.unlicensed.VirtualPlate;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.List;

/**
 * 虚拟车牌服务
 * 
 * @author mallcoo
 */
@Service
public class VirtualPlateService {

    private static final Logger logger = LoggerFactory.getLogger(VirtualPlateService.class);

    @Autowired
    private VirtualPlateRepository virtualPlateRepository;


    /**
     * 生成虚拟车牌
     * 
     * @param userId 用户ID
     * @param parkingLotId 停车场ID
     * @param parkingLotName 停车场名称
     * @param scanSource 扫码来源
     * @param qrCodeId 二维码ID
     * @return 虚拟车牌实体
     */
    public VirtualPlate generateVirtualPlate(String userId, String parkingLotId, String parkingLotName,
                                              String scanSource, String qrCodeId) {
        logger.info("开始生成虚拟车牌, userId={}, parkingLotId={}", userId, parkingLotId);

        // 生成虚拟车牌号（带重试机制确保唯一性）
        String plateNumber = generateUniquePlateNumber(parkingLotId);

        // 创建虚拟车牌实体
        VirtualPlate virtualPlate = new VirtualPlate();
        virtualPlate.setPlateNumber(plateNumber);
//        virtualPlate.setUserId(userId);
//        virtualPlate.setParkingLotId(parkingLotId);
//        virtualPlate.setParkingLotName(parkingLotName);
//        virtualPlate.setStatus(PlateStatusEnum.ACTIVE.getCode());
//        virtualPlate.setEntryTime(LocalDateTime.now());
//        virtualPlate.setScanSource(scanSource);
//        virtualPlate.setQrCodeId(qrCodeId);

        // 保存到数据库
        VirtualPlate savedPlate = virtualPlateRepository.saveEntity(virtualPlate);

        logger.info("虚拟车牌生成成功, plateNumber={}, id={}", plateNumber, savedPlate.getId());
        return savedPlate;
    }

    /**
     * 生成唯一的虚拟车牌号
     * 带重试机制，最多重试10次
     * 
     * @param parkingLotId 停车场ID
     * @return 虚拟车牌号
     */
    private String generateUniquePlateNumber(String parkingLotId) {
        String prefix = "虚";
        int maxRetries = 10;

        for (int i = 0; i < maxRetries; i++) {
            // 生成虚拟车牌号
            String plateNumber = VirtualPlateGenerator.generateWithParkingLotId(prefix, parkingLotId);

            // 校验唯一性
            VirtualPlate existingPlate = virtualPlateRepository.queryByPlateNumber(plateNumber);
            if (existingPlate == null) {
                logger.debug("虚拟车牌号唯一性校验通过, plateNumber={}", plateNumber);
                return plateNumber;
            }

            logger.warn("虚拟车牌号已存在，重新生成, plateNumber={}, retryCount={}", plateNumber, i + 1);
        }

        throw new UnlicensedException(0, "生成虚拟车牌失败，请稍后重试");
    }

    /**
     * 根据车牌号查询虚拟车牌
     * 
     * @param plateNumber 车牌号
     * @return 虚拟车牌实体
     */
    public VirtualPlate queryByPlateNumber(String plateNumber) {
        return virtualPlateRepository.queryByPlateNumber(plateNumber);
    }

    /**
     * 根据用户ID查询活跃状态的虚拟车牌列表
     * 
     * @param userId 用户ID
     * @return 虚拟车牌列表
     */
    public List<VirtualPlate> queryActivePlatesByUserId(String userId) {
        return virtualPlateRepository.queryActivePlatesByUserId(userId);
    }

    /**
     * 根据用户ID查询所有虚拟车牌
     * 
     * @param userId 用户ID
     * @return 虚拟车牌列表
     */
    public List<VirtualPlate> queryAllPlatesByUserId(String userId) {
        return virtualPlateRepository.queryByUserIdAndStatus(userId, null);
    }

    /**
     * 根据用户ID和状态查询虚拟车牌
     * 
     * @param userId 用户ID
     * @param status 状态
     * @return 虚拟车牌列表
     */
    public List<VirtualPlate> queryPlatesByUserIdAndStatus(String userId, Integer status) {
        return virtualPlateRepository.queryByUserIdAndStatus(userId, status);
    }

    /**
     * 更新虚拟车牌状态为已过期
     * 
     * @param plateNumber 车牌号
     */
    public void expirePlate(String plateNumber) {
        VirtualPlate virtualPlate = virtualPlateRepository.queryByPlateNumber(plateNumber);
        if (virtualPlate != null) {
//            virtualPlate.setStatus(PlateStatusEnum.EXPIRED.getCode());
//            virtualPlate.setExitTime(LocalDateTime.now());
            virtualPlateRepository.updateById(virtualPlate);
            logger.info("虚拟车牌已过期, plateNumber={}", plateNumber);
        }
    }

}