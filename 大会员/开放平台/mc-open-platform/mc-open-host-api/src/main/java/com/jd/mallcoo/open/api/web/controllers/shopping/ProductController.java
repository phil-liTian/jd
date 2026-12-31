package com.jd.mallcoo.open.api.web.controllers.shopping;

import com.jd.mallcoo.open.api.web.controllers.BaseController;
import com.jd.mallcoo.open.api.web.filters.OpenAuthCheck;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.contract.openapi.pojo.BasicInfo;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.response.ResponseBuilder;
import com.jd.mallcoo.open.api.web.model.shopping.*;
import com.jd.mallcoo.open.api.web.service.shopping.ShoppingProductService;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import java.util.List;

/**
 * 【电商】商品相关
 */
@Slf4j
@RestController
@RequestMapping("/Shopping/Product/V1")
@Api(tags = "电商商品接口")
public class ProductController extends BaseController {

    @Autowired
    private ShoppingProductService shoppingProductService;

    /**
     * 获取商品列表
     * @param param 参数
     * @return 商品列表
     */
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/GetList")
    @ApiOperation(value = "获取商品列表", notes = "获取商品列表")
    public APIResponse<List<GetProductListModel>> getList(
            @RequestBody GetProductListParam param) {
        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null || basicInfo.getMallID() == null || basicInfo.getMallID() <= 0) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }

        return shoppingProductService.getList(basicInfo.getMallID(), param);
    }

    /**
     * 获取商品详情
     * @param param 参数（包含ProductID）
     * @return 商品详情
     */
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/GetDetail")
    @ApiOperation(value = "获取商品详情", notes = "获取商品详情")
    public APIResponse<GetProductDetailModel> getDetail(
            @RequestBody GetProductDetailParam param) {
        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null || basicInfo.getMallID() == null || basicInfo.getMallID() <= 0) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }

        if (param.getProductID() == null || param.getProductID() <= 0) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        return shoppingProductService.getDetail(basicInfo.getMallID(), param);
    }

    /**
     * 获取商品详情微信小程序太阳码
     * @param param 参数
     * @return 太阳码信息
     */
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Wx/GetQRCode")
    @ApiOperation(value = "获取商品详情微信小程序太阳码", notes = "获取商品详情微信小程序太阳码")
    public APIResponse<GetProductDetailQRCodeModel> getDetailQRCode(
            @RequestBody GetProductDetailQRCodeParam param) {
        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null || basicInfo.getMallID() == null || basicInfo.getMallID() <= 0) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }

        return shoppingProductService.getDetailQRCode(basicInfo.getMallID(), param);
    }

    /**
     * 获取商品参与营销活动价格
     * @param param 参数
     * @return 活动价格列表
     */
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Activity/Price")
    @ApiOperation(value = "获取商品参与营销活动价格", notes = "获取商品参与营销活动价格")
    public APIResponse<List<GetProductActivityPriceModel>> getActivityPrice(
            @RequestBody GetProductActivityPriceParam param) {
        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null || basicInfo.getMallID() == null || basicInfo.getMallID() <= 0) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }

        return shoppingProductService.getActivityPrice(basicInfo.getMallID(), param);
    }
}
