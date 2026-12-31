package com.jd.mallcoo.host.service.controller.v1;

import com.jd.mallcoo.service.contract.APIResponse;
import com.jd.mallcoo.service.contract.OpenAPIResponse;
import com.jd.mallcoo.service.contract.dto.v1.openapi.model.*;

import com.jd.mallcoo.service.contract.dto.v1.openapi.param.GetPutInCouponRuleManageParam;
import com.jd.mallcoo.service.contract.dto.v1.openapi.param.GetMultiCouponParam;
import com.jd.mallcoo.service.contract.dto.v1.openapi.param.GetMultiCouponASParam;
import com.jd.mallcoo.service.contract.dto.v1.openapi.param.UseCouponParam;
import com.jd.mallcoo.service.contract.dto.v1.openapi.param.CancelUseParam;
import com.jd.mallcoo.service.contract.dto.v1.openapi.param.GetCouponByUserAndShopParam;
import com.jd.mallcoo.service.contract.dto.v1.openapi.param.GetCouponByUseStateParam;
import com.jd.mallcoo.service.contract.dto.v1.openapi.param.ThirdVCodeBatchAddParam;
import com.jd.mallcoo.service.contract.dto.v1.openapi.param.GetBatchUseStateByVCodeParam;
import com.jd.mallcoo.service.contract.dto.v1.openapi.param.GetCouponByVCodeParam;
import com.jd.mallcoo.service.contract.dto.v1.openapi.param.CancelByBusinessIDParam;
import com.jd.mallcoo.service.contract.dto.v1.openapi.param.CouponPageByUIDParam;
import com.jd.mallcoo.service.contract.dto.v1.openapi.param.CouponByIDOrVCodeParam;
import com.jd.mallcoo.service.contract.dto.v1.openapi.param.GetAllPutByRuleParam;
import com.jd.mallcoo.service.contract.dto.v1.openapi.param.GetAllPutByPageParam;

import com.jd.mallcoo.service.core.service.openapi.OpenVCodeService;
import com.jd.mallcoo.service.core.service.openapi.OpenUseService;
import com.jd.mallcoo.service.core.service.openapi.OpenPutInService;
import com.jd.mallcoo.service.core.service.openapi.OpenSendService;
//import com.jd.mallcoo.service.core.service.openapi.CustomOpenSendService;
import com.jd.mallcoo.service.core.service.openapi.OpenInfoService;

import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import java.util.List;

/**
 * 开放平台专用接口控制器
 */
@RestController
@RequestMapping("Coupon/OpenAPI/v1")
@Api(tags = "开放平台专用接口控制器")
public class OpenAPIController {

    // 服务注入

    /**
     * 开放平台券码相关service
     */
    @Autowired
    private OpenVCodeService openVCodeService;

    /**
     * 开放平台券核销service
     */
    @Autowired
    private OpenUseService openUseService;

    /**
     * 开放平台券投放相关service
     */
    @Autowired
    private OpenPutInService openPutInService;

    /**
     * 开放平台券发放service
     */
    @Autowired
    private OpenSendService openSendService;

    /**
     * 定制开放平台发券service
     */
    /*@Autowired
    private CustomOpenSendService customOpenSendService;*/

    /**
     * 开放平台查询信息service
     */
    @Autowired
    private OpenInfoService openInfoService;

    /**
     * 每批次查询券码状态最大数量
     */
    @Value("${couponcenter.getBatchUseStateByVCodeMaxCount:100}")
    private int getBatchUseStateByVCodeMaxCount;

    /**
     * 根据UID分页查询最大数量
     */
    @Value("${couponcenter.couponMaxPageSize:100}")
    private int couponMaxPageSize;

    // 获取券模板与对应投放库存信息接口【第三方平台专用】
    /**
     * 获取券模板与对应投放库存信息接口【第三方平台专用】
     * @param param 接口入参
     * @return APIResponse<List<GetPutInCouponRuleManageModel>>
     */
    @PostMapping("GetPutInCouponRuleManage")
    @ApiOperation(value = "获取券模板与对应投放库存信息接口【第三方平台专用】")
    public APIResponse<List<GetPutInCouponRuleManageModel>> getPutInCouponRuleManageOP(@RequestBody GetPutInCouponRuleManageParam param) throws Exception {
        return openPutInService.getPutInCouponRuleManage(param);
    }

    // 多券领取接口【第三方平台专用】
    /**
     * 多券领取接口【第三方平台专用】
     * @param param 请求参数
     * @return APIResponse<List<GetCouponModel>>
     */
    @PostMapping("GetMultiCoupon")
    @ApiOperation(value = "多券领取接口【第三方平台专用】")
    public APIResponse<List<GetCouponModel>> getMultiCoupon(@RequestBody GetMultiCouponParam param) throws Exception {
        return openSendService.getMultiCoupon(param);
    }

