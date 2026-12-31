package com.jd.mallcoo.invoicecenter.host.open.controller;

import com.jd.mallcoo.invoicecenter.api.contract.base.BaseResult;
import com.jd.mallcoo.invoicecenter.api.contract.request.*;
import com.jd.mallcoo.invoicecenter.api.contract.request.UserWxAuthRequest;
import com.jd.mallcoo.invoicecenter.api.contract.response.*;
import com.jd.mallcoo.invoicecenter.api.core.service.InvoiceOpenService;
import com.jd.mallcoo.invoicecenter.api.core.service.InvoiceOrderService;
import com.jd.mallcoo.invoicecenter.api.core.service.WeixinService;
import com.jdd.mallcoo.user.login.AuthenticationModeEnum;
import com.jdd.mallcoo.user.login.UserLoginValidate;
import io.swagger.annotations.Api;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import java.util.ArrayList;

/**
 * @author : penghaiqing3
 * @date : 2023/10/23 15:30
 * @desc : 文件描述
 */
@RestController
@Api(tags = "发票逻辑")
@RequestMapping("/InvoiceOrder")
public class InvoiceOrderController {

    @Autowired
    private InvoiceOrderService invoiceOrderService;

    /**
     * 查询开票配置
     * @param request
     * @return
     */
    @PostMapping("QueryInvoiceConfig")
    public BaseResult<InvoiceConfigModel> QueryInvoiceConfig(@RequestBody QueryInvoiceConfigRequest request){
        return invoiceOrderService.queryInvoiceConfig(request);
    }

    /**
     * 创建预开票订单
     * @param request
     * @return
     */
    @PostMapping("CreateInvoiceOrder")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ON_DEMAND)
    public BaseResult<CreateInvoiceOrderModel> CreateInvoiceOrder(@RequestBody CreateInvoiceOrderRequest request){
        return invoiceOrderService.createInvoiceOrder(request);
    }

    /**
     * 查询开票订单
     * @param request
     * @return
     */
    @PostMapping("QueryInvoiceOrder")
    public BaseResult<InvoiceOrderModel> QueryInvoiceOrder(@RequestBody QueryInvoiceOrderRequest request){
        return invoiceOrderService.queryInvoiceOrder(request);
    }

    /**
     * 查询开票订单列表
     * @param request
     * @return
     */
    @PostMapping("QueryInvoiceOrderList")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ON_DEMAND)
    public BaseResult<ArrayList<InvoiceOrderListModel>> QueryInvoiceOrderList(@RequestBody QueryInvoiceOrderListRequest request){
        return invoiceOrderService.queryInvoiceOrderList(request);
    }

    /**
     * 开具发票
     * @param request
     * @return
     */
    @PostMapping("OpenInvoice")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ON_DEMAND)
    public BaseResult<OpenInvoiceModel> OpenInvoice(@RequestBody OpenInvoiceRequest request){
        return invoiceOrderService.openInvoice(request);
    }

    /**
     * 查询开票结果
     * @param request
     * @return
     */
    @PostMapping("QueryInvoiceStatus")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ON_DEMAND)
    public BaseResult<Integer> QueryInvoiceStatus(@RequestBody QueryInvoiceStatusRequest request){
        return invoiceOrderService.queryInvoiceStatus(request);
    }

    /**
     * 发送邮件
     * @param request
     * @return
     */
    @PostMapping("SendInvoiceEmail")
    public BaseResult<Integer> SendInvoiceEmail(@RequestBody SendEmailRequest request){
        return invoiceOrderService.sendInvoiceEmail(request);
    }


    /**
     * 刷新字段
     * @return
     */
    @PostMapping("RefreshField")
    public BaseResult RefreshField(@RequestBody RefreshFieldRequest request){
        return invoiceOrderService.refreshField(request);
    }
}
