package com.jd.mallcoo.custom.host.open.web.controller;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.base.BasePageRequest;
import com.jd.mallcoo.custom.contract.base.IdRequest;
import com.jd.mallcoo.custom.contract.base.Pager;
import com.jd.mallcoo.custom.contract.dto.yubei.*;
import com.jd.mallcoo.custom.contract.request.yubei.PunchInRecordRequest;
import com.jd.mallcoo.custom.contract.request.yubei.punchInRequest;
import com.jd.mallcoo.custom.core.service.custom.YuBeiService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jdd.mallcoo.user.login.AuthenticationModeEnum;
import com.jdd.mallcoo.user.login.LoginUtil;
import com.jdd.mallcoo.user.login.UserLoginValidate;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * @author liuxiaoqing45
 * @date 2022-05-31
 */
@RestController
@Api(tags = "渝北吾悦")
@RequestMapping("YuBei/")
public class YuBeiController extends BaseController {

    @Autowired
    private YuBeiService yuBeiService;
    //region 打卡活动

    /**
     * 获取活动详情
     * @param request
     * @return
     */
    @PostMapping(value = "GetPunchInActivity")
    @ApiOperation("获取活动详情")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<PunchInActivityDto> getPunchInActivity(@RequestBody IdRequest request)
    {
        return yuBeiService.getPunchInActivity(request);
    }

    /**
     * 分页获取活动数据
     * @param request
     * @return
     */
    @PostMapping(value = "GetPunchInActivityList")
    @ApiOperation("分页获取活动数据")
    public BizResult<Pager<BasePunchInActivityDto>> getPunchInActivityList(@RequestBody BasePageRequest request)
    {
        return yuBeiService. getPunchInActivityList(request);
    }

    /**
     * 打卡
     * @param request
     * @return
     */
    @PostMapping(value = "PunchIn")
    @ApiOperation("打卡")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public  BizResult  punchIn(@RequestBody punchInRequest request)
    {
        return yuBeiService.punchIn(request);
    }

    /**
     * 分页获取打卡记录
     * @param request
     * @return
     */
    @PostMapping(value = "GetPunchInRecordList")
    @ApiOperation("分页获取打卡记录")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ON_DEMAND)
    public ResultVO getPunchInRecordList(@RequestBody PunchInRecordRequest request)
    {
        if(request.isMyPunchIn()&& LoginUtil.getUserId()<=0){
            return new ResultVO(320, "用户token错误或已过期");
        }
        return new ResultVO<>(yuBeiService.getPunchInRecordList(request));
    }
    //endregion


    //region 潮物交易
    /**
     * 获取潮物详情
     * @param request
     * @return
     */
    @PostMapping(value = "GetBestTradingDetail")
    @ApiOperation("获取潮物详情")
    public BizResult<WYBestTradingDetailResponse> getBestTraingDetail(@RequestBody IdRequest request)
    {
        return yuBeiService.getBestTradingDetail(request);
    }

    /**
     * 分页获取潮物数据
     * @param request
     * @return
     */
    @PostMapping(value = "GetBestTradingList")
    @ApiOperation("分页获取潮物数据")
    public BizResult<Pager<WYBestTradingListResponse>> getBestTradingList(@RequestBody BasePageRequest request)
    {
        return yuBeiService.getBestTradingList(request);
    }
    /**
     * 预约到店
     * @param request
     * @return
     */
    @PostMapping(value = "SubscribeApply")
    @ApiOperation("潮物交易预约")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult subscribeApply(@RequestBody WYBestTradingRequest request)
    {
        return yuBeiService.subscribeApply(request);
    }
    //endregion 潮物交易

    //region 抽签
    /**
     * 分页获取抽签商品
     * @param request
     * @return
     */
    @PostMapping(value = "GetDrawLotsList")
    @ApiOperation("分页获取抽签商品")
    public BizResult<Pager<WYDrawLotsListResponse>> getDrawLotsList(@RequestBody WYDrawLotsListRequest request)
    {
        return yuBeiService.getDrawLotsList(request);
    }
    @PostMapping(value = "GetDrawLotsTopImage")
    @ApiOperation("获取抽签列表头图")
    public BizResult<String> getDrawLotsTopImage(@RequestBody BaseMallIDRequest request)
    {
        return yuBeiService.getDrawLotsTopImage(request);
    }
    /**
     * 获取抽签商品详情
     * @param request
     * @return
     */
    @PostMapping(value = "GetDrawLotsDetail")
    @ApiOperation("获取抽签商品详情")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ON_DEMAND)
    public BizResult<WYDrawLotsDetailResponse> getDrawLotsDetail(@RequestBody WYDrawLotsDetailRequest request)
    {
        return yuBeiService.getDrawLotsDetail(request);
    }
    /**
     * 抽签申请
     * @param request
     * @return
     */
    @PostMapping(value = "ConfirmTheDraw")
    @ApiOperation("抽签申请")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<WYConfirmDrawResponse> confirmTheDraw(@RequestBody WYConfirmDrawRequest request)
    {
        return yuBeiService.confirmTheDraw(request);
    }

    /**
     * 获取当前用户参与抽奖记录
     * @param request
     * @return
     */
    @PostMapping(value = "GetDrawLotsRecord")
    @ApiOperation("获取当前用户参与抽奖记录")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Pager<WYDrawLotsRecordResponse>> getDrawLotsRecord(@RequestBody WYDrawLotsRecordRequest request)
    {
        return yuBeiService.getDrawLotsRecord(request);
    }

    /**
     * 获取申请记录详情
     * @param request
     * @return
     */
    @PostMapping(value = "GetDrawLotsRecordInfo")
    @ApiOperation("获取申请记录详情")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<WYDrawLotsRecordResponse> getDrawLotsRecordInfo(@RequestBody IdRequest request)
    {
        return yuBeiService.getDrawLotsRecordInfo(request);
    }

    //endregion 抽签
}
