package com.jd.mallcoo.custom.host.service.web.controller;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.BizResultUtil;
import com.jd.mallcoo.custom.common.utils.JsonUtil;
import com.jd.mallcoo.custom.contract.base.mq.*;
import com.jd.mallcoo.custom.contract.dto.shopexcitation.MQConsumeBonus;
import com.jd.mallcoo.custom.contract.request.suning.CheckForRefundRequest;
import com.jd.mallcoo.custom.contract.request.suning.VerifyCouponRequest;
import com.jd.mallcoo.custom.core.repository.mongo.suning.SNThirdApiTimeoutLogRepository;
import com.jd.mallcoo.custom.core.service.custom.SuningService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import java.util.function.Supplier;

/**
 * @author : penghaiqing3
 * @date : 2024/6/7 15:24
 * @desc : 苏宁定制
 */
@RestController
@RequestMapping("/Suning")
@Api(tags = "苏宁定制")
public class SuNingController extends BaseContoller {

    /**
     * 第三方接口超时提示关键字
     */
    private static final String THIRD_API_TIMEOUT_KEYWORD = "第三方接口超时";

    @Autowired
    private SuningService suningService;
    @Autowired
    private SNThirdApiTimeoutLogRepository snThirdApiTimeoutLogRepository;

    /**
     * 统一执行同步SAP的接口：当业务抛出的异常提示"第三方接口超时"时，
     * 记录接口url、入参json、重试次数、最后一次重试时间到日志表，随后仍抛出异常。
     *
     * @param url     接口url(相对路径)
     * @param mallId  商场ID
     * @param request 原始请求(用于序列化入参)
     * @param action  实际执行逻辑
     */
    private <T> BizResult<T> executeWithTimeoutLog(String url, Long mallId, Object request,
                                                   Supplier<BizResult<T>> action) {
        try {
            return action.get();
        } catch (BizException ex) {
            recordTimeoutIfNeeded(url, mallId, request, ex.getMessage());
            throw ex;
        }
    }

    /**
     * 若异常信息包含"第三方接口超时"，则记录日志
     */
    private void recordTimeoutIfNeeded(String url, Long mallId, Object request, String message) {
        try {
            if (StringUtils.isNotBlank(message) && message.contains(THIRD_API_TIMEOUT_KEYWORD)) {
                String args = request == null ? "" : JsonUtil.obj2String(request);
                snThirdApiTimeoutLogRepository.recordTimeout(mallId, "/Suning/" + url, args);
            }
        } catch (Exception ignore) {
            // 日志记录失败不影响主流程
        }
    }

    /**
     * 核销券
     */
    @PostMapping("verifyCoupon")
    @ApiOperation("核销券")
    public BizResult<Boolean> verifyCoupon(@RequestBody VerifyCouponRequest request) {
        return doResult(x -> suningService.verifyCoupon(x), request);
    }

    /**
     * 撤销核销券
     */
    @PostMapping("cancelVerifyCoupon")
    @ApiOperation("撤销核销券")
    public BizResult<Boolean> cancelVerifyCoupon(@RequestBody VerifyCouponRequest request) {
        return doResult(x -> suningService.cancelVerifyCoupon(x), request);
    }

    /**
     * pos退款预校验
     */
    @PostMapping("checkForRefund")
    @ApiOperation("pos退款预校验")
    public BizResult<Boolean> checkForRefund(@RequestBody CheckForRefundRequest request) {
        return doResult(x -> suningService.checkForRefund(x), request);
    }

    /**
     * 消费积分同步
     */
    @PostMapping("MQ/ConsumeBonusNotify")
    @ApiOperation("消费积分事件")
    public BizResult consumeBonusNotify(@RequestBody MQConsumeBonus request) {
        return suningService.consumeBonusNotify(request);
    }

    /**
     * 退货退积分
     *
     * @param request
     * @return
     */
    @PostMapping("MQ/ReturnConsumeBonusNotify")
    @ApiOperation("会员退货退积分事件")
    public BizResult returnConsumeBonusNotify(@RequestBody MQReturnBonusHistoryBase request) {
        return suningService.returnConsumeBonusNotify(request);
    }
    //region 积分变动、发券、核销券、撤销核销券、券过期、券作废数据同步SAP

    /**
     * 积分变更同步SAP
     *
     * @param request
     * @return
     */
    @PostMapping("MQ/MQBonusChange")
    public BizResult MQBonusChange(@RequestBody MQBonusChangeModel request) {
        return executeWithTimeoutLog("MQ/MQBonusChange", request.MallID, request,
                () -> getResult(x -> suningService.MQBonusChange(x), request));
    }

    /**
     * 退货退积分（积分变更同步SAP）
     *
     * @param request
     * @return
     */
    @PostMapping("MQ/returnConsumeBonusSyncSap")
    @ApiOperation("会员退货退积分事件")
    public BizResult returnConsumeBonusSyncSap(@RequestBody MQReturnBonusHistoryBase request) {
        return executeWithTimeoutLog("MQ/returnConsumeBonusSyncSap", request.MallID, request,
                () -> getResult(x -> suningService.returnConsumeBonusSyncSap(x), request));
    }

    @PostMapping("MQ/sendCoupon")
    public BizResult sendCoupon(@RequestBody MQSendCouponRequest request) {
        return executeWithTimeoutLog("MQ/sendCoupon", request.MallID, request,
                () -> getResult(x -> suningService.sendCoupon(x), request));
    }

    @PostMapping("MQ/CouponExpireNotify")
    public BizResult CouponExpireNotify(@RequestBody CouponExpireNotifyRequest request) {
        return executeWithTimeoutLog("MQ/CouponExpireNotify", request.getMallID(), request,
                () -> getResult(x -> suningService.CouponExpireNotify(x), request));
    }

    @PostMapping("TimerSyncRefundOrder")
    public BizResult TimerSyncRefundOrder() {
        var ret = suningService.TimerSyncRefundOrder();
        return BizResultUtil.success(ret);
    }

    @PostMapping("MQ/UseStatusInvalid")
    public BizResult UseStatusInvalid(@RequestBody MQCouponInvalidNotifyModelRequest request) {
        return executeWithTimeoutLog("MQ/UseStatusInvalid", request.MallID, request,
                () -> getResult(x -> suningService.UseStatusInvalid(x), request));
    }

    @PostMapping("MQ/UseCoupon")
    public BizResult UseCoupon(@RequestBody MQUseCouponRequest request) {
        return executeWithTimeoutLog("MQ/UseCoupon", request.MallID, request,
                () -> getResult(x -> suningService.UseCoupon(x), request));
    }

    @PostMapping("MQ/cancelVerifyCouponToSap")
    public BizResult cancelVerifyCouponToSap(@RequestBody MQUseCancelNotifyRequest request) {
        return executeWithTimeoutLog("MQ/cancelVerifyCouponToSap", request.getMallId(), request,
                () -> getResult(x -> suningService.cancelVerifyCouponToSap(x), request));
    }
    //endregion


    /**
     * 临时重新同步券信息
     * @param request
     * @return
     */
    @PostMapping("MQ/UseCouponTempSync")
    public BizResult UseCouponTempSync(@RequestBody UseCouponTempSyncRequest request) {
        return executeWithTimeoutLog("MQ/UseCouponTempSync", request.getMallId(), request,
                () -> getResult(x -> suningService.UseCouponTempSync(x), request));
    }

    /**
     * 重新同步至苏宁
     * @return
     */
    @PostMapping("TimerReSyncToSuning")
    public BizResult TimerReSyncToSuning() {
        return suningService.timerReSyncToSuning();
    }
}