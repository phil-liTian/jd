package com.jd.mallcoo.open.api.web.controllers.shopping;

import com.jd.mallcoo.open.api.web.controllers.BaseController;
import com.jd.mallcoo.open.api.web.filters.OpenAuthCheck;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.contract.openapi.pojo.BasicInfo;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.response.ResponseBuilder;
import com.jd.mallcoo.open.api.web.model.shopping.*;
import com.jd.mallcoo.open.api.web.service.shopping.ShoppingCategoryService;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import java.util.List;

/**
 * 【电商】获取普通分类
 */
@Slf4j
@RestController
@RequestMapping("/Shopping/Category/V1")
@Api(tags = "电商分类接口")
public class CategoryController extends BaseController {

    @Autowired
    private ShoppingCategoryService shoppingCategoryService;

    /**
     * 获取商品一级普通分类
     * @return 一级分类列表
     */
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Parent/GetList")
    @ApiOperation(value = "获取商品一级普通分类", notes = "获取商品一级普通分类")
    public APIResponse<List<ParentCategoryModel>> getParentCategoryList() {
        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null || basicInfo.getMallID() == null || basicInfo.getMallID() <= 0) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }

        return shoppingCategoryService.getParentCategoryList(basicInfo.getMallID());
    }

    /**
     * 获取商品二级普通分类
     * @param param 参数（包含ParentID）
     * @return 二级分类列表
     */
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Child/GetList")
    @ApiOperation(value = "获取商品二级普通分类", notes = "获取商品二级普通分类")
    public APIResponse<List<ChildrenCategoryModel>> getChildrenCategoryList(
            @RequestBody GetChildrenCategoryListParam param) {
        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null || basicInfo.getMallID() == null || basicInfo.getMallID() <= 0) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }

        if (param.getParentID() == null || param.getParentID() < 0) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        return shoppingCategoryService.getChildrenCategoryList(basicInfo.getMallID(), param.getParentID());
    }
}