    // 多券领取接口 - 入参支持全部成功或失败【定制接口】
    /**
     * 多券领取接口 - 入参支持全部成功或失败【定制接口】
     * @param param 请求参数
     * @return APIResponse<List<GetCouponModel>>
     */
    /*@PostMapping("GetMultiCouponAS")
    @ApiOperation(value = "多券领取接口 - 入参支持全部成功或失败【定制接口】")
    public APIResponse<List<GetCouponModel>> getMultiCouponAS(@RequestBody GetMultiCouponASParam param) {
        return customOpenSendService.getMultiCouponAS(param);
    }*/

    // 券核销接口【第三方平台专用】（支持停车券）
    /**
     * 券核销接口【第三方平台专用】（支持停车券）
     * @param param 请求参数
     * @return APIResponse<UseCouponModel>
     */
    @PostMapping("UseCoupon")
    @ApiOperation(value = "券核销接口【第三方平台专用】（支持停车券）")
    public APIResponse<UseCouponModel> useCoupon(@RequestBody UseCouponParam param) throws Exception {
        return openUseService.useCoupon(param, true);
    }

    // 券核销接口【第三方平台专用】（不支持停车券）
    /**
     * 券核销接口【第三方平台专用】（不支持停车券）
     * @param param 请求参数
     * @return APIResponse<UseCouponModel>
     */
    @PostMapping("UseCoupon/CanNotUsePark")
    @ApiOperation(value = "券核销接口【第三方平台专用】（不支持停车券）")
    public APIResponse<UseCouponModel> useCouponCanNotUsePark(@RequestBody UseCouponParam param) throws Exception {
        return openUseService.useCoupon(param, false);
    }

    // 核销撤销接口【第三方平台专用】
    /**
     * 核销撤销接口【第三方平台专用】
     * @param param 请求参数
     * @return APIResponse<CancelUseModel>
     */
    @PostMapping("CancelUse")
    @ApiOperation(value = "核销撤销接口【第三方平台专用】")
    public APIResponse<com.jd.mallcoo.service.contract.dto.v1.openapi.model.CancelUseModel> cancelUse(@RequestBody CancelUseParam param) throws Exception {
        return openUseService.cancelUse(param);
    }

    // 获取当前用户在特定商户下可以核销的券列表接口【第三方平台专用】
    /**
     * 获取当前用户在特定商户下可以核销的券列表接口【第三方平台专用】
     * @param param 请求参数
     * @return OpenAPIResponse<GetCouponByUserAndShopModel>
     */
    @PostMapping("GetCouponByUserAndShop")
    @ApiOperation(value = "获取当前用户在特定商户下可以核销的券列表接口【第三方平台专用】")
    public OpenAPIResponse<GetCouponByUserAndShopModel> getCouponByUserAndShop(@RequestBody GetCouponByUserAndShopParam param) {
        // 服务方法为异步，控制器按规则返回同步结果
        return openInfoService.getCouponByUserAndShop(param);
    }

    // 获取当前用户在特定商户下指定使用状态的券列表接口【第三方平台专用】
    /**
     * 获取当前用户在特定商户下指定使用状态的券列表接口【第三方平台专用】
     * @param param 请求参数
     * @return OpenAPIResponse<GetCouponByUseStateModel>
     */
    @PostMapping("GetCouponByUseState")
    @ApiOperation(value = "获取当前用户在特定商户下指定使用状态的券列表接口【第三方平台专用】")
    public OpenAPIResponse<GetCouponByUseStateModel> getCouponByUseState(@RequestBody GetCouponByUseStateParam param) {
        return openInfoService.getCouponByUseState(param, null);
    }

    // 获取当前用户在指定使用状态并且指定一批商场下的券列表接口【第三方平台专用】
    /**
     * 获取当前用户在指定使用状态并且指定一批商场下的券列表接口【第三方平台专用】
     * @param param 请求参数
     * @return OpenAPIResponse<GetCouponByUseStateModel>
     */
    @PostMapping("GetCouponByUseStateAndMalls")
    @ApiOperation(value = "获取当前用户在指定使用状态并且指定一批商场下的券列表接口【第三方平台专用】")
    public OpenAPIResponse<GetCouponByUseStateModel> getCouponByUseStateAndMalls(@RequestBody GetCouponByUseStateParam param) {
        return openInfoService.getCouponByUseStateAndMalls(param);
    }

    // 上传第三方券码【第三方平台专用】
    /**
     * 上传第三方券码【第三方平台专用】
     * @param request 接口入参
     * @return OpenAPIResponse<ThirdVCodeBatchAddModel>
     */
    @PostMapping("ThirdVCode/BatchAdd")
    @ApiOperation(value = "上传第三方券码【第三方平台专用】")
    public OpenAPIResponse<ThirdVCodeBatchAddModel> thirdVCodeBatchAdd(@RequestBody ThirdVCodeBatchAddParam request) throws Exception {
        return openVCodeService.thirdVCodeBatchAdd(request);
    }

