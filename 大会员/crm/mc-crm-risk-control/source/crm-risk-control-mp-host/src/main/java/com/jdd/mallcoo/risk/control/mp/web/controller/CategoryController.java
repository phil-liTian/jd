package com.jdd.mallcoo.risk.control.mp.web.controller;

import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jdd.mallcoo.crm.risk.control.mp.service.CategoryService;
import com.jdd.mallcoo.risk.control.mp.contract.response.dto.CategorySimpleDTO;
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
    @ApiOperation("查询项目下的有效一级业态列表")
    @ApiImplicitParams({
            @ApiImplicitParam(dataType = "query", name = "projectId", value = "项目id", required = true)
    })
    @CheckPermission
    public BizResult<List<CategorySimpleDTO>> listSimpleTopCategories(@RequestParam Long projectId) {
        return new BizResult<>(categoryService.listTopCategories(projectId));
    }
}
