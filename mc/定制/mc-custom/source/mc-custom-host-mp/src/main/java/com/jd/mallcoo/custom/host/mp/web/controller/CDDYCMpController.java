package com.jd.mallcoo.custom.host.mp.web.controller;

import com.jd.mallcoo.custom.host.mp.web.core.PermissionList;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.mp.contract.request.cddyc.DYCGiftPackageRequest;
import com.jd.mallcoo.custom.mp.contract.response.cddyc.DYCGiftPackageResponse;
import com.jd.mallcoo.custom.mpcore.service.custom.CDDYCService;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;


@RestController
@RequestMapping("/CDDYC")
@Api(tags = "成都大悦城相关定制后台接口")
public class CDDYCMpController extends BaseController{

    @Autowired
    private CDDYCService cddycService;

    @ApiOperation("查询新人礼包配置")
    @RequestMapping(value = "/GetGiftPackageConfig", method = RequestMethod.POST)
    @CheckPermission(PermissionList.CDDYC_GiftPackageConfig)
    public BizResult<DYCGiftPackageResponse> getGiftPackageConfig(@RequestBody BaseMallIDRequest request){
        return getResult(x -> cddycService.getGiftPackageConfig(x), request);
    }

    @ApiOperation("保存新人礼配置")
    @RequestMapping(value = "/SaveGiftPackageConfig", method = RequestMethod.POST)
    @CheckPermission(PermissionList.CDDYC_GiftPackageConfig_Edit)
    public BizResult<DYCGiftPackageResponse> saveGiftPackageConfig(@RequestBody DYCGiftPackageRequest request){
        return getResult(x -> cddycService.saveGiftPackageConfig(x), request);
    }

}
