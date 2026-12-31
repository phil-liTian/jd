package com.jd.paas.custom.host.mp.controller;

import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.paas.custom.common.Pager;
import com.jd.paas.custom.common.annotation.IgnoreResponseBodyAdvice;
import com.jd.paas.custom.host.mp.Permission;
import com.jd.paas.custom.mp.contract.base.BaseMallIdRequest;
import com.jd.paas.custom.mp.contract.request.rental.*;
import com.jd.paas.custom.mp.contract.response.rental.ShopRentalApplyResponse;
import com.jd.paas.custom.mp.contract.response.rental.ShopRentalConfigResponse;
import com.jd.paas.custom.mp.contract.response.rental.ShopRentalContentResponse;
import com.jd.paas.custom.mp.core.service.rental.RentalService;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.http.ResponseEntity;
import org.springframework.web.bind.annotation.*;

import java.util.List;

/**
 * @Author penghaiqing3
 * @Date 2025/3/14 13:42
 * @Desc 朝阳大悦城相关定制后台接口
 */
@RestController
@RequestMapping("/CYDYC")
@Api(tags = "朝阳大悦城相关定制后台接口")
public class CyDycController {
    /**
     * 商户租赁
     */
    @Autowired
    private RentalService rentalService;

    @ApiOperation("查询店铺租赁配置")
    @RequestMapping(value = "/GetRentalGlobalConfig", method = RequestMethod.POST)
    @CheckPermission(Permission.SHOP_RENT_MANAGE)
    public BizResult<ShopRentalConfigResponse> getRentalGlobalConfig(@RequestBody BaseMallIdRequest request){
        return rentalService.getRentalGlobalConfig(request);
    }

    @ApiOperation("保存租赁配置")
    @RequestMapping(value = "/SaveRentalConfig", method = RequestMethod.POST)
    public BizResult<ShopRentalConfigResponse> saveRentalConfig(@RequestBody ShopRentalGlobalConfigRequest request){
        return rentalService.saveRentalConfig(request);
    }


    @ApiOperation("查询店铺租赁配置")
    @RequestMapping(value = "/GetRentalConfigList", method = RequestMethod.POST)
    public BizResult<List<ShopRentalConfigResponse>> getShopRentalConfigList(@RequestBody BaseMallIdRequest request){
        return rentalService.getShopRentalConfig(request);
    }

    @ApiOperation("查询租赁申请")
    @RequestMapping(value = "/GetRentalApplyList", method = RequestMethod.POST)
    public BizResult<Pager<ShopRentalApplyResponse>> getRentalApplyList(@RequestBody ShopRentalApplyRequest request){
        return rentalService.getRentalApplyList(request);
    }

    @ApiOperation("导出租赁申请列表")
    @GetMapping("/ExportRentalApplyList")
    @IgnoreResponseBodyAdvice
    public ResponseEntity<byte[]> exportRentalApplyList(ShopRentalApplyRequest request) throws Exception {
        request.setPageIndex(0);
        Pager<ShopRentalApplyResponse> data = rentalService.getRentalApplyList(request).getData();
        return rentalService.export(data.getData());
    }


    @ApiOperation("查询租赁内容")
    @RequestMapping(value = "/GetRentalContentList", method = RequestMethod.POST)
    public BizResult<Pager<ShopRentalContentResponse>> getRentalContentList(@RequestBody ShopRentalContentRequest request){
        return rentalService.getRentalContentList(request);
    }


    @ApiOperation("查询租赁详情")
    @RequestMapping(value = "/GetRentalContentDetail", method = RequestMethod.POST)
    public BizResult<ShopRentalContentResponse> getRentalContentDetail(@RequestBody ShopRentalContentDetailRequest request){
        return rentalService.getRentalContentDetail(request);
    }


    @ApiOperation("保存租赁内容")
    @RequestMapping(value = "/SaveRentalContent", method = RequestMethod.POST)
    public BizResult<Boolean> saveRentalContent(@RequestBody SaveContentDetailRequest request){
        return rentalService.saveRentalContent(request);
    }
}
