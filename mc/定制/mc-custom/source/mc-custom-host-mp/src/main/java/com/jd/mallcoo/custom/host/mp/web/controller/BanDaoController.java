package com.jd.mallcoo.custom.host.mp.web.controller;

import com.jd.mallcoo.custom.common.annotations.IgnoreResponseBodyAdvice;
import com.jd.mallcoo.custom.host.mp.web.core.PermissionList;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.mp.contract.base.BasePageRequestV2;
import com.jd.mallcoo.custom.mp.contract.base.IdRequest;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.request.bandao.*;
import com.jd.mallcoo.custom.mp.contract.request.xingheCZK.GetShoppingCardListRequest;
import com.jd.mallcoo.custom.mp.contract.response.bandao.*;
import com.jd.mallcoo.custom.mp.contract.response.xingheCZK.ShoppingCardResponse;
import com.jd.mallcoo.custom.mpcore.client.custom.CustomExtConfigClient;
import com.jd.mallcoo.custom.mpcore.client.custom.dto.AddMallExtentionConfigRequest;
import com.jd.mallcoo.custom.mpcore.client.custom.dto.CustomBaseResponse;
import com.jd.mallcoo.custom.mpcore.client.custom.dto.GetMallExtentionConfigDto;
import com.jd.mallcoo.custom.mpcore.client.custom.dto.GetMallExtentionConfigRequest;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.http.ResponseEntity;
import org.springframework.web.bind.annotation.*;

import com.jd.mallcoo.custom.mpcore.service.custom.BanDaoService;
import org.springframework.beans.factory.annotation.Autowired;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.ArrayList;
import java.util.Date;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

@RestController
@RequestMapping("BanDao")
@Api(tags = "半岛酒店相关接口")
public class BanDaoController extends BaseController {

    @Autowired
    private BanDaoService banDaoService;

    @Autowired
    private CustomExtConfigClient customExtConfigClient;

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

    // ==================== 券配置管理相关接口 ====================

    @ApiOperation("券配置列表查询")
    @RequestMapping(value = "/getCouponConfigList", method = RequestMethod.POST)
    @CheckPermission(PermissionList.BANDAO_COUPON_CONFIG)
    public BizResult<Pager<CouponConfigResponse>> getCouponConfigList(@RequestBody CouponConfigListRequest request) {
        return getResult(x -> banDaoService.getCouponConfigList(x), request);
    }

    @ApiOperation("导出券配置列表")
    @GetMapping("/ExportCouponConfigList")
    @IgnoreResponseBodyAdvice
    @CheckPermission(PermissionList.BANDAO_COUPON_CONFIG_Export)
    public ResponseEntity<byte[]> exportCouponConfigList(CouponConfigListRequest request) throws Exception {
        request.setPageIndex(0);
        var data = banDaoService.getCouponConfigList(request).getData();
        String fileName = "券配置列表-" + LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyyMMddHHmmssSSS")) + ".xlsx";
        return easyExcelExport(data, CouponConfigResponse.class, fileName);
    }

    @ApiOperation("保存或更新券配置（合并接口）")
    @RequestMapping(value = "/saveOrUpdateCouponConfig", method = RequestMethod.POST)
    @CheckPermission(PermissionList.BANDAO_COUPON_CONFIG)
    public BizResult<Boolean> saveOrUpdateCouponConfig(@RequestBody SaveCouponConfigRequest request) {
        return getResult(x -> banDaoService.saveOrUpdateCouponConfig(x), request);
    }

    @ApiOperation("获取券配置详情")
    @RequestMapping(value = "/getCouponConfigDetail", method = RequestMethod.POST)
    @CheckPermission(PermissionList.BANDAO_COUPON_CONFIG)
    public BizResult<CouponConfigResponse> getCouponConfigDetail(@RequestBody IdRequest request) {
        return getResult(x -> banDaoService.getCouponConfigDetail(x), request);
    }

    @ApiOperation("删除券配置")
    @RequestMapping(value = "/deleteCouponConfig", method = RequestMethod.POST)
    @CheckPermission(PermissionList.BANDAO_COUPON_CONFIG)
    public BizResult<Boolean> deleteCouponConfig(@RequestBody IdRequest request) {
        return getResult(x -> banDaoService.deleteCouponConfig(x), request);
    }

