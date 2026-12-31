package com.jd.mallcoo.invitelease.host.service.controller;

import com.jd.mallcoo.invitelease.common.annotation.IgnoreResponseBodyAdvice;
import com.jd.mallcoo.invitelease.service.contract.request.AppPayNotify;
import com.jd.mallcoo.invitelease.service.contract.request.AppRefundNotify;
import com.jd.mallcoo.invitelease.service.contract.request.BaseRequest;
import com.jd.mallcoo.invitelease.service.contract.response.ResponseModel;
import com.jd.mallcoo.invitelease.service.core.service.LeaseService;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import java.time.LocalDateTime;

/**
 * 租借控制器
 */
@RestController
@RequestMapping("/Lease")
public class LeaseController {

    @Autowired
    private LeaseService leaseService;

    //region 支付中心回调
    /**
     * 支付中心支付成功回调
     *
     * @param notify 支付通知参数
     * @return 响应结果
     */
    @PostMapping("/PayBookOrderNotifyByPayCenter")
    @IgnoreResponseBodyAdvice
    public ResponseModel<Integer> payBookOrderNotifyByPayCenter(@RequestBody AppPayNotify notify) {
        ResponseModel<Integer> result = new ResponseModel<>();
        if (notify == null) {
            result.setCode(0);
            result.setMessage("参数异常");
            return result;
        }
        return leaseService.payBookOrderNotify(notify);
    }


    /**
     * 租借使用费支付中心支付成功回调
     *
     * @param notify 支付通知参数
     * @return 响应结果
     */
    @PostMapping("/PayUseFeeNotifyByPayCenter")
    @IgnoreResponseBodyAdvice
    public ResponseModel<Integer> payUseFeeNotifyByPayCenter(@RequestBody AppPayNotify notify) {
        ResponseModel<Integer> result = new ResponseModel<>();
        if (notify == null) {
            result.setCode(0);
            result.setMessage("参数异常");
            return result;
        }
        return leaseService.payUseFeeNotify(notify);
    }

    /**
     * 支付中心退款成功回调
     *
     * @param notify 退款通知参数
     * @return 响应结果
     */
    @PostMapping("/RefundCallBackNotifyByPayCenter")
    @IgnoreResponseBodyAdvice
    public ResponseModel<Integer> refundCallBackNotifyByPayCenter(@RequestBody AppRefundNotify notify) {
        ResponseModel<Integer> result = new ResponseModel<>();
        if (notify == null) {
            result.setCode(0);
            result.setMessage("参数异常");
            return result;
        }
        return leaseService.refundCallBackNotify(notify);
    }
    //endregion


    //region 定时任务

    /**
     * 库存提醒定时任务
     *
     * @param request 基础请求参数
     * @return 响应结果
     */
    @PostMapping("/ReminderJob")
    @IgnoreResponseBodyAdvice
    public ResponseModel reminderJob(@RequestBody BaseRequest request) {
        leaseService.reminderJob();
        return new ResponseModel<>();
    }

    /**
     * 订单管理定时任务
     *
     * @param request 基础请求参数
     * @return 响应结果
     */
    @PostMapping("/OrderManagerJob")
    @IgnoreResponseBodyAdvice
    public ResponseModel orderManagerJob(@RequestBody BaseRequest request) {
        leaseService.orderManagerJob();
        return new ResponseModel<>();
    }

    /**
     * 订单通知周期任务
     *
     * @param request 基础请求参数
     * @return 响应结果
     */
    @PostMapping("/OrderReminderJob")
    @IgnoreResponseBodyAdvice
    public ResponseModel orderReminderJob(@RequestBody BaseRequest request) {
        leaseService.orderReminderJob();
        return new ResponseModel<>();
    }
    //endregion

}
