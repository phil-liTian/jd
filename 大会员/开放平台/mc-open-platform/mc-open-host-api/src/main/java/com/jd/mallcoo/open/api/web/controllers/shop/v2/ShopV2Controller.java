package com.jd.mallcoo.open.api.web.controllers.shop.v2;

import com.jd.mallcoo.open.api.web.controllers.BaseController;
import com.jd.mallcoo.open.api.web.filters.OpenAuthCheck;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.contract.openapi.pojo.BasicInfo;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.response.ResponseBuilder;
import com.jd.mallcoo.open.api.web.model.shop.v2.ShopDetailModel;
import com.jd.mallcoo.open.api.web.model.shop.v2.ShopFieldReturnModel;
import com.jd.mallcoo.open.api.web.model.shop.v2.param.*;
import com.jd.mallcoo.open.api.web.service.shop.ShopServiceV2;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

/**
 * 商家控制器 V2
 * Shop Controller V2
 */
@Api(tags = "商家相关接口 V2")
@RestController
@RequestMapping("Shop/V2")
public class ShopV2Controller extends BaseController {

    @Autowired
    private ShopServiceV2 shopServiceV2;

    /**
     * 新增商家
     */
    @ApiOperation("新增商家")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Add")
    public APIResponse<ShopFieldReturnModel> add(@RequestBody AddShopFieldParam param) {
        if (param == null) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        BasicInfo basicInfo = getBasicInfo();

        if (basicInfo == null || basicInfo.getMallID() == null || basicInfo.getMallID() <= 0) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        // Validate required fields
        if (param.getDevShopID() == null || param.getDevShopID().isEmpty()) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR, "请传入开发者商家ID");
        }

        if (param.getName() == null || param.getName().isEmpty()) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR, "请传入商家名称");
        }

        return shopServiceV2.addShopField(basicInfo, param);
    }

    /**
     * 同步商户属性字段
     */
    @ApiOperation("同步商户属性字段")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Update/ByID")
    public APIResponse<ShopFieldReturnModel> updateShopField(@RequestBody UpdateShopFieldParam param) {
        if (param == null) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        BasicInfo basicInfo = getBasicInfo();

        if (basicInfo == null || basicInfo.getMallID() == null || basicInfo.getMallID() <= 0) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        // Validate shop ID parameters
        if (param.getMcShopID() != null && param.getMcShopID() <= 0) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        if (param.getMcShopID() == null &&
            (param.getCrmShopID() == null || param.getCrmShopID().isEmpty()) &&
            (param.getDevShopID() == null || param.getDevShopID().isEmpty())) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR,
                "McShopID、CrmShopID、DevShopID至少需要传递一个");
        }

        // 获取商家ID
        Long shopId = shopServiceV2.getShopID(basicInfo.getMallID(), param.getMcShopID(),
            param.getCrmShopID(), param.getDevShopID(), basicInfo.getDevID());

        if (shopId == 0) {
            return ResponseBuilder.create(ClientCode.SHOP_DATA_IS_NULL);
        }

        return shopServiceV2.updateShopField(basicInfo.getMallID(), basicInfo.getAppID(), shopId, param);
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

        // Validate shop ID parameters
        if (param.getMcShopID() != null && param.getMcShopID() <= 0) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        if (param.getMcShopID() == null &&
            (param.getCrmShopID() == null || param.getCrmShopID().isEmpty()) &&
            (param.getDevShopID() == null || param.getDevShopID().isEmpty())) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR,
                "McShopID、CrmShopID、DevShopID至少需要传递一个");
        }

        // 获取商家详情
        return shopServiceV2.getDetailAsync(basicInfo.getMallID(), param.getMcShopID(),
            param.getCrmShopID(), param.getDevShopID(), basicInfo.getDevID());
    }
}
