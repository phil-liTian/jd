package com.jd.mallcoo.custom.host.mp.web.controller;

import com.jd.mallcoo.custom.common.annotations.IgnoreResponseBodyAdvice;
import com.jd.mallcoo.custom.host.mp.web.core.PermissionList;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.mp.contract.base.IdRequest;
import com.jd.mallcoo.custom.mp.contract.base.OperateLogDto;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.request.huiju.car.*;
import com.jd.mallcoo.custom.mp.contract.request.huiju.car.GetMonthCarAuthListRequest;
import com.jd.mallcoo.custom.mp.contract.response.hjcar.*;
import com.jd.mallcoo.custom.mp.contract.response.hjcar.MonthCarAuthResponse;
import com.jd.mallcoo.custom.mpcore.service.custom.HuiJuCarService;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.http.ResponseEntity;
import org.springframework.web.bind.annotation.*;

import javax.validation.Valid;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.List;

@RestController
@RequestMapping("/HJCar")
@Api(tags = "荟聚月租车MP接口")
public class HuiJuCarController extends BaseController{

    @Autowired
    private HuiJuCarService huiJuService;

    @ApiOperation("查询基础配置")
    @RequestMapping(value = "/GetCarConfig", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HJ_Month_Car_Config)
    public BizResult<GetCarConfigResponse> GetCarConfig(@RequestBody @Valid BaseMallIDRequest request){
        return getResult(x -> huiJuService.getCarConfig(x), request);
    }


    @ApiOperation("更新基础配置")
    @RequestMapping(value = "/UpdateCarConfig", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HJ_Month_Car_Config_Edit)
    public BizResult<Boolean> UpdateCarConfig(@RequestBody @Valid UpdateCarConfigRequest request){
        return getResult(x -> huiJuService.updateCarConfig(x), request);
    }

    @ApiOperation("订单列表")
    @RequestMapping(value = "/GetOrderList", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HJ_Month_Car_Order_List)
    public BizResult<Pager<GetCarOrderResponse>> GetOrderList(@RequestBody @Valid GetOrderListRequest request){
        return getResult(x -> huiJuService.getOrderList(x), request);
    }

    @ApiOperation("导出订单列表")
    @GetMapping("/ExportOrderList")
    @IgnoreResponseBodyAdvice
    @CheckPermission(PermissionList.HJ_Month_Car_Order_List_Export)
    public ResponseEntity<byte[]> ExportOrderList(GetOrderListRequest request) throws Exception {
        request.setPageIndex(0);
        var data = huiJuService.getOrderList(request).getData();
        String fileName = "月租车订单列表-" + LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyyMMddHHmmssSSS")) + ".xlsx";
        return easyExcelExport(data, GetCarOrderResponse.class, fileName);
    }

    @ApiOperation("获取订单日志")
    @RequestMapping(value = "/GetOrderLogs", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HJ_Month_Car_Order_List)
    public BizResult<List<OperateLogDto>> GetOrderLogs(@RequestBody IdRequest request)
    {
        return getResult(x -> huiJuService.getOrderLogs(x), request);
    }

    @ApiOperation("协议授权列表")
    @RequestMapping(value = "/GetMonthCarAuthList", method = RequestMethod.POST)
    // @CheckPermission(PermissionList.HJ_Month_Car_Agreement_Auth_List)
    public BizResult<Pager<MonthCarAuthResponse>> GetMonthCarAuthList(@RequestBody @Valid GetMonthCarAuthListRequest request) {
        return getResult(x -> huiJuService.getMonthCarAuthList(x), request);
    }

    @ApiOperation("导出协议授权列表")
    @GetMapping("/ExportMonthCarAuthList")
    @IgnoreResponseBodyAdvice
    // @CheckPermission(PermissionList.HJ_Month_Car_Agreement_Auth_Export)
    public ResponseEntity<byte[]> ExportMonthCarAuthList(GetMonthCarAuthListRequest request) throws Exception {
        request.setPageIndex(0);
        var data = huiJuService.getMonthCarAuthList(request).getData();
        String fileName = "月租车协议授权列表-" + LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyyMMddHHmmssSSS")) + ".xlsx";
        return easyExcelExport(data, MonthCarAuthResponse.class, fileName);
    }


}
