package com.jd.mallcoo.mp.user.pmsn.web.controllers;

import com.jd.mallcoo.mall.pojo.AuthConfig;
import com.jd.mallcoo.mall.pojo.Todo;
import com.jd.mallcoo.mall.service.AuthConfigService;
import com.jd.mallcoo.mall.service.MallService;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.common.ModelConverter;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.mp.user.contract.pmsn.CheckPermissionRequest;
import com.jd.mallcoo.mp.user.contract.pmsn.GetMallBasicRequest;
import com.jd.mallcoo.mp.user.contract.pmsn.GetMenuRequest;
import com.jd.mallcoo.mp.user.contract.pmsn.GetMenuResponse;
import com.jd.mallcoo.mp.user.contract.pmsn.dto.AuthConfigDTO;
import com.jd.mallcoo.mp.user.contract.pmsn.dto.MallBasicDTO;
import com.jd.mallcoo.mp.user.contract.pmsn.dto.MallTodoDTO;
import com.jd.mallcoo.mp.user.contract.pmsn.dto.PermissionSimpleDTO;
import com.jd.mallcoo.mp.user.pmsn.core.service.MenuService;
import com.jd.mallcoo.mp.user.pmsn.core.service.PermissionService;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.*;

import java.util.List;

/**
 * 基础框架控制器
 *
 * @author xyy
 * @date 2020-09-11
 */
@RestController
@RequestMapping({"/frame"})
public class FrameController {

    @Autowired
    private PermissionService permissionService;

    @Autowired
    private MallService mallService;

    @Autowired
    private MenuService menuService;

    @Autowired
    private AuthConfigService authConfigService;


    /**
     * 查询当前登录用户信息
     *
     * @return 当前登录用户信息
     */
    @PostMapping("/user/get/curr")
    public CMSUserDTO getCurrentUser() {
        return AuthContextUtil.getCurrentUser();
    }

    /**
     * 获取当前用户所有权限
     *
     * @return 当前登录用户所有权限点
     */
    @PostMapping("/user/get/permission")
    public List<PermissionSimpleDTO> getCurrentPermission() {
        return permissionService.getCurrentPermission();
    }

    /**
     * 验证用户是否有该权限
     */
    @PostMapping("/user/check/permission")
    public boolean checkPermission(@RequestBody @Validated CheckPermissionRequest request) {
        return permissionService.checkPermission(request);
    }

    /**
     *基础信息
     */
    @PostMapping("get/basic")
    public MallBasicDTO getBasic(@RequestBody GetMallBasicRequest request) {
        MallBasicDTO dto = new MallBasicDTO();
        dto.setUserInfo(AuthContextUtil.getCurrentUser());
        var mallSimple = this.mallService.getMallInfo(request.getMallId());
        dto.setMallInfo(mallSimple);
        List<Todo> todoList = this.mallService.getMallTodoList(request.getMallId());
        dto.setMallTodoList(ModelConverter.toVos(todoList, MallTodoDTO.class));
        String customerServiceBaseUrl = "https://www.sobot.com/chat/pc/index.html?sysNum=9a6b7b1d59a845e981517722208150eb";
        String url = customerServiceBaseUrl + "&partnerId=" + request.getMallId() + dto.getUserInfo().getName() + "&params={\"mallID\":\"" + request.getMallId() + "\",\"商场名称\":\"" + dto.getMallInfo().getName() + "\",\"账号名称\":\"" + dto.getUserInfo().getName() + "\"}";
        dto.setCustomerServiceUrl(url);
        return dto;
    }
    /**
     * 菜单信息
     */
    @PostMapping("get/menu")
    public GetMenuResponse getMenu(@RequestBody GetMenuRequest request) throws Exception {
       return  menuService.getMenu(request);
    }


    /**
     * 查询当前用户登录设置信息
     *
     * @return
     */
    @GetMapping("/authConfig/current")
    public AuthConfigDTO getAuthConfig() {
        CMSUserDTO user = AuthContextUtil.getCurrentUser();
        AuthConfig authConfig = authConfigService.getAuthConfig(user);
        return ModelConverter.toVo(authConfig, AuthConfigDTO.class);
    }
}
