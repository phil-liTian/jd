package com.jd.mallcoo.crm.web.controllers;

import com.jd.mallcoo.crm.contract.request.CategoryRequest;
import com.jd.mallcoo.crm.contract.request.ModifyMemberBonusRequest;
import com.jd.mallcoo.crm.contract.request.ShopRequest;
import com.jd.mallcoo.crm.contract.response.dto.CategorySaveDTO;
import com.jd.mallcoo.crm.contract.response.dto.ModifyMemberBonusDTO;
import com.jd.mallcoo.crm.contract.response.dto.ShopSaveDTO;
import com.jd.mallcoo.crm.service.BonusService;
import com.jd.mallcoo.crm.service.CategoryService;
import com.jd.mallcoo.crm.service.ShopService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.micrometer.core.annotation.Timed;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

@RestController
@RequestMapping
@Api(tags = "商户业态")
public class CategoryShopController {
    @Autowired
    private ShopService shopService;
    @Autowired
    private CategoryService categoryService;

    @Timed(value = "categoryAddModify", longTask = true)
    @ApiOperation("业态添加编辑")
    @PostMapping("/categoryAddModify")
    public BizResult<CategorySaveDTO> categoryAddModify(@RequestBody CategoryRequest request) {
        return categoryService.CategoryAddModify(request);
    }

    @Timed(value = "shopAddModify", longTask = true)
    @ApiOperation("商户添加编辑")
    @PostMapping("/shopAddModify")
    public BizResult<ShopSaveDTO> shopAddModify(@RequestBody ShopRequest request) {
        return shopService.shopAddModify(request);
    }
}
