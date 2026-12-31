package com.jd.mallcoo.custom.host.open.web.controller;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.base.Pager;
import com.jd.mallcoo.custom.contract.dto.henglong.BonusConfigRequest;
import com.jd.mallcoo.custom.contract.dto.henglong.BonusConfigResponse;
import com.jd.mallcoo.custom.contract.request.henglong.*;
import com.jd.mallcoo.custom.contract.response.henglong.*;
import com.jd.mallcoo.custom.core.service.custom.HengLongService;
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
 * @author liupeng
 * @date 2022/1/7, 0007 16:03
 */
@RestController
@Api(tags = "恒隆")
@RequestMapping("HL")
public class HengLongController extends BaseController {

    @Autowired
    private HengLongService hengLongService;

    @RequestMapping(value = "/GetBonusConfig", method = RequestMethod.POST)
    @ApiOperation("恒隆拍照积分规则")
    public BizResult<BonusConfigResponse> getBonusConfig(
            @RequestBody BonusConfigRequest request) {
        return getResult(x->hengLongService.getBonusConfig(x), request);
    }

    @RequestMapping(value = "/GetShopList", method = RequestMethod.POST)
    @ApiOperation("恒隆商户列表")
    public BizResult<Pager<GetShopListResponse>> getShopList(
            @RequestBody GetShopListRequest request) {
        return getResult(x->hengLongService.getShopList(x, false), request);
    }

    @RequestMapping(value = "/GetShopListV2", method = RequestMethod.POST)
    @ApiOperation("恒隆商户列表")
    public BizResult<Pager<GetShopListResponse>> getShopListV2(
            @RequestBody GetShopListRequest request) {
        return getResult(x->hengLongService.getShopList(x, true), request);
    }


    @RequestMapping(value = "/GetShopDetail", method = RequestMethod.POST)
    @ApiOperation("恒隆商户详情")
    public BizResult<GetShopDetailResponse> getShopDetail(
            @RequestBody GetShopDetailRequest request) {
        return getResult(x->hengLongService.getShopDetail(x), request);
    }


    @RequestMapping(value = "/GetSearchConfig", method = RequestMethod.POST)
    @ApiOperation("恒隆搜索项")
    public BizResult<List<GetSearchConfigResponse>> getSearchConfig(
            @RequestBody BaseMallIDRequest request) {
        return getResult(x->hengLongService.getSearchConfig(x), request);
    }


    @RequestMapping(value = "/GetShopByCVRID", method = RequestMethod.POST)
    @ApiOperation("恒隆查询券核销商户")
    public BizResult<List<GetShopByRuleNoModel.GetCouponShopModel>> getShopByCVRID(
            @RequestBody GetShopByRuleNoRequest request) {
        return getResult(x->hengLongService.getShopByCVRID(x), request);
    }


    @RequestMapping(value = "/GetShopByCVRIDV2", method = RequestMethod.POST)
    @ApiOperation("恒隆查询券核销商户")
    public BizResult<List<GetShopByRuleNoModel>> getShopByCVRIDV2(
            @RequestBody GetShopByRuleNoRequest request) {
        return getResult(x->hengLongService.getShopByCVRIDV2(x), request);
    }


    @RequestMapping(value = "/GetRewardList", method = RequestMethod.POST)
    @ApiOperation("查询奖赏")
    public BizResult<GetRewardItemResponse> getRewardList(
            @RequestBody GetRewardListByTypeRequest request) {
        return getResult(x->hengLongService.getRewardList(x), request);
    }



    @RequestMapping(value = "/GetMyCouponCount", method = RequestMethod.POST)
    @ApiOperation("查询用户可用券")
    public BizResult<Integer> getMyCouponCount(
            @RequestBody GetMyCouponCountRequest request) {
        return getResult(x->hengLongService.getMyCouponCount(x), request);
    }

    //region Home Mall
    @ApiOperation("恒隆商场列表")
    @RequestMapping(value = "/GetMallList", method = RequestMethod.POST)
    public BizResult<List<GetHLHomeMallRes.HengLongGroup>> GetMallList(
            @RequestBody BaseMallIDRequest request) {
        return getResult(x->hengLongService.GetMallList(x), request);
    }

    @ApiOperation("申请会籍变更")
    @RequestMapping(value = "/ApplyMembershipChange", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<String> ApplyMembershipChange(
            @RequestBody ApplyMembershipChangeRequest request) {
        return hengLongService.applyMembershipChange(request);
    }

    @ApiOperation("查询会籍变更记录列表")
    @RequestMapping(value = "/GetMembershipChangeHistory", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<List<MembershipChangeHistoryDto>> GetMembershipChangeHistory(
            @RequestBody GetMembershipChangeHistoryRequest request) {
        return hengLongService.getMembershipChangeHistory(request);
    }

    @ApiOperation("查询会籍变更信息")
    @RequestMapping(value = "/GetMembershipChangeInfo", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<MembershipChangeInfoDto> GetMembershipChangeInfo(
            @RequestBody GetMembershipChangeInfoRequest request) {
        return hengLongService.getMembershipChangeInfo(request);
    }

    @ApiOperation("分页查询优惠券列表")
    @RequestMapping(value = "/GetCoupons", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<List<GetCouponsResponse.CouponItem>> GetCoupons(
            @RequestBody GetCouponsRequest request) {
        return hengLongService.getCoupons(request);
    }

    @ApiOperation("券核销")
    @RequestMapping(value = "/RedeemCoupon", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Boolean> RedeemCoupon(
            @RequestBody RedeemCouponRequest request) {
        return hengLongService.redeemCoupon(request);
    }



    //endregion

}
