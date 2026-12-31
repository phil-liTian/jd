package com.jd.mallcoo.mp.user.pmsn.web.controllers;

import com.jd.mallcoo.mall.pojo.AuthConfig;
import com.jd.mallcoo.mall.pojo.Todo;
import com.jd.mallcoo.mall.service.AuthConfigService;
import com.jd.mallcoo.mall.service.MallService;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.common.ModelConverter;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.mp.user.contract.pmsn.*;
import com.jd.mallcoo.mp.user.contract.pmsn.dto.*;
import com.jd.mallcoo.mp.user.pmsn.core.service.Menu2Service;
import com.jd.mallcoo.mp.user.pmsn.core.service.PermissionService;
import com.jd.mallcoo.mp.user.pmsn.core.service.SysMenuFrameService;
import com.jd.mallcoo.mp.user.pmsn.menu.service.MenuService;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.*;

import javax.servlet.http.HttpServletRequest;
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
    private Menu2Service menu2Service;

    @Autowired
    private SysMenuFrameService sysMenuFrameService;

    @Autowired
    private AuthConfigService authConfigService;

    private final String customerServiceBaseUrl = "https://jimi3-chat.jd.com/bot";
    private final String venderId = "1614755582353";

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
     * 基础信息
     */
    @PostMapping("get/basic")
    public MallBasicDTO getBasic(@RequestBody GetMallBasicRequest request) {
        var currUser = AuthContextUtil.getCurrentUser();
        MallBasicDTO dto = new MallBasicDTO();
        dto.setUserInfo(currUser);
        if (request.getMallId() > 0) {
            var mallSimple = this.mallService.getMallInfo(request.getMallId());
            dto.setMallInfo(mallSimple);
            List<Todo> todoList = this.mallService.getMallTodoList(request.getMallId());
            dto.setMallTodoList(ModelConverter.toVos(todoList, MallTodoDTO.class));
            String customerParam = String.format("?venderId=%s&userPin=%s&nickName=%s&mallId=%s&mallName=%s",
                    venderId,
                    currUser.getName() + "+" + mallSimple.getId() + "+" + mallSimple.getName(),
                    currUser.getName() + "+" + mallSimple.getId() + "+" + mallSimple.getName(),
                    mallSimple.getId(),
                    mallSimple.getName());
            String url = customerServiceBaseUrl + customerParam;
            dto.setCustomerServiceUrl(url);
        }
        return dto;
    }

    /**
     * 菜单信息
     */
    @PostMapping("get/menu")
    public GetMenuResponse getMenu(HttpServletRequest httpRequest, @RequestBody GetMenuRequest request) throws Exception {
        var requestUrl = httpRequest.getRequestURL().toString();
        return menuService.getMenu(request, requestUrl);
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
        if (authConfig != null && authConfig.getHasAppointUser() != null && authConfig.getHasAppointUser().equals(1)) {
            var appointUserName = authConfig.getAppointUserName();
            if (StringUtils.isNotBlank(appointUserName)) {
                if (appointUserName.contains(user.getName())) {
                    return ModelConverter.toVo(authConfig, AuthConfigDTO.class);
                } else {
                    return null;
                }
            }
        }
        return ModelConverter.toVo(authConfig, AuthConfigDTO.class);
    }


    /**
     * 菜单信息[TEST]
     */
    @PostMapping("get/menu4")
    public GetMenu2Response getMenu4(HttpServletRequest httpRequest, @RequestBody GetMenu2Request request) throws Exception {
        var requestUrl = httpRequest.getRequestURL().toString();
        return menuService.getMenu4(request, requestUrl);
    }

    /**
     * 菜单信息
     */
    @PostMapping("get/menu2")
    public GetMenu2Response getMenu2(HttpServletRequest httpRequest, @RequestBody GetMenu2Request request) throws Exception {
        var requestUrl = httpRequest.getRequestURL().toString();
        return menu2Service.getMenu2(request, requestUrl);
    }

    /**
     * 从SysMenu获取与旧站点兼容的菜单。
     */
    @PostMapping("get/sysmenu")
    public GetSysMenuFrameResponse getSysMenu(@RequestBody GetSysMenuFrameRequest request) {
        return sysMenuFrameService.getSysMenuFrame(request);
    }

    /**
     * 菜单信息
     */
    @PostMapping("syncMenu")
    public void syncMenu(HttpServletRequest httpRequest, @RequestBody SyncMenu2Request request) throws Exception {
        var requestUrl = httpRequest.getRequestURL().toString();
        menu2Service.syncMenu(request, requestUrl);
    }
}
