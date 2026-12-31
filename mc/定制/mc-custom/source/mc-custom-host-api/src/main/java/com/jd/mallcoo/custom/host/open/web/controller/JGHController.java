package com.jd.mallcoo.custom.host.open.web.controller;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.base.Pager;
import com.jd.mallcoo.custom.contract.dto.jinguanghua.JGHStoredValueCardModel;
import com.jd.mallcoo.custom.contract.dto.jinguanghua.MemberInfoModelRes;
import com.jd.mallcoo.custom.contract.dto.yidigang.CreateOrderResponse;
import com.jd.mallcoo.custom.contract.request.jinguanghua.*;
import com.jd.mallcoo.custom.contract.response.jinguanghua.*;
import com.jd.mallcoo.custom.core.service.custom.JGHService;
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

@RestController
@Api(tags = "金光华 储值卡")
@RequestMapping("JGH")
public class JGHController extends BaseController{

    @Autowired
    private JGHService jghService;

    //region 购卡页面 相关
    @RequestMapping(value = "/GetStoredCardList", method = RequestMethod.POST)
    @ApiOperation("购卡列表页接口")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<GetStoredCardListResponse> getStoredCardList(@RequestBody GetStoredCardListRequest request) {
        return getResult(x -> jghService.getStoredCardList(x), request);
    }

    @RequestMapping(value = "/GetStoredCardDetail", method = RequestMethod.POST)
    @ApiOperation("储值卡详情页")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<JGHStoredValueCardModel> getStoredCardDetail(@RequestBody GetStoredCardListRequest request) {
        return getResult(x -> jghService.getStoredCardDetail(x), request);
    }


    @RequestMapping(value = "/GetStoredCardAgreement", method = RequestMethod.POST)
    @ApiOperation("获取储值卡协议")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<String> getStoredCardAgreement(@RequestBody GetStoredCardListRequest request) {
        return getResult(x -> jghService.getStoredCardAgreement(x), request);
    }


    @RequestMapping(value = "/CreateStoredSaleOrder", method = RequestMethod.POST)
    @ApiOperation("购卡")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<CreateOrderResponse> createStoredSaleOrder(@RequestBody GetStoredCardListRequest request) {
        return getResult(x -> jghService.createStoredSaleOrder(x), request);
    }


    @RequestMapping(value = "/GetCrmMemberInfo", method = RequestMethod.POST)
    @ApiOperation("查询龙腾会员信息")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<MemberInfoModelRes> getCrmMemberInfo (@RequestBody BaseUserIdRequest request) {
        return getResult(x -> jghService.getCrmMemberInfo(x), request);
    }


    //endregion

    //region 储值卡订单相关 接口
    @RequestMapping(value = "/GetStoredCardOrderList", method = RequestMethod.POST)
    @ApiOperation("储值卡订单列表")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Pager<GetStoredCardOrderResponse>> getStoredCardOrderList(@RequestBody GetStoredCardOrderListRequest request) {
        return getResult(x -> jghService.getStoredCardOrderList(x), request);
    }
//    C端 直接通过支付单号调用支付中心
//    @RequestMapping(value = "/GotoPay", method = RequestMethod.POST)
//    @ApiOperation("去支付")
//    public BizResult<CreateOrderResponse> gotoPay(@RequestBody GetStoredCardListRequest request) {
//        return getResult(x -> jghService.gotoPay(x), request);
//    }

    @RequestMapping(value = "/CancelOrder", method = RequestMethod.POST)
    @ApiOperation("取消订单")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Boolean> cancelOrder(@RequestBody CancelStoredCardOrderRequest request) {
        return getResult(x -> jghService.cancelOrder(x), request);
    }


    //region 2023.2.7 -
    @RequestMapping(value = "/StoreSaleQuery", method = RequestMethod.POST)
    @ApiOperation("查询制卡进度")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Boolean> storeSaleQuery(@RequestBody CancelStoredCardOrderRequest request) {
        return getResult(x -> jghService.storeSaleQuery(x), request);
    }

    //endregion



    //endregion

    //region 我的卡包 接口
    @RequestMapping(value = "/GetMyStoredCardList", method = RequestMethod.POST)
    @ApiOperation("我的卡包列表")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<List<GetMyStoreCardListResponse>> getMyStoredCardList(@RequestBody GetMyStoredCardListRequest request) {
        return getResult(x -> jghService.getMyStoredCardList(x), request);
    }
    @RequestMapping(value = "/GetMyStoredCardUseRules", method = RequestMethod.POST)
    @ApiOperation("我的卡包-使用规则")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<JGHStoredValueCardModel> getMyStoredCardUseRules(@RequestBody GetStoreCardDetailRequest request) {
        return getResult(x -> jghService.getMyStoredCardUseRules(x), request);
    }

    @RequestMapping(value = "/StoredCardRefund", method = RequestMethod.POST)
    @ApiOperation("退卡接口")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Boolean> storedCardRefund(@RequestBody StoredCardRefundRequest request) {
        request.setRefundType(2);
        return getResult(x -> jghService.storedCardRefund(x), request);
    }

    @RequestMapping(value = "/GetStorePayBarCode", method = RequestMethod.POST)
    @ApiOperation("二维码接口")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<GetStoredCardBarCodeResponse> getStorePayBarCode(@RequestBody StoredCardRefundRequest request) {
        return getResult(x -> jghService.getStorePayBarCode(x), request);
    }

    @RequestMapping(value = "/GetStoreCardInfo", method = RequestMethod.POST)
    @ApiOperation("储值卡余额")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<GetMyStoredCardResponse> getStoreCardInfo(@RequestBody StoredCardRefundRequest request) {
        return getResult(x -> jghService.getStoreCardInfo(x), request);
    }

    @RequestMapping(value = "/GetStoreConsumes", method = RequestMethod.POST)
    @ApiOperation("消费明细")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<StoreConsumesResponse> getStoreConsumes(@RequestBody GetStoredConsumesListRequest request) {
        return getResult(x -> jghService.getStoreConsumes(x), request);
    }

    //endregion


}