    // 根据券码批量查询券状态【第三方平台专用】
    /**
     * 根据券码批量查询券状态【第三方平台专用】
     * @param request 接口入参
     * @return OpenAPIResponse<List<GetBatchUseStateByVCodeModel>>
     */
    @PostMapping("GetBatchUseState/ByVCode")
    @ApiOperation(value = "根据券码批量查询券状态【第三方平台专用】")
    public OpenAPIResponse<List<GetBatchUseStateByVCodeModel>> getBatchUseStateByVCode(@RequestBody GetBatchUseStateByVCodeParam request) {
        return openVCodeService.getBatchUseStateByVCode(request, getBatchUseStateByVCodeMaxCount);
    }

    // 通过券码获取券信息接口（核销检查）【第三方平台专用】（支持停车券）
    /**
     * 通过券码获取券信息接口（核销检查）【第三方平台专用】（支持停车券）
     * @param param 请求参数
     * @return OpenAPIResponse<GetCouponByVCodeModel>
     */
    @PostMapping("GetCouponByVCode")
    @ApiOperation(value = "通过券码获取券信息接口（核销检查）【第三方平台专用】（支持停车券）")
    public OpenAPIResponse<GetCouponByVCodeModel> getCouponByVCode(@RequestBody GetCouponByVCodeParam param) {
        return openUseService.getCouponByVCode(param, true);
    }

    // 通过券码获取券信息接口（核销检查）【第三方平台专用】（不支持停车券）
    /**
     * 通过券码获取券信息接口（核销检查）【第三方平台专用】（不支持停车券）
     * @param param 请求参数
     * @return OpenAPIResponse<GetCouponByVCodeModel>
     */
    @PostMapping("GetCouponByVCode/CanNotUsePark")
    @ApiOperation(value = "通过券码获取券信息接口（核销检查）【第三方平台专用】（不支持停车券）")
    public OpenAPIResponse<GetCouponByVCodeModel> getCouponByVCodeCanNotUsePark(@RequestBody GetCouponByVCodeParam param) {
        return openUseService.getCouponByVCode(param, false);
    }

    // 券领取撤销（券作废）【第三方平台专用】
    /**
     * 券领取撤销（券作废）【第三方平台专用】
     * @param request 请求参数
     * @return OpenAPIResponse<List<CancelByBusinessIDModel>>
     */
    @PostMapping("CancelByBusinessID")
    @ApiOperation(value = "券领取撤销（券作废）【第三方平台专用】")
    public OpenAPIResponse<List<CancelByBusinessIDModel>> cancelByBusinessID(@RequestBody CancelByBusinessIDParam request) {
        return openUseService.cancelByBusinessID(request);
    }

    // 根据UID查询该用户所有指定的券（分页）【第三方平台专用】
    /**
     * 根据UID查询该用户所有指定的券（分页）【第三方平台专用】
     * @param request 请求参数
     * @return OpenAPIResponse<CouponPageByUIDModel>
     */
    @PostMapping("CouponPageByUID")
    @ApiOperation(value = "根据UID查询该用户所有指定的券（分页）【第三方平台专用】")
    public OpenAPIResponse<CouponPageByUIDModel> couponPageByUID(@RequestBody CouponPageByUIDParam request) {
        return openInfoService.couponPageByUID(request, couponMaxPageSize);
    }

    // 根据CouponID或VCode获取指定券的明细【第三方平台专用】
    /**
     * 根据CouponID或VCode获取指定券的明细【第三方平台专用】
     * @param request 请求参数
     * @return OpenAPIResponse<CouponByIDOrVCodeModel>
     */
    @PostMapping("CouponByIDOrVCode")
    @ApiOperation(value = "根据CouponID或VCode获取指定券的明细【第三方平台专用】")
    public OpenAPIResponse<CouponByIDOrVCodeModel> couponByIDOrVCode(@RequestBody CouponByIDOrVCodeParam request) {
        return openInfoService.couponByIDOrVCode(request);
    }

    // 券 冻结/解冻接口【第三方平台专用】
    /**
     * 券 冻结/解冻接口【第三方平台专用】
     * @param request 请求参数
     * @return OpenAPIResponse<FreezeAndThawModel>
     */
    @PostMapping("FreezeAndThaw")
    @ApiOperation(value = "券 冻结/解冻接口【第三方平台专用】")
    public OpenAPIResponse<FreezeAndThawModel> freezeAndThaw(@RequestBody com.jd.mallcoo.service.contract.dto.v1.openapi.param.FreezeAndThawParam request) {
        return openUseService.freezeAndThaw(request);
    }
}