package com.jd.paas.custom.host.open.controller;

import com.jd.paas.custom.api.contract.request.PayRefundCompensateOrderRequest;
import com.jd.paas.custom.api.contract.request.RefundCompensateOrderListRequest;
import com.jd.paas.custom.api.contract.request.RefundCompensateOrderRequest;
import com.jd.paas.custom.api.contract.response.PayRefundCompensateOrderDTO;
import com.jd.paas.custom.api.contract.response.RefundCompensateOrderDTO;
import com.jd.paas.custom.api.contract.response.RefundCompensateOrderListDTO;
import com.jd.paas.custom.api.core.service.PosService;
import com.jd.paas.custom.common.Pager;
import com.jd.paas.custom.common.utils.BizResultUtil;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jdd.mallcoo.user.login.AuthenticationModeEnum;
import com.jdd.mallcoo.user.login.UserLoginValidate;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * @Author penghaiqing3
 * @Date 2025/2/13 13:38
 * @Desc pos C端接口
 */
@RestController
@RequestMapping("pos")
@Api(tags = "pos定制C端接口")
public class PosController {

    @Autowired
    private PosService posService;

    /**
     * 退货补偿单详情
     * @param request
     * @return
     */
    @ApiOperation("退货补偿单详情")
    @PostMapping("/refundCompensateOrder")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<RefundCompensateOrderDTO> refundCompensateOrder(@RequestBody RefundCompensateOrderRequest request) {
        return posService.refundCompensateOrder(request);
    }

    /**
     * 退货补偿单支付
     * @param request
     * @return
     */
    @ApiOperation("退货补偿单支付")
    @PostMapping("/payRefundCompensateOrder")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<PayRefundCompensateOrderDTO> payRefundCompensateOrder(@RequestBody PayRefundCompensateOrderRequest request) {
        return posService.payRefundCompensateOrder(request);
    }

    /**
     * 退货补偿单列表
     * @param request
     * @return
     */
    @ApiOperation("退货补偿单列表")
    @PostMapping("/refundCompensateOrderList")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Pager<RefundCompensateOrderListDTO>> refundCompensateOrderList(@RequestBody RefundCompensateOrderListRequest request) {
        return BizResultUtil.success(posService.refundCompensateOrderList(request));
    }
}
