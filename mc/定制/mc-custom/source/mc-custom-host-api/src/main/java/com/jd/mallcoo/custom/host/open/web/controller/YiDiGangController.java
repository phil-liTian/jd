package com.jd.mallcoo.custom.host.open.web.controller;

import com.jd.mallcoo.custom.common.annotations.IgnoreResponseBodyAdvice;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.base.IdRequest;
import com.jd.mallcoo.custom.contract.base.Pager;
import com.jd.mallcoo.custom.contract.dto.yidigang.*;
import com.jd.mallcoo.custom.contract.dto.yidigang.greentask.*;
import com.jd.mallcoo.custom.core.client.medal.dto.UserMissionListResponse;
import com.jd.mallcoo.custom.core.service.custom.YiDiGangService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;

import com.jdd.mallcoo.user.login.AuthenticationModeEnum;
import com.jdd.mallcoo.user.login.LoginUtil;
import com.jdd.mallcoo.user.login.UserLoginValidate;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;

import java.util.List;

@RestController
@Api(tags = "颐堤港")
@RequestMapping("YiDiGang")
public class YiDiGangController extends BaseController {

    @Autowired
    private YiDiGangService yidigangService;

    @RequestMapping(value = "/IsCompanyInside", method = RequestMethod.POST)
    @ApiOperation("是否是公司内部员工")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<IsCompanyInsideAndConfigResponse> isCompanyInside(
            @RequestBody IsCompanyInsideAndConfigRequest request) {
        return getResult(x -> yidigangService.isCompanyInsideAndConfig(x), request);
    }

    @PostMapping("getMonthConfig")
    public BizResult<MonthConfigResponse> getMonthConfig(
            @RequestBody BaseUserIdRequest request) {
        return getResult(x -> yidigangService.getMonthConfig(x), request);
    }


