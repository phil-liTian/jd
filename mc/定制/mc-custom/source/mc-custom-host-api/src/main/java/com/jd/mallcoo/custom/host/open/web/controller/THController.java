package com.jd.mallcoo.custom.host.open.web.controller;

import com.jd.mallcoo.contract.Pager;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.base.IdRequest;
import com.jd.mallcoo.custom.contract.dto.tianhuan.*;
import com.jd.mallcoo.custom.contract.dto.tianhuan.greenactive.koujianjifenRequest;
import com.jd.mallcoo.custom.contract.dto.tianhuan.nationalCoupon.BannerDto;
import com.jd.mallcoo.custom.contract.dto.tianhuan.nationalCoupon.BaseNationalActivityDto;
import com.jd.mallcoo.custom.contract.dto.tianhuan.nationalCoupon.NationalActivityDto;
import com.jd.mallcoo.custom.contract.dto.tianhuan.nationalCoupon.NationalCategoryDto;
import com.jd.mallcoo.custom.contract.dto.tianhuan.xingdong.XingdongActivityDto;
import com.jd.mallcoo.custom.contract.dto.tianhuan.xingdong.XingdongRightsCategoryDto;
import com.jd.mallcoo.custom.contract.dto.tianhuan.xingdong.XingdongRightsDto;
import com.jd.mallcoo.custom.contract.request.th.nationalCoupon.*;
import com.jd.mallcoo.custom.contract.request.th.xingdong.CategoryListByActivityAndLevelRequest;
import com.jd.mallcoo.custom.contract.request.th.xingdong.ReceiveXingdongCouponRequest;
import com.jd.mallcoo.custom.contract.request.th.xingdong.RightsByCategoryRequest;
import com.jd.mallcoo.custom.core.client.user.UserBaseResponse;
import com.jd.mallcoo.custom.core.client.user.dto.BonusPostModel;
import com.jd.mallcoo.custom.core.service.custom.THGreenActiveService;
import com.jd.mallcoo.custom.core.service.custom.THService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jdd.mallcoo.user.login.AuthenticationModeEnum;
import com.jdd.mallcoo.user.login.UserLoginValidate;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import java.util.List;
import java.util.Map;

@RestController
@Api(tags = "天环")
@RequestMapping("TH")
public class THController extends BaseController {
    @Autowired
    private THService thService;
    @Autowired
    private THGreenActiveService thGreenActiveService;

    @RequestMapping(value = "/cardBackGround", method = RequestMethod.POST)
    @ApiOperation("卡等级背景图")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<CardBackGroundResponse> cardBackGround(@RequestBody BaseUserIdRequest request) {
        return getResult(x -> thService.cardBackGround(x), request);
    }

    @RequestMapping(value = "/preferentialList", method = RequestMethod.POST)
    @ApiOperation("优惠列表")
    public BizResult<List<Preferential>> preferentialList(@RequestBody BaseUserIdRequest request) {
        return getResult(x -> thService.preferentialList(x), request);
    }

    @RequestMapping(value = "/giftType", method = RequestMethod.POST)
    @ApiOperation("礼品分类")
    public BizResult<List<GiftTypeResponse>> giftType(@RequestBody BaseMallIDRequest request) {
        return getResult(x -> thService.giftType(x), request);
    }


    @RequestMapping(value = "/giftList", method = RequestMethod.POST)
    @ApiOperation("礼品")
    public BizResult<List<GiftListResponse>> giftList(@RequestBody IdRequest request) {
        return getResult(x -> thService.giftList(x), request);
    }


    //region 绿色能量值活动
    @PostMapping(value = "/getGreenActive")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<THGreenActiveDto> getGreenActive(@RequestBody BaseUserIdRequest request) {
        return getResult(x -> thGreenActiveService.getGreenActive(x), request);
    }
    @PostMapping(value = "/checkPoint")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<checkPointResponse> checkPoint(@RequestBody CheckPointRequest request) {
        return getResult(x -> thGreenActiveService.checkPoint(x), request);
    }
    @PostMapping(value = "/greenActiveReward")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Pager<GreenActiveRewardResponse>> GreenActiveReward(@RequestBody GreenActiveRewardRequest request) {
        return getResult(x -> thGreenActiveService.GreenActiveReward(x), request);
    }

    @PostMapping(value = "/clickCarbonated")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Boolean> clickCarbonated(@RequestBody IdRequest request) {
        return getResult(x -> thGreenActiveService.clickCarbonated(x), request);
    }

    @PostMapping(value = "/clickAllCarbonated")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Boolean> clickAllCarbonated(@RequestBody IdRequest request) {
        return getResult(x -> thGreenActiveService.clickAllCarbonated(x), request);
    }

    @PostMapping(value = "/koujianjifen")
    public BizResult<UserBaseResponse<BonusPostModel>> koujianjifen(@RequestBody koujianjifenRequest request) {
        return getResult(x -> thGreenActiveService.koujianjifen(x), request);
    }



    //endregion

    //region 全民惠

