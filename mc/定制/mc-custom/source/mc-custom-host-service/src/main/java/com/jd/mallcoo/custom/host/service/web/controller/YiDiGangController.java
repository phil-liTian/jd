package com.jd.mallcoo.custom.host.service.web.controller;

import com.jd.mallcoo.custom.common.annotations.IgnoreResponseBodyAdvice;
import com.jd.mallcoo.custom.contract.base.mq.MQActivityTicketNotifyRequest;
import com.jd.mallcoo.custom.contract.base.mq.MQActivityTicketRefundNotifyRequest;
import com.jd.mallcoo.custom.contract.base.mq.MQConsumeBonusBase;
import com.jd.mallcoo.custom.contract.base.mq.MQReturnBonusHistoryBase;
import com.jd.mallcoo.custom.contract.dto.xtd.greenintegral.DeductRightsModel;
import com.jd.mallcoo.custom.contract.dto.xtd.greenintegral.RightsRuleModel;
import com.jd.mallcoo.custom.contract.dto.xtd.greenintegral.RollbackRightsModel;
import com.jd.mallcoo.custom.contract.dto.yidigang.greentask.YDGConsumeBonus;
import com.jd.mallcoo.custom.contract.dto.yidigang.greentask.updateUserGreenValueRequest;
import com.jd.mallcoo.custom.contract.request.xtd.DeductStandardRightsRequest;
import com.jd.mallcoo.custom.contract.request.xtd.GetStandardRightsRequest;
import com.jd.mallcoo.custom.contract.request.xtd.RollbackStandardRightsRequest;
import com.jd.mallcoo.custom.core.service.custom.YiDiGangService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

@RestController
@Api(tags = "颐堤港")
@RequestMapping("YiDiGang")
public class YiDiGangController extends BaseContoller {
    @Autowired
    private YiDiGangService yidigangService;

    @RequestMapping(value = "/renew_remind", method = RequestMethod.POST)
    @ApiOperation("月租车到期提醒")
    public BizResult<Boolean> renew_remind() {
        return getResult(() -> yidigangService.renew_remind());
    }


    @RequestMapping(value = "/MQ/ActivitySignNotify", method = RequestMethod.POST)
    @ApiOperation("活动售票加积分")
    public BizResult<Boolean> activitySignNotify(@RequestBody MQActivityTicketNotifyRequest request) {
        return getResult(x -> yidigangService.activitySignNotify(x), request);
    }

    @RequestMapping(value = "/MQ/ActivityRefundNotify", method = RequestMethod.POST)
    @ApiOperation("活动退票扣积分")
    public BizResult<Boolean> activityCancelNotify(@RequestBody MQActivityTicketRefundNotifyRequest request) {
        return getResult(x -> yidigangService.activityCancelNotify(x), request);
    }

    //region 绿意值
    @PostMapping(value = "/consumeBonusNotify")
    public BizResult<Boolean> consumeBonusNotify(@RequestBody YDGConsumeBonus request) {
        return getResult(() -> yidigangService.consumeBonusNotify(request));
    }

    @PostMapping(value = "/returnConsumeBonusNotify")
    public BizResult<Boolean> returnConsumeBonusNotify(@RequestBody MQReturnBonusHistoryBase request) {
        return getResult(() -> yidigangService.returnConsumeBonusNotify(request));
    }


    @PostMapping(value = "/activitySignNotifyGreenValue")
    public BizResult<Boolean> activitySignNotifyGreenValue(@RequestBody MQActivityTicketNotifyRequest request) {
        return getResult(() -> yidigangService.activitySignNotifyGreenValue(request));
    }

    @RequestMapping(value = "/ActivityRefundNotifyGreenValue", method = RequestMethod.POST)
    public BizResult<Boolean> activityCancelNotifyGreenValue(@RequestBody MQActivityTicketRefundNotifyRequest request) {
        return getResult(x -> yidigangService.activityCancelNotifyGreenValue(x), request);
    }


    @RequestMapping(value = "/getDiscounts", method = RequestMethod.POST)
    @IgnoreResponseBodyAdvice
    public ResultVO<RightsRuleModel> getDiscounts(@RequestBody GetStandardRightsRequest request) {
        return yidigangService.getDiscounts(request);
    }

    @RequestMapping(value = "/deductGiftDiscounts", method = RequestMethod.POST)
    @IgnoreResponseBodyAdvice
    public ResultVO<DeductRightsModel> deductGiftDiscounts(@RequestBody DeductStandardRightsRequest request) {
        return yidigangService.deductGiftDiscounts(request);
    }
    @RequestMapping(value = "/rollbackGiftDiscounts", method = RequestMethod.POST)
    @IgnoreResponseBodyAdvice
    public ResultVO<RollbackRightsModel> rollbackGiftDiscounts(@RequestBody RollbackStandardRightsRequest request) {
        return yidigangService.rollbackGiftDiscounts(request);
    }

    @RequestMapping(value = "/expireGreenValue", method = RequestMethod.POST)
    public BizResult<Boolean> expireGreenValue() {
       return getResult(()->yidigangService.expireGreenValue());
    }

    @RequestMapping(value = "/initMonthCumulativelyValue", method = RequestMethod.POST)
    public BizResult<Boolean> initMonthCumulativelyValue() {
        return getResult(()->yidigangService.initMonthCumulativelyValue());

    }


    @RequestMapping(value = "/updateUserGreenValue", method = RequestMethod.POST)
    public BizResult<Boolean> updateUserGreenValue(@RequestBody updateUserGreenValueRequest request) {
        return getResult(x -> yidigangService.updateUserGreenValue(x), request);
    }


    //endregion

}
