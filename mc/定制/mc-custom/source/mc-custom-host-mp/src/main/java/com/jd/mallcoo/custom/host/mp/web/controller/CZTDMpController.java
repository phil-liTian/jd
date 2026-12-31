package com.jd.mallcoo.custom.host.mp.web.controller;

import com.jd.mallcoo.custom.host.mp.web.core.PermissionList;
import com.jd.mallcoo.custom.mp.contract.base.BaseIdRequest;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.request.cztd.GetMerchantPositionRequest;
import com.jd.mallcoo.custom.mp.contract.request.cztd.SaveMerchantMapConfigRequest;
import com.jd.mallcoo.custom.mp.contract.request.cztd.SaveMerchantPositionDetailRequest;
import com.jd.mallcoo.custom.mp.contract.request.dlsdgc.ChangeGiftActivityRequest;
import com.jd.mallcoo.custom.mp.contract.response.cztd.GetMerchantMapConfigResponse;
import com.jd.mallcoo.custom.mp.contract.response.cztd.GetMerchantPositionResponse;
import com.jd.mallcoo.custom.mpcore.service.custom.cztd.MerchantPositionService;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestMethod;
import org.springframework.web.bind.annotation.RestController;

import javax.validation.Valid;


@RestController
@RequestMapping("/CZTD")
@Api(tags = "创智天地相关定制后台接口")
public class CZTDMpController extends BaseController{

    @Autowired
    private MerchantPositionService merchantPositionService;

    @ApiOperation("查看地图配置")
    @RequestMapping(value = "/GetMerchantMapConfig", method = RequestMethod.POST)
//    @CheckPermission(PermissionList.CZTD_MerchantMapConfig)
    public BizResult<GetMerchantMapConfigResponse> getMerchantMapConfig(@RequestBody BaseMallIDRequest request){
        return getResult(x -> merchantPositionService.getMerchantMapConfig(x), request);
    }

    @ApiOperation("保存地图配置")
    @RequestMapping(value = "/SaveMerchantMapConfig", method = RequestMethod.POST)
//    @CheckPermission(PermissionList.CZTD_MerchantMapConfig)
    public BizResult<GetMerchantMapConfigResponse> saveMerchantMapConfig(@RequestBody SaveMerchantMapConfigRequest request){
        return getResult(x -> merchantPositionService.saveMerchantMapConfig(x), request);
    }


    @ApiOperation("查询商户配置")
    @RequestMapping(value = "/GetMerchantPositionList", method = RequestMethod.POST)
//    @CheckPermission(PermissionList.CZTD_MerchantPositionConfig)
    public BizResult<Pager<GetMerchantPositionResponse>> getMerchantPositionList(@RequestBody GetMerchantPositionRequest request){
        return merchantPositionService.getMerchantPositionList(request);
    }

    @ApiOperation("查询商户配置详情")
    @RequestMapping(value = "/GetMerchantPositionDetail", method = RequestMethod.POST)
//    @CheckPermission(PermissionList.CZTD_MerchantPositionConfig)
    public BizResult<GetMerchantPositionResponse> getMerchantPositionDetail(@RequestBody BaseIdRequest request){
        return merchantPositionService.getMerchantPositionDetail(request);
    }

    @ApiOperation("修改商户配置状态")
    @RequestMapping(value = "/ChangeMerchantPositionStatus", method = RequestMethod.POST)
//    @CheckPermission(PermissionList.CZTD_MerchantPositionConfig)
    public BizResult<Boolean> changeMerchantPositionStatus(@RequestBody @Valid ChangeGiftActivityRequest request){
        return merchantPositionService.changeMerchantPositionStatus(request);
    }

    @ApiOperation("保存商户配置")
    @RequestMapping(value = "/SaveMerchantPositionDetail", method = RequestMethod.POST)
//    @CheckPermission(PermissionList.CZTD_MerchantPositionConfig)
    public BizResult<Boolean> saveMerchantPositionDetail(@RequestBody SaveMerchantPositionDetailRequest request){
        return merchantPositionService.saveMerchantPositionDetail(request);
    }




}
