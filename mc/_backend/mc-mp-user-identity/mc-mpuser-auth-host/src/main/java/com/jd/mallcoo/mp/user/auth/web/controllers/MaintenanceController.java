package com.jd.mallcoo.mp.user.auth.web.controllers;

import com.jd.mallcoo.mall.enums.MaintenanceStatusEnum;
import com.jd.mallcoo.mall.pojo.Maintenance;
import com.jd.mallcoo.mall.service.MaintenanceService;
import com.jd.mallcoo.mp.user.common.exceptions.BizException;
import com.jd.mallcoo.mp.user.common.exceptions.ExceptionEnum;
import com.jd.mallcoo.pms.contract.client.PMSServiceClient;
import com.jd.mallcoo.pms.contract.service.GetMaintRequest;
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
    @Autowired
    private PMSServiceClient pmsServiceClient;

    /**
     * 通过商场ID查询该商场的维保信息
     *
     * @param mallId 商场ID
     */
    @RequestMapping(value = "/getByMallId", method = {RequestMethod.GET, RequestMethod.POST})
    public Boolean getByMallId(@RequestParam("mallId") @Min(1) long mallId) throws BizException {
//        Maintenance maintenance = maintenanceService.getByMallId(mallId);
//        if (maintenance != null) {
//            LocalDateTime now = LocalDateTime.now();
//            boolean isInvalid =
//                    ////强制停止直接不可用
//                    maintenance.getForcedDisuse() ||
//                            //已停止的直接不可用
//                            MaintenanceStatusEnum.DEACTIVATED.getCode() == (maintenance.getStatus() & MaintenanceStatusEnum.DEACTIVATED.getCode()) ||
//                            //非空缺状态的，已过期的不可用
//                            (!(MaintenanceStatusEnum.NONE.getCode() == (maintenance.getStatus() & MaintenanceStatusEnum.NONE.getCode())) && maintenance.getEndTime().isBefore(now));
//            return !isInvalid;
//        }
//        return true;
        var pmsRequest = new GetMaintRequest();
        pmsRequest.setMallId(mallId);
        pmsRequest.setProdCode("XTSCOMS");
        var checkResult = pmsServiceClient.check(pmsRequest);
        if (checkResult != null && checkResult.code == 1 && checkResult.data != null && checkResult.data.bizCode == 1) {
            return true;
        } else {
            return false;
        }
    }
}