    @ApiOperation("批量删除券配置")
    @RequestMapping(value = "/batchDeleteCouponConfig", method = RequestMethod.POST)
    @CheckPermission(PermissionList.BANDAO_COUPON_CONFIG)
    public BizResult<Boolean> batchDeleteCouponConfig(@RequestBody BatchDeleteCouponConfigRequest request) {
        return getResult(x -> banDaoService.batchDeleteCouponConfig(x), request);
    }
    //region visa
    /**
     * 添加visa的配置
     * @param request
     * @return
     */
    @ApiOperation("添加visa的配置")
    @RequestMapping(value = "AddVisaConfig", method = RequestMethod.POST)
    public BizResult<Boolean> addVisaConfig(@RequestBody AddMallExtentionConfigRequest request)
    {
        CMSUserDTO currentUser= AuthContextUtil.getCurrentUser();
        request.setOpertor(currentUser.getName());
        request.setOpetorID(currentUser.getId());
        request.setConfigKey("BanDao_Consume_Visa_Time");
        var result= customExtConfigClient.AddMallExtentionConfig(request);
        return new BizResult<>(result.getCode(), result.getMessage(),result.getData());
    }

    /**
     * 添加visa的配置
     * @param request
     * @return
     */
    @ApiOperation("获取visa的配置")
    @RequestMapping(value = "GetVisaConfig", method = RequestMethod.POST)
    public BizResult<GetMallExtentionConfigDto> getVisaConfig(@RequestBody BaseMallIDRequest request)
    {
        CMSUserDTO currentUser=AuthContextUtil.getCurrentUser();
        GetMallExtentionConfigRequest getMallExtentionConfigRequest=new GetMallExtentionConfigRequest();
        getMallExtentionConfigRequest.setMallID(request.getMallID());
        getMallExtentionConfigRequest.setConfigKey("BanDao_Consume_Visa_Time");
        var result= customExtConfigClient.GetMallExtentionConfig(getMallExtentionConfigRequest);
        return new BizResult<>(result.getCode(), result.getMessage(),result.getData());
    }
    /**
     * 添加visa的配置
     * @param request
     * @return
     */
    @ApiOperation("添加Consume的配置")
    @RequestMapping(value = "AddConsumeConfig", method = RequestMethod.POST)
    public BizResult<Boolean> addConsumeConfig(@RequestBody AddMallExtentionConfigRequest request)
    {
        CMSUserDTO currentUser= AuthContextUtil.getCurrentUser();
        request.setOpertor(currentUser.getName());
        request.setOpetorID(currentUser.getId());
        request.setConfigKey("BanDao_Consume_Time");
        var result= customExtConfigClient.AddMallExtentionConfig(request);
        return new BizResult<>(result.getCode(), result.getMessage(),result.getData());
    }

    /**
     * 添加visa的配置
     * @param request
     * @return
     */
    @ApiOperation("获取Consume的配置")
    @RequestMapping(value = "GetConsumeConfig", method = RequestMethod.POST)
    public BizResult<GetMallExtentionConfigDto> getConsumeConfig(@RequestBody BaseMallIDRequest request)
    {
        CMSUserDTO currentUser=AuthContextUtil.getCurrentUser();
        GetMallExtentionConfigRequest getMallExtentionConfigRequest=new GetMallExtentionConfigRequest();
        getMallExtentionConfigRequest.setMallID(request.getMallID());
        getMallExtentionConfigRequest.setConfigKey("BanDao_Consume_Time");
        var result= customExtConfigClient.GetMallExtentionConfig(getMallExtentionConfigRequest);
        return new BizResult<>(result.getCode(), result.getMessage(),result.getData());
    }
    /**
     * 添加visa的配置
     * @param request
     * @return
     */
    @ApiOperation("添加QueryYear的配置")
    @RequestMapping(value = "AddQueryYearConfig", method = RequestMethod.POST)
    public BizResult<Boolean> addQueryYearConfig(@RequestBody AddMallExtentionConfigRequest request)
    {
        CMSUserDTO currentUser= AuthContextUtil.getCurrentUser();
        request.setOpertor(currentUser.getName());
        request.setOpetorID(currentUser.getId());
        request.setConfigKey("BanDao_Consume_Query_Year");
        var result= customExtConfigClient.AddMallExtentionConfig(request);
        return new BizResult<>(result.getCode(), result.getMessage(),result.getData());
    }

    /**
     * 添加visa的配置
     * @param request
     * @return
     */
    @ApiOperation("获取QueryYear的配置")
    @RequestMapping(value = "GetQueryYearConfig", method = RequestMethod.POST)
    public BizResult<GetMallExtentionConfigDto> getQueryYearConfig(@RequestBody BaseMallIDRequest request)
    {
        CMSUserDTO currentUser=AuthContextUtil.getCurrentUser();
        GetMallExtentionConfigRequest getMallExtentionConfigRequest=new GetMallExtentionConfigRequest();
        getMallExtentionConfigRequest.setMallID(request.getMallID());
        getMallExtentionConfigRequest.setConfigKey("BanDao_Consume_Query_Year");
        var result= customExtConfigClient.GetMallExtentionConfig(getMallExtentionConfigRequest);
        return new BizResult<>(result.getCode(), result.getMessage(),result.getData());
    }
    //endregion
}