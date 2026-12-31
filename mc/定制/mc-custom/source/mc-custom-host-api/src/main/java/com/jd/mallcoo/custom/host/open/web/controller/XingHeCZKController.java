package com.jd.mallcoo.custom.host.open.web.controller;


import com.jd.mallcoo.custom.contract.base.*;
import com.jd.mallcoo.custom.contract.request.jinguanghua.CancelStoredCardOrderRequest;
import com.jd.mallcoo.custom.contract.request.jinguanghua.CheckShoppingCardPaymentsRequest;
import com.jd.mallcoo.custom.contract.request.jinguanghua.GetStoredCardOrderListRequest;
import com.jd.mallcoo.custom.contract.request.xingheCZK.*;
import com.jd.mallcoo.custom.contract.response.xingheCZK.*;
import com.jd.mallcoo.custom.core.service.custom.XingHeCZKService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jdd.mallcoo.user.login.AuthenticationModeEnum;
import com.jdd.mallcoo.user.login.LoginUtil;
import com.jdd.mallcoo.user.login.UserLoginValidate;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import java.util.List;

@RestController
@Api(tags = "星河-储值卡接口")
@RequestMapping("XingHe")
public class XingHeCZKController extends BaseController{

    @Autowired
    private XingHeCZKService xingHeCZKService;

    //region API

