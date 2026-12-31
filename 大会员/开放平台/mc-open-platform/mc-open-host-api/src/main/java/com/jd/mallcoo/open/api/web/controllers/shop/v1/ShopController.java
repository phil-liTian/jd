package com.jd.mallcoo.open.api.web.controllers.shop.v1;

import com.jd.mallcoo.open.api.web.controllers.BaseController;
import com.jd.mallcoo.open.api.web.filters.OpenAuthCheck;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.contract.openapi.pojo.BasicInfo;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.response.ResponseBuilder;
import com.jd.mallcoo.open.api.web.model.shop.v1.*;
import com.jd.mallcoo.open.api.web.model.shop.v1.param.*;
import com.jd.mallcoo.open.api.web.service.shop.ShopService;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import java.net.URLDecoder;
import java.nio.charset.StandardCharsets;
import java.util.List;

/**
 * 商家控制器 V1
 * Shop Controller V1
 */
@Api(tags = "商家相关接口 V1")
@RestController
@RequestMapping("Shop/V1")
public class ShopController extends BaseController {

    @Autowired
    private ShopService shopService;

    /**
     * 获取商家列表(Suggest)
     */
    @ApiOperation("获取商家列表(Suggest)")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Suggest")
    public APIResponse<List<ShopSuggestModel>> suggest(@RequestBody GetShopListParam param) {
        BasicInfo basicInfo = getBasicInfo();

        if (basicInfo == null || basicInfo.getMallID() == null || basicInfo.getMallID() <= 0) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        try {
            String keyword = param.getKeyword() != null ?
                URLDecoder.decode(param.getKeyword(), StandardCharsets.UTF_8.toString()) : null;

            return shopService.getListSuggest(basicInfo.getMallID(), keyword, param.getCount(), param.getFloorID());
        } catch (Exception e) {
            logger.error("Error in suggest", e);
            return ResponseBuilder.create(ClientCode.ERROR);
        }
    }

    /**
     * 获取商家列表
     */
    @ApiOperation("获取商家列表")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/GetList")
    public APIResponse<List<ShopModel>> getList(@RequestBody GetShopListParam param) {
        BasicInfo basicInfo = getBasicInfo();

        if (basicInfo == null || basicInfo.getMallID() == null || basicInfo.getMallID() <= 0) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        try {
            String keyword = param.getKeyword() != null ?
                URLDecoder.decode(param.getKeyword(), StandardCharsets.UTF_8.toString()) : null;

            Integer pageSize = param.getPageSize() != null ? param.getPageSize() : Integer.MAX_VALUE;

            return shopService.getListAsync(basicInfo.getMallID(), keyword, param.getFloorID(), param.getBlockID(),
                param.getCommercialTypeID(), param.getPageIndex(), pageSize);
        } catch (Exception e) {
            logger.error("Error in getList", e);
            return ResponseBuilder.create(ClientCode.ERROR);
        }
    }

    /**
     * 商场ID获取商家列表
     */
    @ApiOperation("商场ID获取商家列表")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/GetListByMall")
    public APIResponse<List<ShopModelByMall>> getListByMall(@RequestBody GetShopListByMallParam param) {
        if (param.getMallID() == null || param.getMallID() <= 0) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        Integer pageSize = param.getPageSize() != null ? param.getPageSize() : Integer.MAX_VALUE;
        return shopService.getListByMallAsync(param.getMallID(), param.getPageIndex(), pageSize);
    }

    /**
     * 获取商家详情
     */
    @ApiOperation("获取商家详情")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/GetDetail")
    public APIResponse<ShopDetailModel> getDetail(@RequestBody GetShopDetailParam param) {
        BasicInfo basicInfo = getBasicInfo();

        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }

        if (basicInfo.getMallID() == null || basicInfo.getMallID() <= 0) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        if (param.getMcShopID() != null && param.getMcShopID() <= 0) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        if (param.getMcShopID() == null &&
            (param.getCrmShopID() == null || param.getCrmShopID().isEmpty()) &&
            (param.getDevShopID() == null || param.getDevShopID().isEmpty())) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        // 换取商家ID
        Long shopId = shopService.getShopID(basicInfo.getMallID(), param.getMcShopID(),
            param.getCrmShopID(), param.getDevShopID(), basicInfo.getDevID());

