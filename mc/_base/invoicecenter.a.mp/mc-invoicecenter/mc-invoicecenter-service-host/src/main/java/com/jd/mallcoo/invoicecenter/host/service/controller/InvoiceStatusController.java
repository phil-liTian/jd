package com.jd.mallcoo.invoicecenter.host.service.controller;

import com.jd.mallcoo.invoicecenter.service.contract.base.BaseResult;
import com.jd.mallcoo.invoicecenter.service.contract.base.BaseResultUtil;
import com.jd.mallcoo.invoicecenter.service.contract.request.DealOrderInvoiceStatusRequest;
import com.jd.mallcoo.invoicecenter.service.core.service.InvoiceStatusService;
import com.jd.mallcoo.invoicecenter.service.core.service.TransferService;
import io.swagger.annotations.Api;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import java.util.concurrent.CompletableFuture;

/**
 * @author : penghaiqing3
 * @date : 2023/10/31 15:33
 * @desc : 发票状态服务
 */
@RestController
@Api(tags = "发票状态服务")
@RequestMapping("/InvoiceStatus")
public class InvoiceStatusController {
    @Autowired
    private InvoiceStatusService invoiceStatusService;

    /**
     * 百旺（沪友）出票服务
     * @return
     */
    @PostMapping("bwhyInvoice")
    public BaseResult bwhyInvoice(){
        CompletableFuture.runAsync(()->{
            invoiceStatusService.bwhyInvoice();
        });
        return BaseResultUtil.success();
    }

    /**
     * 历史渠道出票服务（3小时内）
     * @return
     */
    @PostMapping("historyHourInvoice")
    public BaseResult historyHourInvoice(){

        CompletableFuture.runAsync(()->{
            invoiceStatusService.historyOtherInvoice(1);
        });

        return BaseResultUtil.success();
    }

    /**
     * 历史渠道出票服务（3天内）
     * @return
     */
    @PostMapping("historyDayInvoice")
    public BaseResult historyDayInvoice(){
        CompletableFuture.runAsync(()->{
            invoiceStatusService.historyOtherInvoice(2);
        });
        return BaseResultUtil.success();
    }

    /**
     * 订单过期服务
     * @return
     */
    @PostMapping("OrderExpire")
    public BaseResult OrderExpire(){
        return invoiceStatusService.orderExpire();
    }

    /**
     * 通用出票服务(3小时内订单)
     * @return
     */
    @PostMapping("CommonHourInvoiceStatus")
    public BaseResult CommonHourInvoiceStatus(){
        CompletableFuture.runAsync(()->{
            invoiceStatusService.commonInvoiceStatus();
        });
        return BaseResultUtil.success();
    }

    /**
     * 通用出票服务(3天内订单)
     * @return
     */
    @PostMapping("CommonInvoiceStatus")
    public BaseResult CommonDayInvoiceStatus(){
        CompletableFuture.runAsync(()->{
            invoiceStatusService.dealCommonInvoiceStatus(2);
        });
        return BaseResultUtil.success();
    }

    /**
     * 调整开票订单状态
     * @return
     */
    @PostMapping("DealOrderInvoiceStatus")
    public BaseResult DealOrderInvoiceStatus(DealOrderInvoiceStatusRequest request){
        invoiceStatusService.dealOrderInvoiceStatus(request);
        return BaseResultUtil.success();
    }
}