    /**
     * 获取Ticket
     * @param request 查询
     * @return 返回ticket明细
     * @throws Exception 异常
     */
    @ApiOperation("获取Ticket")
    @PostMapping(value = "/NationalCoupon/GetTicket")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Map<String, String>> getTicket(@RequestBody TicketRequest request) throws Exception {
        return thService.getTicket(request);
    }

    /**
     * 生成 RSA 公钥和私钥
     * <p>
     * 生成一对新的 RSA 2048 位密钥对，返回 16 进制字符串格式的 public_key、private_key，
     * 可直接配置到 NationalCoupon 相关配置中用于签名/验签。
     *
     * @return 包含 public_key、private_key 的键值对
     * @throws Exception 生成异常
     */
    @ApiOperation("生成 RSA 公钥和私钥")
    @PostMapping(value = "/NationalCoupon/GenerateKeyPair")
    public BizResult<Map<String, String>> generateKeyPair() throws Exception {
        return thService.generateKeyPair();
    }


    @ApiOperation("获取分类详情")
    @PostMapping(value = "/NationalCoupon/GetCategory")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<NationalCategoryDto>  getCategory(@RequestBody IdRequest request)
    {
        return thService.getCategory(request);
    }
    /**
     * 获取活动列表
     * @param request  获取活动列表参数
     * @return 获取活动列表结构
     */
    @ApiOperation("获取活动列表")
    @PostMapping(value = "/NationalCoupon/GetActivityList")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ON_DEMAND)
    public BizResult<List<BaseNationalActivityDto>> getActivityList(@RequestBody ActivityListRequest request){
        return thService.getActivityList(request);
    }
    /**
     * 获取活动详情
     * @param request 获取活动详情入参
     * @return 获取活动详情结果
     */
    @ApiOperation("获取活动详情")
    @PostMapping(value = "/NationalCoupon/GetActivity")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ON_DEMAND)
    public BizResult<NationalActivityDto> getActivity(@RequestBody ActivityRequest request){
        return thService.getActivity(request);
    }

    /**
     * 获取轮播图
     * @param request 获取轮播图入参
     * @return 获取轮播图结果
     */
    @ApiOperation("获取轮播图")
    @PostMapping(value = "/NationalCoupon/GetBanner")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ON_DEMAND)
    public BizResult<List<BannerDto>>  getBanner(@RequestBody BannerRequest request){
        return thService.getBanner(request);
    }

    /**
     * 领取券
     * @param request 领取券入参
     * @return 领取券结果
     * @throws Exception 领取券异常
     */
    @ApiOperation("领取券")
    @PostMapping(value = "/NationalCoupon/ReceiveCoupon")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<String> receiveCoupon(@RequestBody ReceiveCouponRequest request) {
        return thService.receiveCoupon(request);
    }
    //endregion

    //region 型动计划

    /**
     * 获取型动计划的活动
     * @param request
     * @return
     */
    @ApiOperation("型动计划-获取型动计划的活动")
    @PostMapping(value = "/Xingdong/GetActivity")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<XingdongActivityDto> getXingdongActivity(@RequestBody IdRequest request) {
        return thService.getXingdongActivity(request);
    }
    
    /**
     * 根据活动ID和等级ID获取分类列表
     * @param request 包含活动ID和等级ID的请求对象
     * @return 分类列表
     */
    @ApiOperation("型动计划-根据活动ID和等级ID获取分类列表")
    @PostMapping(value = "/Xingdong/GetCategoryListByActivityAndLevel")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ON_DEMAND)
    public BizResult<List<XingdongRightsCategoryDto>> getCategoryListByActivityAndLevel(@RequestBody CategoryListByActivityAndLevelRequest request) {
        return thService.getCategoryListByActivityAndLevel(request);
    }

    /**
     * 根据分类ID获取权益信息
     * @param request 包含分类ID的请求
     * @return 权益信息列表和总数
     */
    @ApiOperation("型动计划-根据分类ID获取权益信息")
    @PostMapping(value = "/Xingdong/GetRightsByCategory")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ON_DEMAND)
    public BizResult<com.jd.mallcoo.custom.contract.base.Pager<XingdongRightsDto>> getRightsByCategoryId(@RequestBody RightsByCategoryRequest request) {
        return thService.getRightsByCategoryId(request);
    }


    /**
     * 领取券
     * @param request 领取券入参
     * @return 领取券结果
     * @throws Exception 领取券异常
     */
    @ApiOperation("型动计划-领取券")
    @PostMapping(value = "/Xingdong/ReceiveCoupon")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<String> receiveXingdongCoupon(@RequestBody ReceiveXingdongCouponRequest request) throws Exception {
        return thService.receiveXingdongCoupon(request);
    }

    /**
     * 获取权益详情
     * @param request 包含权益ID的请求
     * @return 权益详情
     */
    @ApiOperation("型动计划-获取权益详情")
    @PostMapping(value = "/Xingdong/GetRightsDetail")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ON_DEMAND)
    public BizResult<XingdongRightsDto> getRightsDetail(@RequestBody IdRequest request) {
        return thService.getRightsDetail(request);
    }
    //endregion
}
