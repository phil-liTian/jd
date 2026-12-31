package com.jd.mallcoo.custom.host.open.web.controller;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.base.Pager;
import com.jd.mallcoo.custom.contract.dto.cddyc.GetIdCheckV2Request;
import com.jd.mallcoo.custom.contract.dto.chaoyangdayuecheng.*;
import com.jd.mallcoo.custom.contract.dto.henglong.BonusConfigRequest;
import com.jd.mallcoo.custom.contract.dto.henglong.BonusConfigResponse;
import com.jd.mallcoo.custom.core.service.custom.CYDYCService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import java.util.List;

/**
 * @author liupeng
 * @date 2022/1/13, 0007 16:03
 */
@RestController
@Api(tags = "朝阳大悦城")
@RequestMapping("CYDYC")
public class CYDYCController extends BaseController {

    @Autowired
    private CYDYCService cydycService;

    @RequestMapping(value = "/SaveShopRentalApply", method = RequestMethod.POST)
    @ApiOperation("提交租赁申请")
    public BizResult<Boolean> saveShopRentalApply(
            @RequestBody ShopRentalApplyRequest request) {
        return getResult(x->cydycService.saveShopRentalApply(x), request);
    }


    @RequestMapping(value = "/GetBigPhoto", method = RequestMethod.POST)
    @ApiOperation("获取全局配置大图")
    public BizResult<String> getBigPhoto(
            @RequestBody BaseMallIDRequest request) {
        return getResult(x->cydycService.getBigPhoto(x), request);
    }

    @RequestMapping(value = "/GetShopRentalConfig", method = RequestMethod.POST)
    @ApiOperation("获取配置列表")
    public BizResult<List<ShopRentalConfigResponse>> getShopRentalConfig(
            @RequestBody BaseMallIDRequest request) {
        return getResult(x->cydycService.getShopRentalConfig(x), request);
    }


    @RequestMapping(value = "/getShopRentalContentByConfigID", method = RequestMethod.POST)
    @ApiOperation("获取内容列表")
    public BizResult<Pager<ShopRentalContentResponse>> getShopRentalContentByConfigID(
            @RequestBody ShopRentalContentRequest request) {
        return getResult(x->cydycService.getShopRentalContentByConfigID(x), request);
    }

    @RequestMapping(value = "/getShopRentalContentDetailByID", method = RequestMethod.POST)
    @ApiOperation("获取内容详情")
    public BizResult<ShopRentalContentResponse> getShopRentalContentByConfigID(
            @RequestBody ShopRentalContentDetailRequest request) {
        return getResult(x->cydycService.getShopRentalContentDetailByID(x), request);
    }

    @RequestMapping(value = "/GetShopRentalApply", method = RequestMethod.POST)
    @ApiOperation("查询朝阳大悦城租赁申请")
    public BizResult<BonusConfigResponse> getShopRentalApply(
            @RequestBody BonusConfigRequest request) {
        return getResult(x->cydycService.getShopRentalApply(x), request);
    }

    @PostMapping("GetIdCheckV2")
    public BizResult<Boolean> GetIdCheckV2(
            @RequestBody GetIdCheckV2Request request) {
        return getResult(x->cydycService.GetIdCheckV2(x), request);
    }
}