    @PostMapping(value = "/GetMyStoredCard")
    @ApiOperation("查询我的提货卡信息")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ON_DEMAND)
    public BizResult<GetMyStoredCardResponse> GetMyStoredCard(@RequestBody BaseUserIdRequest request) {
        return getResult(x -> xingHeCZKService.getMyStoredCard(x), request);
    }

    @PostMapping(value = "/GetStoredCardList")
    @ApiOperation("查询提货卡列表")
    public BizResult<GetStoredCardListResponse> GetStoredCardList(@RequestBody BasePageRequest request) {
        return getResult(x -> xingHeCZKService.getStoredCardList(x), request);
    }

    @PostMapping(value = "/GetStoredCardListV2")
    @ApiOperation("查询提货卡列表V2[带筛选]")
    public BizResult<List<GetShoppingCardModel>> GetStoredCardList(@RequestBody GetStoredCardListRequest request) {
        return getResult(x -> xingHeCZKService.getStoredCardListV2(x), request);
    }

    @PostMapping(value = "/ActivateStoredValueCard")
    @ApiOperation("开通储值卡")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Boolean> ActivateStoredValueCard(@RequestBody BaseUserIdRequest request) {
        return getResult(x -> xingHeCZKService.activateStoredValueCard(x), request);
    }

    @PostMapping(value = "/GetTopCarouselAndReceiveList")
    @ApiOperation("查询顶部轮播文案和待领取卡")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ON_DEMAND)
    public BizResult<GetTopCarouselAndReceiveResponse> GetTopCarouselAndReceiveList(@RequestBody BaseUserIdRequest request) {
        return getResult(x -> xingHeCZKService.getTopCarouselAndReceiveList(x), request);
    }

    @PostMapping(value = "/GetMyCardBag")
    @ApiOperation("查询我的卡包列表")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<GetMyCardBagResponse> GetMyCardBag(@RequestBody GetMyCardListRequest request) {
        return getResult(x -> xingHeCZKService.getMyCardBag(x), request);
    }

    @PostMapping(value = "/GetMyCard")
    @ApiOperation("查询我的卡")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<GetMyCardResponse> GetMyCard(@RequestBody BaseUserIdRequest request) {
        return getResult(x -> xingHeCZKService.getMyCard(x), request);
    }



    @PostMapping(value = "/GetPresentList")
    @ApiOperation("查询转赠中接口-[未使用]")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<List<GetTopCarouselAndReceiveResponse.PresentReceiveCardInfo>> GetPresentList(@RequestBody BaseUserIdRequest request) {
        return getResult(x -> xingHeCZKService.getPresentList(x), request);
    }


    @PostMapping(value = "/GetStoredCardDetail")
    @ApiOperation("查询提货卡卡详情")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ON_DEMAND)
    public BizResult<GetStoredCardDetailResponse> GetStoredCardDetail(@RequestBody GetStoredCardDetailRequest request) {
        return getResult(x -> xingHeCZKService.getStoredCardDetail(x), request);
    }

    @PostMapping(value = "/GetPurchaseCardDetail")
    @ApiOperation("确认购卡-详情")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<GetPurchaseCardDetailResponse> GetPurchaseCardDetail(@RequestBody GetPurchaseCardDetailRequest request) {
        return getResult(x -> xingHeCZKService.getPurchaseCardDetail(x), request);
    }

    @PostMapping(value = "/GetPurchaseCardDeductionConfig")
    @ApiOperation("购卡-抵扣配置")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<GetPurchaseCardDeductionResponse> GetPurchaseCardDeductionConfig(@RequestBody GetPurchaseCardDeductionRequest request) {
        return getResult(x -> xingHeCZKService.getPurchaseCardDeductionConfig(x), request);
    }

    @PostMapping(value = "/GetCardRechargeConfig")
    @ApiOperation("查询主卡充值配置")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<GetCardRechargeConfigResponse> GetCardRechargeConfig(@RequestBody BaseUserIdRequest request) {
        return getResult(x -> xingHeCZKService.getCardRechargeConfig(x), request);
    }

    @PostMapping(value = "/CardNameRegistration")
    @ApiOperation("提货卡记名登记")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<String> CardNameRegistration(@RequestBody CardNameRegistrationRequest request) {
        return getResult(x -> xingHeCZKService.cardNameRegistration(x), request);
    }

    @PostMapping(value = "/CardRecharge")
    @ApiOperation("COCO主卡充值")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<CreatePayOrderResponse> CardRecharge(@RequestBody CardRechargeRequest request) {
        return getResult(x -> xingHeCZKService.cardRecharge(x), request);
    }

    @PostMapping(value = "/PurchaseCard")
    @ApiOperation("购买储值卡")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<CreatePayOrderResponse> PurchaseCard(@RequestBody PurchaseCardRequest request) {
        return getResult(x -> xingHeCZKService.purchaseCard(x), request);
    }

    @PostMapping(value = "/GetOrderStatus")
    @ApiOperation("查询订单状态,返回成功页广告")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<GetOrderStatusResponse> GetOrderStatus(@RequestBody GetOrderStatusRequest request) {
        return getResult(x -> xingHeCZKService.getOrderStatus(x), request);
    }


    @RequestMapping(value = "/GetShopList", method = RequestMethod.POST)
    @ApiOperation("储值卡商户列表")
    public BizResult<List<GetShopListResponse>> GetShopList(
            @RequestBody GetShopListRequest request) {
        return getResult(x-> xingHeCZKService.getShopList(x), request);
    }

    @RequestMapping(value = "/GetShopListV2", method = RequestMethod.POST)
    @ApiOperation("储值卡商户列表[平铺]")
    public BizResult<GetShopListV2Response> GetShopListV2(
            @RequestBody GetShopListV2Request request) {
        return getResult(x-> xingHeCZKService.getShopListV2(x), request);
    }

    @RequestMapping(value = "/HasPaymentPassword", method = RequestMethod.POST)
    @ApiOperation("是否已设置支付密码")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Boolean> HasPaymentPassword(
            @RequestBody BaseUserIdRequest request) {
        request.setUserId(LoginUtil.getUserId());
        return xingHeCZKService.hasPaymentPassword(request);
    }

    @RequestMapping(value = "/SendVCode", method = RequestMethod.POST)
    @ApiOperation("发送验证码")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Boolean> SendVCode(
            @RequestBody BaseUserIdRequest request) {
        request.setUserId(LoginUtil.getUserId());
        return xingHeCZKService.sendVCode(request);
    }

    @RequestMapping(value = "/CheckVCode", method = RequestMethod.POST)
    @ApiOperation("校验验证码")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Boolean> CheckVCode(
            @RequestBody UpdatePasswordRequest request) {
        request.setUserId(LoginUtil.getUserId());
        return xingHeCZKService.checkVCode(request);
    }

    @RequestMapping(value = "/UpdatePassword", method = RequestMethod.POST)
    @ApiOperation("修改/设置 支付密码")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Boolean> UpdatePassword(
            @RequestBody UpdatePasswordRequest request) {
        return getResult(x-> xingHeCZKService.updatePassword(x), request);
    }

    @PostMapping(value = "/QryMemberTransList")
    @ApiOperation("查询消费记录")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<List<QryMemberTransListResponse>> QryMemberTransList(@RequestBody QryMemberTransListRequest request) {
        return getResult(x -> xingHeCZKService.qryMemberTransList(x), request);
    }


    @PostMapping(value = "/CheckCardPwd")
    @ApiOperation("校验密码")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Boolean> CheckCardPwd(@RequestBody CheckCardPwdRequest request) {
        return getResult(x -> xingHeCZKService.checkCardPwd(x), request);
    }

    @PostMapping(value = "/BarcodeCreation")
    @ApiOperation("生成付款码")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<BarcodeCreationRes> BarcodeCreation(@RequestBody BarcodeCreationRequest request) {
        return getResult(x -> xingHeCZKService.barcodeCreation(x, false), request);
    }


    @PostMapping(value = "/BarcodeCreationV2")
    @ApiOperation("生成付款码 + 会员信息")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<BarcodeCreationRes> BarcodeCreationV2(@RequestBody BarcodeCreationRequest request) {
        return getResult(x -> xingHeCZKService.barcodeCreation(x, true), request);
    }


    @PostMapping(value = "/ShoppingCardConfig")
    @ApiOperation("提货卡基础配置")
    public BizResult<String> ShoppingCardConfig(@RequestBody ShoppingCardConfigRequest request) {
        return getResult(x -> xingHeCZKService.shoppingCardConfig(x), request);
    }

    @PostMapping(value = "/NewBindCard")
    @ApiOperation("绑卡接口")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<NewBindCardRes> NewBindCard(@RequestBody NewBindCardRequest request) {
        return getResult(x -> xingHeCZKService.newBindCard(x), request);
    }

    //endregion api


    //region 储值卡订单相关 接口
    @RequestMapping(value = "/GetStoredCardOrderList", method = RequestMethod.POST)
    @ApiOperation("储值卡订单列表")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Pager<GetShoppingCardOrderResponse>> GetStoredCardOrderList(@RequestBody GetStoredCardOrderListRequest request) {
        return getResult(x -> xingHeCZKService.getStoredCardOrderList(x), request);
    }

    @RequestMapping(value = "/GetStoredCardOrderDetail", method = RequestMethod.POST)
    @ApiOperation("储值卡订单详情")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<GetShoppingCardOrderResponse> GetStoredCardOrderDetail(@RequestBody IdRequest request) {
        return getResult(x -> xingHeCZKService.getStoredCardOrderDetail(x), request);
    }


    @RequestMapping(value = "/CancelOrder", method = RequestMethod.POST)
    @ApiOperation("取消订单")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Boolean> cancelOrder(@RequestBody CancelStoredCardOrderRequest request) {
        return getResult(x -> xingHeCZKService.cancelOrder(x), request);
    }


    @RequestMapping(value = "/invoicing", method = RequestMethod.POST)
    @ApiOperation("开票")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<InvoicingResponse> invoicing(@RequestBody InvoicingRequest request) {
        return getResult(x -> xingHeCZKService.invoicing(x), request);
    }


    //endregion


    //region 查询当前商户是否支持提货卡支付
    @RequestMapping(value = "/CheckShoppingCardPayments", method = RequestMethod.POST)
    @ApiOperation("查询当前商户是否支持提货卡支付")
    public BizResult<Boolean> CheckShoppingCardPayments(@RequestBody CheckShoppingCardPaymentsRequest request) {
        return getResult(x -> xingHeCZKService.checkShoppingCardPayments(x), request);
    }
    //endregion

    //region  二期相关接口

    @RequestMapping(value = "/CheckPresent", method = RequestMethod.POST)
    @ApiOperation("转赠校验")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Boolean> CheckPresent(@RequestBody CheckPresentRequest request) {
        return getResult(x -> xingHeCZKService.checkPresent(x), request);
    }

    @RequestMapping(value = "/CardNewPresent", method = RequestMethod.POST)
    @ApiOperation("转赠")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<CardNewPresentResponse> CardNewPresent(@RequestBody CardNewPresentRequest request) {
        return getResult(x -> xingHeCZKService.cardNewPresent(x), request);
    }

    @RequestMapping(value = "/GetCardPresentRecord", method = RequestMethod.POST)
    @ApiOperation("查询当前卡转赠信息")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<GetCardPresentRecordResponse> GetCardPresentRecord(@RequestBody CancelCardPresentRequest request) {
        return getResult(x -> xingHeCZKService.getCardPresentRecord(x), request);
    }


    @RequestMapping(value = "/GetPresentRecordByNo", method = RequestMethod.POST)
    @ApiOperation("查询转赠信息")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<GetCardPresentRecordResponse> GetPresentRecordByNo(@RequestBody GetPresentRecordByNoRequest request) {
        return getResult(x -> xingHeCZKService.getPresentRecordByNo(x), request);
    }

    @RequestMapping(value = "/CancelCardPresent", method = RequestMethod.POST)
    @ApiOperation("取消转赠")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Boolean> CancelCardPresent(@RequestBody CancelCardPresentRequest request) {
        return getResult(x -> xingHeCZKService.cancelCardPresent(x), request);
    }


    @RequestMapping(value = "/ReceiveCard", method = RequestMethod.POST)
    @ApiOperation("领取/拒绝转赠卡")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Boolean> ReceiveCard(@RequestBody ReceivedCardRequest request) {
        return getResult(x -> xingHeCZKService.receiveCard(x), request);
    }


    //endregion


}
