package com.jd.mallcoo.custom.host.mp.web.controller;

import com.jd.mallcoo.custom.common.annotations.IgnoreResponseBodyAdvice;
import com.jd.mallcoo.custom.host.mp.web.core.PermissionList;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.request.gh.GetOrderListRequest;
import com.jd.mallcoo.custom.mp.contract.response.gh.GetOrderListRes;
import com.jd.mallcoo.custom.mp.contract.response.gh.GetReturnOrderListRes;
import com.jd.mallcoo.custom.mpcore.service.custom.GHTicketService;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.http.ResponseEntity;
import org.springframework.web.bind.annotation.*;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;

@RestController
@RequestMapping("/GHTicket")
@Api(tags = "光环-票务预约后台接口")
public class GHTicketMpController extends BaseController{

    @Autowired
    private GHTicketService ticketService;

    @ApiOperation("获取预约列表")
    @RequestMapping(value = "/GetOrderList", method = RequestMethod.POST)
    @CheckPermission(PermissionList.ChongQingGuangHuan_Ticket_OrderList)
    public BizResult<Pager<GetOrderListRes>> getOrderList(@RequestBody GetOrderListRequest request){
        return getResult(x -> ticketService.getOrderList(x), request);
    }


    @ApiOperation("导出预约列表")
    @GetMapping("/ExportOrderList")
    @IgnoreResponseBodyAdvice
    @CheckPermission(PermissionList.ChongQingGuangHuan_Ticket_OrderList_Export)
    public ResponseEntity<byte[]> exportOrderList(GetOrderListRequest request) throws Exception {
        request.setPageIndex(0);
        var data = ticketService.getOrderList(request).getData();
        String fileName = "预约订单列表-" + LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyyMMddHHmmssSSS")) + ".xlsx";
        return easyExcelExport(data, GetOrderListRes.class, fileName);
    }


    @ApiOperation("获取退单列表")
    @RequestMapping(value = "/GetReturnOrderList", method = RequestMethod.POST)
    @CheckPermission(PermissionList.ChongQingGuangHuan_Ticket_ReturnOrderList)
    public BizResult<Pager<GetReturnOrderListRes>> getReturnOrderList(@RequestBody GetOrderListRequest request){
        return getResult(x -> ticketService.getReturnOrderList(x), request);
    }


    @ApiOperation("导出退单列表")
    @GetMapping("/ExportReturnOrderList")
    @IgnoreResponseBodyAdvice
    @CheckPermission(PermissionList.ChongQingGuangHuan_Ticket_ReturnOrderList_Export)
    public ResponseEntity<byte[]> exportReturnOrderList(GetOrderListRequest request) throws Exception {
        request.setPageIndex(0);
        var data = ticketService.getReturnOrderList(request).getData();
        String fileName = "退单列表-" + LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyyMMddHHmmssSSS")) + ".xlsx";
        return easyExcelExport(data, GetReturnOrderListRes.class, fileName);
    }
}