    /**
     * 查询月租类型
     *
     * @param request
     * @return
     */
    @RequestMapping(value = "/getUserType", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<List<GetUserTypeResponse>> getUserType(@RequestBody GetUserTypeRequest request) {
        return getResult(x -> yidigangService.getUserType(x), request);
    }

    @RequestMapping(value = "/getUserTypeById", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<GetUserTypeResponse> getUserTypeById(@RequestBody UserTypeByIdRequest request) {
        return getResult(x -> yidigangService.getUserTypeById(x), request);
    }


    @RequestMapping(value = "/ApplyMonthCard", method = RequestMethod.POST)
    @ApiOperation("申请月租车")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Boolean> applyMonthCard(@RequestBody ApplyMonthCardRequest request) {
        return getResult(x -> yidigangService.applyMonthCard(x), request);
    }

    @RequestMapping(value = "/hasOrder", method = RequestMethod.POST)
    @ApiOperation("是否产生过有效订单")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Boolean> hasOrder(@RequestBody BaseUserIdRequest request) {
        return getResult(x -> yidigangService.hasOrder(x), request);
    }


    @RequestMapping(value = "/UnbindCardNo", method = RequestMethod.POST)
    @ApiOperation("解绑车牌")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Boolean> unbindCardNo(@RequestBody ChangebindCardNoRequest request) {
        return getResult(x -> yidigangService.unbindCardNo(x), request);
    }


//    @RequestMapping(value = "/getWhiteList", method = RequestMethod.POST)
//    @ApiOperation("月租白名单")
//    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
//    public BizResult<WhiteListResponse> getWhiteList(@RequestBody BaseUserIdRequest request) {
//        return getResult(x->yidigangService.getWhiteList(x), request);
//    }


    @RequestMapping(value = "/CreateOrder", method = RequestMethod.POST)
    @ApiOperation("购买月租车")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<CreateOrderResponse> createOrder(@RequestBody CreateOrderRequest request) {
        return getResult(x -> yidigangService.createOrder(x), request);
    }

    @RequestMapping(value = "/PayOrderNotify", method = RequestMethod.POST)
    @ApiOperation("支付成功通知")
    @IgnoreResponseBodyAdvice
    public PayNotifyResponse payOrderNotify(@RequestBody payOrderNotifyRequest request) {
        return yidigangService.payOrderNotify(request);
    }

    @RequestMapping(value = "/AddbindCardNo", method = RequestMethod.POST)
    @ApiOperation("订单添加车牌")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Boolean> addbindCardNo(@RequestBody ChangebindCardNoRequest request) {
        return getResult(x -> yidigangService.addbindCardNo(x), request);
    }

    @RequestMapping(value = "/getApplyRecord", method = RequestMethod.POST)
    @ApiOperation("申请记录")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Pager<ApplyRecordResponse>> getApplyRecord(@RequestBody ApplyRecordRequest request) {
        return getResult(x -> yidigangService.getApplyRecord(x), request);
    }

    @RequestMapping(value = "/orderList", method = RequestMethod.POST)
    @ApiOperation("订单记录")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Pager<OrderResponse>> orderList(@RequestBody OrderListRequest request) {
        return getResult(x -> yidigangService.orderList(x), request);
    }

    @RequestMapping(value = "/getOrder", method = RequestMethod.POST)
    @ApiOperation("订单详情")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<OrderResponse> getOrder(@RequestBody IdRequest request) {
        return getResult(x -> yidigangService.getOrder(x), request);
    }


    @RequestMapping(value = "/invoicing", method = RequestMethod.POST)
    @ApiOperation("开票")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<InvoicingResponse> invoicing(@RequestBody InvoicingRequest request) {
        return getResult(x -> yidigangService.invoicing(x), request);
    }
    //region 刷数据

    @RequestMapping(value = "/frozenUser", method = RequestMethod.POST)
    @ApiOperation("冻结用户")
    public BizResult<Boolean> frozenUser(@RequestBody BaseUserIdRequest request) {
        return getResult(x -> yidigangService.frozenUser(x), request);
    }

    @RequestMapping(value = "/monthCardList", method = RequestMethod.POST)
    public BizResult<List<String>> monthCardList(@RequestBody BaseMallIDRequest request) {
        return getResult(x -> yidigangService.monthCardList(x), request);
    }

    @RequestMapping(value = "/updateCardandUser", method = RequestMethod.POST)
    public BizResult<Boolean> updateCardandUser(@RequestBody UpdateCardandUserRequest request) {
        return getResult(x -> yidigangService.updateCardandUser(x), request);
    }

    @RequestMapping(value = "/updateMonthCardType", method = RequestMethod.POST)
    public BizResult<Boolean> updateMonthCardType(@RequestBody UpdateMonthCardTypeRequest request) {
        return getResult(x -> yidigangService.updateMonthCardType(x), request);
    }

    @RequestMapping(value = "/delUser", method = RequestMethod.POST)
    public BizResult<Boolean> delUser(@RequestBody IdRequest request) {
        return getResult(x -> yidigangService.delUser(x), request);
    }

    @RequestMapping(value = "/updateInvalidTime", method = RequestMethod.POST)
    public BizResult<Boolean> updateInvalidTime(@RequestBody updateInvalidTimeRequest request) {
        return getResult(x -> yidigangService.updateInvalidTime(x), request);
    }
    //endregion


    @RequestMapping(value = "/userMission", method = RequestMethod.POST)
    @ApiOperation("获取用户勋章任务进度")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ON_DEMAND)
    public BizResult<List<UserMissionListResponse>> userMission(@RequestBody UserMissionRequest request) {
        return getResult(x -> yidigangService.userMission(x), request);
    }


    @RequestMapping(value = "/syncUserResult", method = RequestMethod.POST)
    public BizResult<Boolean> syncUserResult(@RequestBody SyncUserResultRequest request) {
        return getResult(x -> yidigangService.syncUserResult(x), request);
    }


    @RequestMapping(value = "/GetStoreCode", method = RequestMethod.POST)
    public BizResult<String> GetStoreCode(@RequestBody GetStoreCodeRequest request) {
        return getResult(x -> yidigangService.GetStoreCode(x), request);
    }

    //region 精选商户接口

    @RequestMapping(value = "/GetShopList", method = RequestMethod.POST)
    @ApiOperation("获取店铺列表")
    public BizResult<Pager<SelectShopResponse>> getShopList(@RequestBody GetShopListRequest request) {
        return getResult(x -> yidigangService.getShopList(x), request);
    }

    @RequestMapping(value = "/GetShopPage", method = RequestMethod.POST)
    @ApiOperation("获取内层商户列表")
    public BizResult<Pager<SelectShopResponse>> getShopPage(@RequestBody GetShopListRequest request) {
        return getResult(x -> yidigangService.getShopPage(x), request);
    }

    @RequestMapping(value = "/GetShopPageV2", method = RequestMethod.POST)
    @ApiOperation("获取内层商户列表")
    public BizResult<Pager<SelectShopResponse>> getShopPageV2(@RequestBody GetShopListRequest request) {
        return getResult(x -> yidigangService.getShopPageV2(x), request);
    }

    @RequestMapping(value = "/GetProductList", method = RequestMethod.POST)
    @ApiOperation("获取商品列表")
    public BizResult<Pager<SelectProductResponse>> getProductList(@RequestBody GetProductListRequest request) {
        return getResult(x -> yidigangService.getProductList(x), request);
    }

    //endregion 精选商户接口


    @PostMapping(value = "/QueryCleanupBonus")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<QueryCleanupBonusResponse> QueryCleanupBonus(@RequestBody BaseUserIdRequest request) {
        return getResult(x -> yidigangService.QueryCleanupBonus(x), request);
    }

    //region 售票活动

    @ApiOperation("获取所有售票活动")
    @RequestMapping(value = "/GetAllActivityTicket", method = RequestMethod.POST)
    public BizResult<List<GetAllActivityInfoResponse>> GetAllActivityTicket(@RequestBody BaseMallIDRequest request) {
        return getResult(x -> yidigangService.GetAllActivityTicket(x), request);
    }

    @ApiOperation("获取售票活动绑定报名活动ID")
    @RequestMapping(value = "/GetActivityTicketConfig", method = RequestMethod.POST)
    public BizResult<Long> GetActivityTicketConfig(@RequestBody IdRequest request) {
        return getResult(x -> yidigangService.GetActivityTicketConfig(x), request);
    }


    @ApiOperation("绑定活动订单ID")
    @RequestMapping(value = "/BindActivityTicketIDList", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Boolean> BindActivityTicketIDList(@RequestBody BindActivityTicketIDListRequest request) {
        return getResult(x -> yidigangService.BindActivityTicketIDList(x), request);
    }


    @ApiOperation("取消绑定活动订单")
    @RequestMapping(value = "/CancelBindActivityTicketID", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Boolean> CancelBindActivityTicketID(@RequestBody CancelBindActivityTicketRequest request) {
        return getResult(x -> yidigangService.CancelBindActivityTicketID(x), request);
    }

    @ApiOperation("查询活动订单关联信息")
    @RequestMapping(value = "/GetActivityOrderInfo", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<GetActivityOrderInfoResponse> GetActivityOrderInfo(@RequestBody GetActivityTicketOrderInfoRequest request) {
        return getResult(x -> yidigangService.GetActivityOrderInfo(x), request);
    }


    //endregion

    //region 绿意值
    @RequestMapping(value = "/getTaskList", method = RequestMethod.POST)
    public BizResult<List<TaskResponse>> getTaskList(@RequestBody BaseUserIdRequest request) {
        return getResult(x -> yidigangService.getTaskList(x), request);
    }

    @RequestMapping(value = "/getTask", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<TaskResponse> getTask(@RequestBody IdRequest request) {
        return getResult(x -> yidigangService.getTask(x), request);
    }

    @RequestMapping(value = "/getUserGreenValue", method = RequestMethod.POST)
    public BizResult<UserGreenValueResponse> getUserGreenValue(@RequestBody BaseUserIdRequest request) {
        return getResult(x -> yidigangService.getUserGreenValue(x), request);
    }

    @RequestMapping(value = "/Assistance", method = RequestMethod.POST)
    public BizResult<Integer> Assistance(@RequestBody AssistanceRequest request) {
        return getResult(x -> yidigangService.Assistance(x), request);
    }

    @RequestMapping(value = "/weChatStep", method = RequestMethod.POST)
    public BizResult<WeChatStepResponse> weChatStep(@RequestBody UpdateWeChatStepRequest request) {
        return getResult(x -> yidigangService.weChatStep(x), request);
    }

    @RequestMapping(value = "/qrCodeTask", method = RequestMethod.POST)
    public BizResult<Integer> qrCodeTask(@RequestBody QrCodeTaskRequest request) {
        return getResult(x -> yidigangService.qrCodeTask(x), request);
    }

    @RequestMapping(value = "/drawOfTask", method = RequestMethod.POST)
    public BizResult<Boolean> drawOfTask(@RequestBody IdRequest request) {
        return getResult(x -> yidigangService.drawOfTask(x), request);
    }

    @RequestMapping(value = "/RedeemingPoint", method = RequestMethod.POST)
    public BizResult<Boolean> RedeemingPoint(@RequestBody RedeemingPointRequest request) {
        return getResult(x -> yidigangService.RedeemingPoint(x), request);
    }

    @RequestMapping(value = "/myGreenValue", method = RequestMethod.POST)
    public BizResult<com.jd.mallcoo.contract.Pager<MyGreenValueResponse>> myGreenValue(@RequestBody MyGreenValueRequest request) {
        return getResult(x -> yidigangService.myGreenValue(x), request);
    }

    @RequestMapping(value = "/rankingGreenValue", method = RequestMethod.POST)
    public BizResult<RankingGreenValueResponse> rankingGreenValue(@RequestBody BaseUserIdRequest request) {
        return getResult(x -> yidigangService.rankingGreenValue(x), request);
    }
    @RequestMapping(value = "/clearData", method = RequestMethod.POST)
    public BizResult<Boolean> clearData(@RequestBody BaseMallIDRequest request) {
        return getResult(x -> yidigangService.clearData(x), request);
    }
    @RequestMapping(value = "/delGreenValueRecord", method = RequestMethod.POST)
    public BizResult<Boolean> delGreenValueRecord(@RequestBody IdRequest request) {
        return getResult(x -> yidigangService.delGreenValueRecord(x), request);
    }

    @RequestMapping(value = "/delUserTaskRecord", method = RequestMethod.POST)
    public BizResult<Boolean> delUserTaskRecord(@RequestBody IdRequest request) {
        return getResult(x -> yidigangService.delUserTaskRecord(x), request);
    }

    @RequestMapping(value = "/updateUserGreenValue", method = RequestMethod.POST)
    public BizResult<Boolean> updateUserGreenValue(@RequestBody updateUserGreenValueRequest request) {
        return getResult(x -> yidigangService.updateUserGreenValue(x), request);
    }


    @RequestMapping(value = "/visitTask", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult visitTask(@RequestBody VisitTaskRequest request) {
        request.setUserId(LoginUtil.getUserId());
        return getResult(x -> yidigangService.visitTask(x), request);
    }
    //endregion

}