        if (shopId == 0) {
            return ResponseBuilder.create(ClientCode.SHOP_DATA_IS_NULL);
        }

        // 获取商家详情
        return shopService.getDetailAsync(basicInfo.getMallID(), shopId);
    }

    /**
     * 同步商家数据
     */
    @ApiOperation("同步商家数据")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Update")
    public APIResponse<Void> update(@RequestBody UpdateShopListParam param) {
        if (param == null || param.getShopList() == null || param.getShopList().isEmpty()) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        BasicInfo basicInfo = getBasicInfo();

        if (basicInfo == null || basicInfo.getMallID() == null || basicInfo.getMallID() <= 0) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        return shopService.updateAsync(basicInfo.getMallID(), basicInfo.getAppID(), param);
    }

    /**
     * 同步商户属性字段
     */
    @ApiOperation("同步商户属性字段")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Update/ByID")
    public APIResponse<Void> updateShopField(@RequestBody UpdateShopFieldParam param) {
        if (param == null) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        BasicInfo basicInfo = getBasicInfo();

        if (basicInfo == null || basicInfo.getMallID() == null || basicInfo.getMallID() <= 0) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        if (param.getMcShopID() != null && param.getMcShopID() <= 0) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        if (param.getMcShopID() == null &&
            (param.getCrmShopID() == null || param.getCrmShopID().isEmpty()) &&
            (param.getDevShopID() == null || param.getDevShopID().isEmpty())) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        // 获取商家ID
        Long shopId = shopService.getShopID(basicInfo.getMallID(), param.getMcShopID(),
            param.getCrmShopID(), param.getDevShopID(), basicInfo.getDevID());

        if (shopId == 0) {
            return ResponseBuilder.create(ClientCode.SHOP_DATA_IS_NULL);
        }

        return shopService.updateShopField(basicInfo.getMallID(), basicInfo.getAppID(), shopId, param);
    }

    /**
     * 获取商户活动优惠团购
     */
    @ApiOperation("获取商户活动优惠团购")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/GetActList")
    public APIResponse<ActListsModel> getActList(@RequestBody GetActListParam param) {
        BasicInfo basicInfo = getBasicInfo();

        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }

        if (basicInfo.getMallID() == null || basicInfo.getMallID() <= 0) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        if (param.getMcShopID() != null && param.getMcShopID() <= 0) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        if (param.getMcShopID() == null &&
            (param.getCrmShopID() == null || param.getCrmShopID().isEmpty()) &&
            (param.getDevShopID() == null || param.getDevShopID().isEmpty())) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        // 换取商家ID
        Long shopId = shopService.getShopID(basicInfo.getMallID(), param.getMcShopID(),
            param.getCrmShopID(), param.getDevShopID(), basicInfo.getDevID());

        if (shopId == 0) {
            return ResponseBuilder.create(ClientCode.SHOP_DATA_IS_NULL);
        }

        return shopService.getActListAsync(basicInfo.getMallID(), shopId);
    }

    /**
     * 根据商户ID获取第三方商户信息
     */
    @ApiOperation("根据商户ID获取第三方商户信息")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/ThirdParty/GetList")
    public APIResponse<ThirdPartyShopListModel> getThirdPartyShopListByShopID(@RequestBody GetThirdPartyShopListParam param) {
        BasicInfo basicInfo = getBasicInfo();

        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }

        if (basicInfo.getMallID() == null || basicInfo.getMallID() <= 0) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        if (param.getMcShopID() != null && param.getMcShopID() <= 0) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        if (param.getMcShopID() == null &&
            (param.getCrmShopID() == null || param.getCrmShopID().isEmpty()) &&
            (param.getDevShopID() == null || param.getDevShopID().isEmpty())) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        // 换取商家ID
        Long shopId = shopService.getShopID(basicInfo.getMallID(), param.getMcShopID(),
            param.getCrmShopID(), param.getDevShopID(), basicInfo.getDevID());

        if (shopId == 0) {
            return ResponseBuilder.create(ClientCode.SHOP_DATA_IS_NULL);
        }

        return shopService.getThirdPartyShopListByShopID(shopId, basicInfo.getMallID());
    }
}
