package com.jd.mallcoo.custom.host.mp.web.controller;

import com.jd.mallcoo.custom.common.annotations.IgnoreResponseBodyAdvice;
import com.jd.mallcoo.custom.host.mp.web.core.PermissionList;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.request.cydyc.*;
import com.jd.mallcoo.custom.mp.contract.response.cydyc.ShopRentalApplyResponse;
import com.jd.mallcoo.custom.mp.contract.response.cydyc.ShopRentalConfigResponse;
import com.jd.mallcoo.custom.mp.contract.response.cydyc.ShopRentalContentResponse;
import com.jd.mallcoo.custom.mpcore.service.custom.CYDYCService;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.http.ResponseEntity;
import org.springframework.web.bind.annotation.*;

import java.util.List;

@RestController
@RequestMapping("/CYDYC")
@Api(tags = "朝阳大悦城相关定制后台接口")
public class CYDYCMpController extends BaseController{

    @Autowired
    private CYDYCService cydycService;

    @ApiOperation("查询店铺租赁配置")
    @RequestMapping(value = "/GetRentalGlobalConfig", method = RequestMethod.POST)
    @CheckPermission(PermissionList.CYDYC_MP_ShopRental_CONFIG)
    public BizResult<ShopRentalConfigResponse> getRentalGlobalConfig(@RequestBody BaseMallIDRequest request){
        return cydycService.getRentalGlobalConfig(request);
    }

    @ApiOperation("保存租赁配置")
    @RequestMapping(value = "/SaveRentalConfig", method = RequestMethod.POST)
    @CheckPermission(PermissionList.CYDYC_MP_ShopRental_CONFIG)
    public BizResult<ShopRentalConfigResponse> saveRentalConfig(@RequestBody ShopRentalGlobalConfigRequest request){
        return cydycService.saveRentalConfig(request);
    }


    @ApiOperation("查询店铺租赁配置")
    @RequestMapping(value = "/GetRentalConfigList", method = RequestMethod.POST)
    @CheckPermission(PermissionList.CYDYC_MP_ShopRental_CONFIG)
    public BizResult<List<ShopRentalConfigResponse>> getShopRentalConfigList(@RequestBody BaseMallIDRequest request){
        return cydycService.getShopRentalConfig(request);
    }

    @ApiOperation("查询租赁申请")
    @RequestMapping(value = "/GetRentalApplyList", method = RequestMethod.POST)
    @CheckPermission(PermissionList.CYDYC_MP_ShopRental_CONFIG)
    public BizResult<Pager<ShopRentalApplyResponse>> getRentalApplyList(@RequestBody ShopRentalApplyRequest request){
        return cydycService.getRentalApplyList(request);
    }

    @ApiOperation("导出租赁申请列表")
    @GetMapping("/ExportRentalApplyList")
    @IgnoreResponseBodyAdvice
    @CheckPermission(PermissionList.CYDYC_MP_ShopRental_CONFIG)
    public ResponseEntity<byte[]> exportRentalApplyList(ShopRentalApplyRequest request) throws Exception {
        request.setPageIndex(0);
        Pager<ShopRentalApplyResponse> data = cydycService.getRentalApplyList(request).getData();
        return export(data.getData(), ShopRentalApplyResponse.class, "租赁申请记录");
    }


    @ApiOperation("查询租赁内容")
    @RequestMapping(value = "/GetRentalContentList", method = RequestMethod.POST)
    @CheckPermission(PermissionList.CYDYC_MP_ShopRental_CONFIG)
    public BizResult<Pager<ShopRentalContentResponse>> getRentalContentList(@RequestBody ShopRentalContentRequest request){
        return cydycService.getRentalContentList(request);
    }


    @ApiOperation("查询租赁详情")
    @RequestMapping(value = "/GetRentalContentDetail", method = RequestMethod.POST)
    @CheckPermission(PermissionList.CYDYC_MP_ShopRental_CONFIG)
    public BizResult<ShopRentalContentResponse> getRentalContentDetail(@RequestBody ShopRentalContentDetailRequest request){
        return cydycService.getRentalContentDetail(request);
    }


    @ApiOperation("保存租赁内容")
    @RequestMapping(value = "/SaveRentalContent", method = RequestMethod.POST)
    @CheckPermission(PermissionList.CYDYC_MP_ShopRental_CONFIG)
    public BizResult<Boolean> saveRentalContent(@RequestBody SaveContentDetailRequest request){
        return cydycService.saveRentalContent(request);
    }


//    @RequestMapping(value = "/SaveShopRentalConfig", method = RequestMethod.POST)
//    @ApiOperation("店铺租赁配置保存")
//    @CheckPermission(PermissionList.CYDYC_MP_ShopRental_CONFIG)
//    public BizResult<Boolean> saveShopRentalConfig(@RequestBody @Valid SaveBonusConfigRequest request){
//        return cydycService.saveShopRentalConfig(request);
//    }


}
