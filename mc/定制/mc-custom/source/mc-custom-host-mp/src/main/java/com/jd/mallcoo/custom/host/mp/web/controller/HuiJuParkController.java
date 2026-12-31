package com.jd.mallcoo.custom.host.mp.web.controller;

import com.jd.mallcoo.custom.host.mp.web.core.PermissionList;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.mp.contract.request.huiju.car.UpdateCarConfigRequest;
import com.jd.mallcoo.custom.mp.contract.request.huiju.park.UpdateParkPromotionConfigRequest;
import com.jd.mallcoo.custom.mp.contract.response.hjcar.GetCarConfigResponse;
import com.jd.mallcoo.custom.mp.contract.response.hjpark.GetParkPromotionConfigResponse;
import com.jd.mallcoo.custom.mpcore.service.custom.HuiJuParkService;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import javax.validation.Valid;

@RestController
@RequestMapping("/HJPark")
@Api(tags = "宜家荟聚车场优惠")
public class HuiJuParkController extends BaseController{

    @Autowired
    private HuiJuParkService huiJuService;

    @ApiOperation("查询基础配置")
    @RequestMapping(value = "/GetPromotionConfig", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HJ_Park_Promotion_Config)
    public BizResult<GetParkPromotionConfigResponse> GetPromotionConfig(@RequestBody @Valid BaseMallIDRequest request){
        return getResult(x -> huiJuService.getPromotionConfig(x), request);
    }


    @ApiOperation("更新基础配置")
    @RequestMapping(value = "/UpdatePromotionConfig", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HJ_Park_Promotion_Config_Edit)
    public BizResult<Boolean> UpdatePromotionConfig(@RequestBody @Valid UpdateParkPromotionConfigRequest request){
        return getResult(x -> huiJuService.updatePromotionConfig(x), request);
    }


}
