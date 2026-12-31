package com.jd.mallcoo.custom.host.open.web.controller;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.dto.njgh.NJGHReservationConfigDto;
import com.jd.mallcoo.custom.contract.dto.njgh.NJGHOrderDetailDto;
import com.jd.mallcoo.custom.contract.dto.njgh.NJGHSubOrderDetailDto;
import com.jd.mallcoo.custom.contract.dto.njgh.NJGHReservationSubOrderCodeDto;
import com.jd.mallcoo.custom.contract.dto.njgh.SubmitReservationResponse;
import com.jd.mallcoo.custom.contract.dto.njgh.TimeSlotStockDto;
import com.jd.mallcoo.custom.contract.request.njgh.CancelMainOrderPaymentRequest;
import com.jd.mallcoo.custom.contract.request.njgh.CancelReservationRequest;
import com.jd.mallcoo.custom.contract.request.njgh.DetailNJGHAudioGuideRequest;
import com.jd.mallcoo.custom.contract.request.njgh.DetailNJGHMuralSpaceRequest;
import com.jd.mallcoo.custom.contract.request.njgh.GetMyReservationOrdersRequest;
import com.jd.mallcoo.custom.contract.request.njgh.GetColumnTicketsRequest;
import com.jd.mallcoo.custom.contract.request.njgh.GetOrderDetailRequest;
import com.jd.mallcoo.custom.contract.request.njgh.GetSubOrderCodesRequest;
import com.jd.mallcoo.custom.contract.request.njgh.RefreshSubOrderStatusRequest;
import com.jd.mallcoo.custom.contract.request.njgh.GetSubOrderDetailRequest;
import com.jd.mallcoo.custom.contract.request.njgh.GetTimeSlotStockRequest;
import com.jd.mallcoo.custom.contract.request.njgh.SubmitReservationRequest;
import com.jd.mallcoo.custom.core.service.custom.NJGHOrderService;
import com.jd.mallcoo.custom.core.service.custom.NJGHService;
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

import java.util.List;

/**
 * 南京光环来宾楼 - C端 API 接口
 *
 * @author liuxiaoqing45
 */
@RestController
@RequestMapping("/NJGH")
@Api(tags = "南京光环来宾楼-C端接口")
public class NJGHController extends BaseController {

    @Autowired
    private NJGHService njghService;
    @Autowired
    private NJGHOrderService njghOrderService;

    // region 首页配置

    @ApiOperation("获取首页配置")
    @RequestMapping(value = "/GetHomePageConfig", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ON_DEMAND)
    public BizResult<String> getHomePageConfig(@RequestBody BaseMallIDRequest request){
        return getResult(x -> njghService.getHomePageConfig(x), request);
    }

    // endregion

    // region 壁画空间配置

    @ApiOperation("获取壁画空间展区列表")
    @RequestMapping(value = "/GetMuralSpaceList", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ON_DEMAND)
    public BizResult getMuralSpaceList(@RequestBody BaseMallIDRequest request) {
        return getResult(x -> njghService.getMuralSpaceList(x), request);
    }

    @ApiOperation("获取壁画空间展区详情")
    @RequestMapping(value = "/GetMuralSpaceConfig", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ON_DEMAND)
    public BizResult getMuralSpaceDetail(@RequestBody DetailNJGHMuralSpaceRequest request) {
        return getResult(x -> njghService.getMuralSpaceDetail(x), request);
    }

    // endregion

    // region 语音讲解配置（列表模型）

    @ApiOperation("获取语音讲解点位列表")
    @RequestMapping(value = "/GetAudioGuideList", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ON_DEMAND)
    public BizResult getAudioGuideList(@RequestBody BaseMallIDRequest request) {
        return getResult(x -> njghService.getAudioGuideList(x), request);
    }

