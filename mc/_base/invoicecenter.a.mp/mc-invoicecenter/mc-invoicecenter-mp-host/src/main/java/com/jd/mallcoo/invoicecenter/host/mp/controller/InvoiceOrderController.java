package com.jd.mallcoo.invoicecenter.host.mp.controller;

import com.jd.mallcoo.invoicecenter.common.Pager;
import com.jd.mallcoo.invoicecenter.host.mp.Permission;
import com.jd.mallcoo.invoicecenter.mp.contract.base.BaseIdRequest;
import com.jd.mallcoo.invoicecenter.mp.contract.base.BaseMallIdRequest;
import com.jd.mallcoo.invoicecenter.mp.contract.request.InvoiceOrderPageRequest;
import com.jd.mallcoo.invoicecenter.mp.contract.request.RefreshFieldRequest;
import com.jd.mallcoo.invoicecenter.mp.contract.response.InvoiceOrderDto;
import com.jd.mallcoo.invoicecenter.mp.contract.response.InvoiceProjectDto;
import com.jd.mallcoo.invoicecenter.mp.contract.response.InvoiceOrderLogDto;
import com.jd.mallcoo.invoicecenter.mp.core.service.InvoceOrderService;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.pms.contract.filter.CheckMaint;
import com.jd.mallcoo.pms.contract.filter.NotCheckMaint;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import java.util.List;

/**
 * @author : penghaiqing3
 * @date : 2023/8/14 14:20
 * @desc : 发票订单管理接口
 */
@RestController
@Api(tags = "发票订单")
@RequestMapping("InvoiceOrder")
@CheckMaint("YYSCinvoicecenter")
public class InvoiceOrderController {
    @Autowired
    private InvoceOrderService invoceOrderService;

    /**
     * 分页获取发票配置
     *
     * @param request
     * @return
     */
    @PostMapping(value = "/getInvoiceOrderPage")
    @ApiOperation("分页获取订单数据")
    @CheckPermission(Permission.InvoiceOrderList)
    public BizResult<Pager<InvoiceOrderDto>> getInvoiceOrderPage(@RequestBody InvoiceOrderPageRequest request) {
        return invoceOrderService.getInvoiceOrderPage(request);
    }

    /**
     * 订单驳回
     *
     * @param request
     * @return
     */
    @PostMapping(value = "/orderReject")
    @ApiOperation("订单驳回")
    public BizResult orderReject(@RequestBody BaseIdRequest<Long> request) {
        return invoceOrderService.orderReject(request);
    }

    /**
     * 刷新开票单状态
     *
     * @param request
     * @return
     */
    @PostMapping(value = "/refreshInvoices")
    @ApiOperation("刷新开票单状态")
    @CheckPermission(Permission.InvoiceOrderRefresh)
    public BizResult refreshInvoices(@RequestBody BaseMallIdRequest request) {
        return invoceOrderService.refreshInvoices(request);
    }

    /**
     * 发票操作日志
     *
     * @param request
     * @return
     */
    @PostMapping(value = "/orderLogs")
    @ApiOperation("发票操作日志")
    public BizResult<List<InvoiceOrderLogDto>> orderLogs(@RequestBody BaseIdRequest<Long> request) {
        return invoceOrderService.orderLogs(request);
    }


    /**
     * 发票订单导出
     */
    @PostMapping(value = "/exportInvoiceOrders")
    @ApiOperation("发票订单导出")
    public BizResult exportInvoiceOrders(@RequestBody InvoiceOrderPageRequest request) {
        return invoceOrderService.exportInvoiceOrders(request);
    }

    /**
     * 刷新字段
     * @return
     */
    @PostMapping("RefreshOrderField")
    @NotCheckMaint()
    public BizResult RefreshOrderField(@RequestBody RefreshFieldRequest request){
        return invoceOrderService.RefreshOrderField(request);
    }


}
