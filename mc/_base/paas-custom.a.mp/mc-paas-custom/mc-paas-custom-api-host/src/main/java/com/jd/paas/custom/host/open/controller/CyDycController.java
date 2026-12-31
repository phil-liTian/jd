package com.jd.paas.custom.host.open.controller;

import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.paas.custom.api.contract.base.BaseMallIdRequest;
import com.jd.paas.custom.api.contract.request.rental.*;
import com.jd.paas.custom.api.contract.response.rental.*;
import com.jd.paas.custom.api.core.service.RentalService;
import com.jd.paas.custom.common.Pager;
import com.jd.paas.custom.common.utils.BizResultUtil;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestMethod;
import org.springframework.web.bind.annotation.RestController;

import java.util.List;

/**
 * @Author penghaiqing3
 * @Date 2025/3/14 14:45
 * @Desc 朝阳大悦城定制
 */
@RestController
@RequestMapping("/CYDYC")
@Api(tags = "朝阳大悦城定制")
public class CyDycController {
    @Autowired
    private RentalService rentalService;

    @RequestMapping(value = "/SaveShopRentalApply", method = RequestMethod.POST)
    @ApiOperation("提交租赁申请")
    public BizResult<Boolean> saveShopRentalApply(
            @RequestBody ShopRentalApplyRequest request) {
        return BizResultUtil.success(rentalService.saveShopRentalApply(request));
    }


    @RequestMapping(value = "/GetBigPhoto", method = RequestMethod.POST)
    @ApiOperation("获取全局配置大图")
    public BizResult<String> getBigPhoto(
            @RequestBody BaseMallIdRequest request) {
        return BizResultUtil.success(rentalService.getBigPhoto(request));
    }

    @RequestMapping(value = "/GetShopRentalConfig", method = RequestMethod.POST)
    @ApiOperation("获取配置列表")
    public BizResult<List<ShopRentalConfigResponse>> getShopRentalConfig(
            @RequestBody BaseMallIdRequest request) {
        return BizResultUtil.success(rentalService.getShopRentalConfig(request));
    }


    @RequestMapping(value = "/getShopRentalContentByConfigID", method = RequestMethod.POST)
    @ApiOperation("获取内容列表")
    public BizResult<Pager<ShopRentalContentResponse>> getShopRentalContentByConfigID(
            @RequestBody ShopRentalContentRequest request) {
        return BizResultUtil.success(rentalService.getShopRentalContentByConfigID(request));
    }

    @RequestMapping(value = "/getShopRentalContentDetailByID", method = RequestMethod.POST)
    @ApiOperation("获取内容详情")
    public BizResult<ShopRentalContentResponse> getShopRentalContentByConfigID(
            @RequestBody ShopRentalContentDetailRequest request) {
        return BizResultUtil.success(rentalService.getShopRentalContentDetailByID(request));
    }

    /*@RequestMapping(value = "/GetShopRentalApply", method = RequestMethod.POST)
    @ApiOperation("查询朝阳大悦城租赁申请")
    public BizResult<BonusConfigResponse> getShopRentalApply(
            @RequestBody BaseMallIdRequest request) {
        return BizResultUtil.success(rentalService.getShopRentalApply(request));
    }*/
}