    @ApiOperation("获取语音讲解点位详情")
    @RequestMapping(value = "/GetAudioGuideDetail", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ON_DEMAND)
    public BizResult getAudioGuideDetail(@RequestBody DetailNJGHAudioGuideRequest request) {
        return getResult(x -> njghService.getAudioGuideDetail(x), request);
    }

    // endregion

    // region 参观预约配置

    @ApiOperation("获取参观预约配置")
    @RequestMapping(value = "/GetReservationConfig", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ON_DEMAND)
    public BizResult<NJGHReservationConfigDto> getReservationConfig(@RequestBody BaseMallIDRequest request) {
        return getResult(x -> njghService.getReservationConfig(x), request);
    }

    @ApiOperation("按栏目查询票种列表（含时间段）")
    @RequestMapping(value = "/GetColumnTickets", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ON_DEMAND)
    public BizResult<List<NJGHReservationConfigDto.TicketItem>> getColumnTickets(@RequestBody GetColumnTicketsRequest request) {
        return getResult(x -> njghService.getColumnTickets(x), request);
    }

    @ApiOperation("按票种+日期查询时段及剩余票")
    @RequestMapping(value = "/GetTimeSlotStock", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ON_DEMAND)
    public BizResult<List<TimeSlotStockDto>> getTimeSlotStock(@RequestBody GetTimeSlotStockRequest request) {
        return getResult(x -> njghService.getTimeSlotStock(x), request);
    }

    // endregion

    // region 预约订单（C端）

    @ApiOperation("提交预约（统一下单：免费直提 / 收费创建订单）")
    @RequestMapping(value = "/SubmitReservation", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<SubmitReservationResponse> submitReservation(@RequestBody SubmitReservationRequest request) {
        return getResult(x -> njghOrderService.submitReservation(x), request);
    }

    @ApiOperation("查询我的预约订单列表")
    @RequestMapping(value = "/GetMyReservationOrders", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult getMyReservationOrders(@RequestBody GetMyReservationOrdersRequest request) {
        return getResult(x -> njghOrderService.queryMyOrders(x), request);
    }

    @ApiOperation("按子单ID查询唯一码列表")
    @RequestMapping(value = "/GetSubOrderCodes", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<List<NJGHReservationSubOrderCodeDto>> getSubOrderCodes(@RequestBody GetSubOrderCodesRequest request) {
        return getResult(x -> njghOrderService.getSubOrderCodes(x), request);
    }

    @ApiOperation("查询订单详情（含支付单号）")
    @RequestMapping(value = "/GetOrderDetail", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<NJGHOrderDetailDto> getOrderDetail(@RequestBody GetOrderDetailRequest request) {
        return getResult(x -> njghOrderService.getOrderDetail(x), request);
    }

    @ApiOperation("查询子单详情")
    @RequestMapping(value = "/GetSubOrderDetail", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<NJGHSubOrderDetailDto> getSubOrderDetail(@RequestBody GetSubOrderDetailRequest request) {
        return getResult(x -> njghOrderService.getSubOrderDetail(x), request);
    }

    @ApiOperation("取消预约")
    @RequestMapping(value = "/CancelReservation", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult cancelReservation(@RequestBody CancelReservationRequest request) {
        return getResult(x -> {
            njghOrderService.cancelReservation(x);
            return null;
        }, request);
    }

    @ApiOperation("主单取消支付")
    @RequestMapping(value = "/CancelMainOrderPayment", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult cancelMainOrderPayment(@RequestBody CancelMainOrderPaymentRequest request) {
        return getResult(x -> {
            njghOrderService.cancelMainOrderPayment(x);
            return null;
        }, request);
    }

    @ApiOperation("刷新子单状态（根据code实际状态修正子单状态，并同步主单状态）")
    @RequestMapping(value = "/RefreshSubOrderStatus", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Integer> refreshSubOrderStatus(@RequestBody RefreshSubOrderStatusRequest request) {
        return getResult(x -> njghOrderService.refreshSubOrderStatus(
                x.getSubOrderId(), x.getUserId()), request);
    }

    // endregion
}