package com.jd.mallcoo.custom.host.open.web.controller;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.base.Pager;
import com.jd.mallcoo.custom.contract.request.hjLease.*;
import com.jd.mallcoo.custom.contract.response.hjLease.*;
import com.jd.mallcoo.custom.core.service.custom.HJLeaseService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jdd.mallcoo.user.login.AuthenticationModeEnum;
import com.jdd.mallcoo.user.login.UserLoginValidate;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestMethod;
import org.springframework.web.bind.annotation.RestController;

import javax.validation.Valid;
import java.util.List;

@RestController
@Api(tags = "荟聚租借API")
@RequestMapping("HJLease")
public class HJLeaseController extends BaseController{

    @Autowired
    private HJLeaseService hjLeaseService;

    @ApiOperation("查询物品信息")
    @RequestMapping(value = "/GetLeaseItemDetail", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ON_DEMAND)
    public BizResult<GetLeaseItemResponse> getLeaseItemDetail(@RequestBody @Valid GetLeaseItemRequest request){
        return getResult(x -> hjLeaseService.getLeaseItemDetail(x), request);
    }

    @ApiOperation("查询储物柜数量")
    @RequestMapping(value = "/GetCabinetInfo", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ON_DEMAND)
    public BizResult<GetCabinetInfoModel> getCabinetInfo(@RequestBody @Valid GetLeaseItemRequest request){
        return getResult(x -> hjLeaseService.getCabinetInfo(x), request);
    }

    @ApiOperation("租借物品")
    @RequestMapping(value = "/LeaseItem", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ON_DEMAND)
    public BizResult<LeaseItemResponse> leaseItem(@RequestBody @Valid LeaseItemRequest request){
        return getResult(x -> hjLeaseService.leaseItem(x), request);
    }

    @ApiOperation("储物柜开柜/归还")
    @RequestMapping(value = "/OpenCabinet", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ON_DEMAND)
    public BizResult<Integer> openCabinet(@RequestBody @Valid OpenCabinetRequest request){
        return getResult(x -> hjLeaseService.openCabinet(x), request);
    }

    @ApiOperation("雨伞归还")
    @RequestMapping(value = "/ReturnUmbrella", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ON_DEMAND)
    public BizResult<Boolean> returnUmbrella(@RequestBody @Valid ReturnUmbrellaRequest request){
        return getResult(x -> hjLeaseService.returnUmbrella(x), request);
    }


    @ApiOperation("获取区域设备列表-废弃")
    @RequestMapping(value = "/GetDeviceList", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ON_DEMAND)
    public BizResult<List<GetDeviceStatusRes>> getDeviceList(@RequestBody GetDeviceListRequest request){
        return getResult(x -> hjLeaseService.getDeviceList(x), request);
    }

    @ApiOperation("获取设备可用情况")
    @RequestMapping(value = "/CanUseNumber", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ON_DEMAND)
    public BizResult<List<CanUseNumberRes>> canUseNumber(@RequestBody @Valid BaseUserIdRequest request){
        return getResult(x -> hjLeaseService.canUseNumber(x), request);
    }

    @ApiOperation("根据设备类型获取设备区域信息")
    @RequestMapping(value = "/GetAreaDevices", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ON_DEMAND)
    public BizResult<List<GetAreaDevicesRes>> getAreaDevices(@RequestBody @Valid GetAreaDevicesRequest request){
        return getResult(x -> hjLeaseService.getAreaDevices(x), request);
    }

    @ApiOperation("订单数量")
    @RequestMapping(value = "/OrderCount", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ON_DEMAND)
    public BizResult<Long> orderCount(@RequestBody GetLeaseOrderCountRequest request){
        return getResult(x -> hjLeaseService.orderCount(x), request);
    }

    @ApiOperation("我的订单")
    @RequestMapping(value = "/GetLeaseOrder", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ON_DEMAND)
    public BizResult<Pager<GetLeaseOrderListResponse>> getLeaseOrder(@RequestBody GetLeaseOrderListRequest request){
        return getResult(x -> hjLeaseService.getLeaseOrder(x), request);
    }


    @ApiOperation("取消订单")
    @RequestMapping(value = "/CancelLeaseOrder", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ON_DEMAND)
    public BizResult<Boolean> cancelLeaseOrder(@RequestBody GetLeaseOrderDetailRequest request){
        return getResult(x -> hjLeaseService.cancelLeaseOrder(x), request);
    }



    @ApiOperation("查询租借物品配置")
    @RequestMapping(value = "/GetLeaseDescription", method = RequestMethod.POST)
    public BizResult<String> getLeaseDescription(@RequestBody GetLeaseDescriptionRequest request){
        return getResult(x -> hjLeaseService.getLeaseDescription(x), request);
    }

    @ApiOperation("订单详情")
    @RequestMapping(value = "/GetLeaseOrderDetail", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ON_DEMAND)
    public BizResult<GetLeaseOrderDetailResponse> getLeaseOrderDetail(@RequestBody @Valid GetLeaseOrderDetailRequest request){
        return getResult(x -> hjLeaseService.getLeaseOrderDetail(x), request);
    }


    @ApiOperation("支付 押金/使用费")
    @RequestMapping(value = "/PayAmountByOrderNo", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ON_DEMAND)
    public BizResult<LeaseItemResponse> payAmountByOrderNo(@RequestBody PayUseFeeRequest request){
        return getResult(x -> hjLeaseService.payAmountByOrderNo(x), request);
    }

    @ApiOperation("计算使用费")
    @RequestMapping(value = "/PreUsageFee", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ON_DEMAND)
    public BizResult<PreUseFeeResponse> preUsageFee(@RequestBody PreUseFeeRequest request){
        return getResult(x -> hjLeaseService.preUsageFee(x), request);
    }



    @ApiOperation("获取区域列表")
    @RequestMapping(value = "/GetAreaList", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ON_DEMAND)
    public BizResult<List<GetAreaListResponse>> getAreaList(@RequestBody GetAreaListRequest request){
        return getResult(x -> hjLeaseService.getAreaList(x), request);
    }

}
