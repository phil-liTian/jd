package com.jd.mallcoo.mp.user.auth.web.controllers;

import com.jd.mallcoo.mall.enums.MaintenanceStatusEnum;
import com.jd.mallcoo.mall.pojo.Maintenance;
import com.jd.mallcoo.mall.service.MaintenanceService;
import com.jd.mallcoo.mp.user.common.exceptions.BizException;
import com.jd.mallcoo.mp.user.common.exceptions.ExceptionEnum;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.*;

import javax.validation.constraints.Min;
import java.time.LocalDateTime;

/**
 * @Author: JIANGTAIZHOU
 * @Date: 2020/8/25 18:06
 */
@RestController
@RequestMapping("/maintenance")
@Validated
public class MaintenanceController {


    @Autowired
    private MaintenanceService maintenanceService;

    /**
     * 通过商场ID查询该商场的维保信息
     *
     * @param mallId 商场ID
     */
    @RequestMapping(value = "/getByMallId", method = {RequestMethod.GET, RequestMethod.POST})
    public void getByMallId(@RequestParam("mallId") @Min(1) long mallId) throws BizException {
        Maintenance maintenance = maintenanceService.getByMallId(mallId);
        if (maintenance != null) {
            LocalDateTime now = LocalDateTime.now();
            //判断是否是非正常状态【强制停用、已停用、已延期且已过期】
            boolean isNormalStatus = maintenance.getForcedDisuse() ||
                    MaintenanceStatusEnum.DEACTIVATED.getCode() == (maintenance.getStatus() & MaintenanceStatusEnum.DEACTIVATED.getCode()) ||
                    (MaintenanceStatusEnum.EXPIRED.getCode() == (maintenance.getStatus() & MaintenanceStatusEnum.EXPIRED.getCode()) && !maintenance.getEmergencyDelay()) ||
                    (MaintenanceStatusEnum.EXPIRED.getCode() == (maintenance.getStatus() & MaintenanceStatusEnum.EXPIRED.getCode()) && maintenance.getEmergencyDelay()) &&
                            maintenance.getEndTime().isBefore(now) || (!maintenance.getNotRelationStartTime() && maintenance.getStartTime().isAfter(now));
            if (isNormalStatus) {
                throw new BizException(ExceptionEnum.MAINTENANCE_STATUS_CLOSED);
            }
        }
    }
}
