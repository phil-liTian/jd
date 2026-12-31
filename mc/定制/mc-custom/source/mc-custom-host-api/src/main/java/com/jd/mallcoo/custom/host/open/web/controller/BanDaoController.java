package com.jd.mallcoo.custom.host.open.web.controller;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.dto.bandao.ConsumeDto;
import com.jd.mallcoo.custom.contract.request.bandao.ConsumeRequest;
import com.jd.mallcoo.custom.contract.request.bandao.CouponQueryRequest;
import com.jd.mallcoo.custom.contract.response.bandao.CategoryTypeResponse;
import com.jd.mallcoo.custom.contract.response.bandao.RegionContentResponse;
import com.jd.mallcoo.custom.contract.response.bandao.CouponConfigResponse;
import com.jd.mallcoo.custom.core.client.consume.dto.*;
import com.jd.mallcoo.custom.contract.request.bandao.GetPosTicketBonusRequest;
import com.jd.mallcoo.custom.contract.request.bandao.GetPosTicketBonusDetailsRequest;
import com.jd.mallcoo.custom.core.service.custom.BanDaoService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jdd.mallcoo.user.login.AuthenticationModeEnum;
import com.jdd.mallcoo.user.login.UserLoginValidate;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2025-04-25
 */
@RestController
@RequestMapping("BanDao")
@Api(tags = "半岛接口")
public class BanDaoController extends BaseController {

    @Autowired
    private BanDaoService banDaoService;


    /**
     * 获取消费
     * @return
     */
    @PostMapping(value = "/GetConsume")
    @ApiOperation("获取消费")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<ConsumeDto> getConsume(@RequestBody ConsumeRequest request) {
        return banDaoService.getConsume(request);
    }

    /**
     * visa认证
     * @param request
     * @return
     */
    @PostMapping(value = "/VisaValidate")
    @ApiOperation("visa认证")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult visaValidate(@RequestBody BaseMallIDRequest request){
        return banDaoService.visaValidate(request);
    }


    /**
     * 获取消费信息
     * @param request
     * @return
     */
    @PostMapping(value = "/GetConsumeList")
    @ApiOperation("获取消费信息")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<ConsumeCModel>  getConsumeList(@RequestBody GetConsumeListRequest request)
    {
        return banDaoService.getConsumeList(request);
    }

    /**
     * 获取拍照申请记录列表V2
     * @param request
     * @return
     */
    @PostMapping(value = "/GetPosTicketBonusV2")
    @ApiOperation("获取拍照申请记录列表V2")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<List<PosTicketBonusModel>> getPosTicketBonusV2(@RequestBody GetPosTicketBonusRequest request){
        return banDaoService.getPosTicketBonusV2(request);
    }

    /**
     * 获取拍照申请记录详情
     * @param request
     * @return
     */
    @PostMapping(value = "/GetPosTicketBonusDetails")
    @ApiOperation("获取拍照申请记录详情")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<PosTicketBonusModel> getPosTicketBonusDetails(@RequestBody GetPosTicketBonusDetailsRequest request){
        return banDaoService.getPosTicketBonusDetails(request);
    }

    /**
     *
     * @param request
     * @return
     */
    @PostMapping(value = "/GetConsumeByTradeId")
    @ApiOperation("获取消费信息")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<GetConsumeResponse> getConsumeByTradeId(@RequestBody GetConsumeByTradeIDRequest request){
        return banDaoService.getConsumeByTradeId(request);
    }

    //region 半岛券包定制
    @ApiOperation("查询分类类型")
    @RequestMapping(value = "/getCategoryTypes", method = RequestMethod.POST)
    public BizResult<List<CategoryTypeResponse>> getCategoryTypes(@RequestBody BaseMallIDRequest request) {
        return getResult(x -> banDaoService.getCategoryTypes(x), request);
    }

    @ApiOperation("查询区域内容")
    @RequestMapping(value = "/getRegionContents", method = RequestMethod.POST)
    public BizResult<List<RegionContentResponse>> getRegionContents(@RequestBody BaseMallIDRequest request) {
        return getResult(x -> banDaoService.getRegionContents(x), request);
    }

    @ApiOperation("查询券列表")
    @RequestMapping(value = "/queryCouponList", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<List<CouponConfigResponse>> queryCouponList(@RequestBody CouponQueryRequest request) {
        return banDaoService.queryCouponList(request);
    }
    //endregion
}
