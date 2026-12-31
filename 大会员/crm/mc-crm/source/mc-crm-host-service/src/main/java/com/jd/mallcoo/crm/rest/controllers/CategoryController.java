package com.jd.mallcoo.crm.rest.controllers;

import com.jd.mallcoo.crm.contract.response.dto.CategorySimpleDTO;
import com.jd.mallcoo.crm.objmapping.CategoryMapping;
import com.jd.mallcoo.crm.pojo.Category;
import com.jd.mallcoo.crm.service.CategoryService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiImplicitParam;
import io.swagger.annotations.ApiImplicitParams;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.RequestParam;
import org.springframework.web.bind.annotation.RestController;

import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-12-03
 */
@Api(tags = "业态")
@RestController
public class CategoryController {

    @Autowired
    private CategoryService categoryService;

    @GetMapping("/category/simple/top/list")
    @ApiOperation("查询有效业态列表")
    @ApiImplicitParams({
            @ApiImplicitParam(dataType = "query", name = "projectId", value = "项目id", required = false)
    })
    public BizResult<List<CategorySimpleDTO>> listSimpleTopCategory(@RequestParam Long projectId) {
        List<Category> categories = categoryService.listSimpleTopByProjectId(projectId);
        return new BizResult<>(CategoryMapping.INSTANCE.toSimpleCategoryList(categories));
    }
}
