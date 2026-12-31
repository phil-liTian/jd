package com.jdd.mallcoo.risk.control.mp.web.controller;

import com.jd.mallcoo.mp.user.auth.AuthHelper;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.mp.user.contract.dto.PermissionDTO;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jdd.mallcoo.crm.risk.control.mp.service.UserService;
import com.jdd.mallcoo.risk.control.common.annotations.Desensitized;
import com.jdd.mallcoo.risk.control.mp.contract.response.dto.UserSimple2DTO;
import com.jdd.mallcoo.risk.control.mp.web.core.Permission;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiImplicitParam;
import io.swagger.annotations.ApiImplicitParams;
import io.swagger.annotations.ApiOperation;
import org.hibernate.validator.constraints.Length;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestParam;
import org.springframework.web.bind.annotation.RestController;

import javax.servlet.http.HttpServletRequest;
import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-12-03
 */
@Api(tags = "用户")
@RestController
public class UserController {

    @Autowired
    private UserService userService;

    @GetMapping("/user/simple")
    @ApiOperation("按手机号查询用户简要信息")
    @ApiImplicitParams({
            @ApiImplicitParam(dataType = "query", name = "groupId", value = "集团Id", required = false),
            @ApiImplicitParam(dataType = "query", name = "projectId", value = "项目Id", required = false),
            @ApiImplicitParam(dataType = "query", name = "mobile", value = "手机号", required = true)
    })
    @CheckPermission
    @Desensitized
    public BizResult<UserSimple2DTO> getUserSimple(@RequestParam(required = false) Long groupId, Long projectId,
                                                   @RequestParam @Length(max = 20) String mobile) {
        return new BizResult<>(userService.getUserSimple(groupId, projectId, mobile));
    }

    /**
     * 按用户id查询用户简要信息。<br/>
     * 调整特殊名单时调用，不过数据脱敏。
     */
    @GetMapping("/user/simple/getbyuserid")
    @ApiOperation("按用户id查询用户简要信息")
    @ApiImplicitParams({
            @ApiImplicitParam(dataType = "query", name = "groupId", value = "集团Id", required = true),
            @ApiImplicitParam(dataType = "query", name = "projectId", value = "项目Id", required = false),
            @ApiImplicitParam(dataType = "query", name = "userId", value = "用户id", required = false),
            @ApiImplicitParam(dataType = "query", name = "mobile", value = "手机号码", required = false)
    })
    @CheckPermission(Permission.RISK_USER_RECORD_EDIT)
    public BizResult<UserSimple2DTO> getUserSimpleByUserId(@RequestParam Long groupId,
                                                           @RequestParam(required = false) Long projectId,
                                                           @RequestParam(required = false) Long userId,
                                                           @RequestParam(required = false) String mobile) {
        return new BizResult<>(userService.getUserSimple(groupId, projectId, userId, mobile));
    }

    /**
     * 按用户id查询用户简要信息。<br/>
     * 异常用户审核时调用，不过数据脱敏。
     */
    @GetMapping("/user/simple/getbyuserid2")
    @ApiOperation("按用户id查询用户简要信息")
    @ApiImplicitParams({
            @ApiImplicitParam(dataType = "query", name = "groupId", value = "集团Id", required = true),
            @ApiImplicitParam(dataType = "query", name = "projectId", value = "项目Id", required = false),
            @ApiImplicitParam(dataType = "query", name = "userId", value = "用户id", required = false),
            @ApiImplicitParam(dataType = "query", name = "mobile", value = "手机号码", required = false)
    })
    @CheckPermission(Permission.RISK_USER_AUDIT)
    public BizResult<UserSimple2DTO> getUserSimpleByUserId2(@RequestParam Long groupId,
                                                            @RequestParam(required = false) Long projectId,
                                                            @RequestParam(required = false) Long userId,
                                                            @RequestParam(required = false) String mobile) {
        return new BizResult<>(userService.getUserSimple(groupId, projectId, userId, mobile));
    }

    @PostMapping("/user/get")
    @ApiOperation("查询当前登录用户信息")
    @CheckPermission
    public CMSUserDTO getCurrentUser(HttpServletRequest request) {
        String token = AuthHelper.getToken(request);
        return userService.getCurrentUser(token);
    }

    @PostMapping("/user/getPermissions")
    @ApiOperation("查询当前登录用户权限列表")
    @CheckPermission
    public List<PermissionDTO> getPermissions(HttpServletRequest request) {
        String token = AuthHelper.getToken(request);
        return userService.getPermissions(token);
    }
}
