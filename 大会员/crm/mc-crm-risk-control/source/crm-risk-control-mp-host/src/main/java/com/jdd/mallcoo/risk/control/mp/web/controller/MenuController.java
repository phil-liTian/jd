package com.jdd.mallcoo.risk.control.mp.web.controller;

import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jdd.mallcoo.crm.risk.control.mp.service.MenuService;
import com.jdd.mallcoo.risk.control.common.vo.ResultVO2;
import com.jdd.mallcoo.risk.control.mp.contract.request.MenuQueryRequest;
import com.jdd.mallcoo.risk.control.mp.contract.response.dto.MenuDTO;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.CookieValue;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RestController;

import java.io.IOException;

/**
 * @author yuanchengman
 * @date 2020-12-22
 */
@Api(tags = "菜单")
@RestController
public class MenuController {

    @Autowired
    private MenuService menuService;

    @PostMapping("/getMenu")
    @ApiOperation(("查询菜单"))
    @CheckPermission
    public MenuDTO getMenu(@RequestBody @Validated MenuQueryRequest request, @CookieValue("mp_session") String mpSession)
            throws IOException {
        MenuDTO menu = menuService.getMenu(request, mpSession);
        return menu;
    }
}
