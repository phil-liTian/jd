package com.jd.mallcoo.custom.host.service.web.controller;

import com.jd.mallcoo.custom.contract.base.mq.MQConsumeBonusBase;
import com.jd.mallcoo.custom.contract.base.mq.MQOpenOrBindingMallCardRequest;
import com.jd.mallcoo.custom.contract.base.mq.MQPayParkFeeRequest;
import com.jd.mallcoo.custom.contract.base.mq.MQReturnBonusHistoryBase;
import com.jd.mallcoo.custom.core.service.custom.THGreenActiveService;
import com.jd.mallcoo.custom.core.service.custom.THService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import java.util.Map;

@RestController
@RequestMapping("/TianHuan")
@Api(tags = "天环定时服务接口")
public class TianHuanController extends BaseContoller {

    @Autowired
    private THService thService;
    @Autowired
    private THGreenActiveService thGreenActiveService;

    @RequestMapping(value = "/UpdateListStatus", method = RequestMethod.POST)
    @ApiOperation("定时更新天环定制优惠列表礼品列表状态")
    public BizResult<Boolean> updateListStatus() {
        return getResult(() -> thService.updateListStatus());
    }

    @PostMapping(value = "/consumeBonusNotify")
    public BizResult<Boolean> consumeBonusNotify(@RequestBody MQConsumeBonusBase request) {
        return getResult(() -> thGreenActiveService.consumeBonusNotify(request));
    }

    @PostMapping(value = "/returnConsumeBonusNotify")
    public BizResult<Boolean> returnConsumeBonusNotify(@RequestBody MQReturnBonusHistoryBase request) {
        return getResult(() -> thGreenActiveService.returnConsumeBonusNotify(request));
    }

    @PostMapping(value = "/payParkFee")
    public BizResult<Boolean> payParkFee(@RequestBody MQPayParkFeeRequest request) {
        return getResult(() -> thGreenActiveService.payParkFee(request));
    }

    @PostMapping(value = "/CarbonatedAll")
    public BizResult<Boolean> CarbonatedAll() {
        return getResult(() -> thGreenActiveService.CarbonatedAll());
    }

    /**
     * 天环变更美团点评来的用户的nickName到userName
     * @param request
     * @return
     */
    @PostMapping(value = "/MQOpenOrBindingMallCard")
    public BizResult MQOpenOrBindingMallCard(@RequestBody MQOpenOrBindingMallCardRequest request) {
        return thService.MQOpenOrBindingMallCard(request);
    }

    /**
     * 天环变更美团点评来的用户的nickName到userName
     * @param request
     * @return
     */
    @PostMapping(value = "/NationalCoupon/CouponUseNotify")
    public BizResult CouponUseNotify(@RequestBody Map<String,String> request) throws Exception {
        return thService.couponUseNotify(request);
    }

    /**
     * 释放库存job
     * @return
     */
    @PostMapping(value = "/NationalCoupon/ReleaseInventoryJob")
    public BizResult releaseInventoryJob(){
        return thService.releaseInventoryJob();
    }
}
