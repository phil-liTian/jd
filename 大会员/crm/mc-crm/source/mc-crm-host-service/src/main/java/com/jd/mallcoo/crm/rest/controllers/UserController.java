package com.jd.mallcoo.crm.rest.controllers;

import com.jd.mallcoo.crm.contract.request.*;
import com.jd.mallcoo.crm.contract.response.dto.UserSimple2DTO;
import com.jd.mallcoo.crm.service.UserService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiImplicitParam;
import io.swagger.annotations.ApiImplicitParams;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.*;

import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-12-04
 */
@Api(tags = "用户")
@RestController
@Validated
public class UserController {

    @Autowired
    private UserService userService;

    @GetMapping("/user/simple/get")
    @ApiOperation("按手机号查询用户简要信息")
    @ApiImplicitParams({
            @ApiImplicitParam(dataType = "query", name = "groupId", value = "集团Id", required = true),
            @ApiImplicitParam(dataType = "query", name = "projectId", value = "项目Id", required = false),
            @ApiImplicitParam(dataType = "query", name = "mobile", value = "手机号", required = true)
    })
    public BizResult<UserSimple2DTO> getUserSimple(@RequestParam Long groupId, @RequestParam(required = false) Long projectId, @RequestParam String mobile) {
        UserSimple2DTO userSimple = userService.getSimple(groupId, projectId, mobile);
        return new BizResult<>(userSimple);
    }

    @GetMapping("/user/simple/getbyuserid")
    @ApiOperation("按手机号查询用户简要信息")
    @ApiImplicitParams({
            @ApiImplicitParam(dataType = "query", name = "userId", value = "用户id", required = true),
            @ApiImplicitParam(dataType = "query", name = "projectId", value = "项目Id", required = false)
    })
    public BizResult<UserSimple2DTO> getUserSimple(@RequestParam Long userId, @RequestParam(required = false) Long projectId) {
        UserSimple2DTO userSimple = userService.getSimple(userId, projectId);
        return new BizResult<>(userSimple);
    }

    @PostMapping("/user/simple/getbyuseridsmobilesList")
    @ApiOperation("根据userids和mobiles查询用户集合")
    public BizResult<List<UserSimple2DTO>> getUserSimpleList(@RequestBody UserSimpleListRequest request) {
        var userSimple = userService.getSimpleList(request.getUserId(), request.getMobiles(), request.getGroupId());
        return new BizResult<>(userSimple);
    }

    @PostMapping("/updateUserBlackWhite")
    @ApiOperation("标记用户为黑白名单")
    public BizResult updateUserBlackWhite(@RequestBody UserBlackWhiteRequest request) {
        userService.updateUserBlackWhite(request);
        return new BizResult();
    }

    @PostMapping("/updateUserBlackWhiteList")
    @ApiOperation("标记用户为黑白名单,List操作")
    public BizResult updateUserBlackWhiteList(@RequestBody UserBlackWhiteListRequest request) {
        userService.updateUserBlackWhiteList(request);
        return new BizResult();
    }

    @PostMapping("/activeProject")
    @ApiOperation("激活项目")
    public BizResult activeProject(@RequestBody ActiveProjectRequest request) {
        userService.activeProject(request);
        return new BizResult();
    }
    @PostMapping("/activeProjectList")
    @ApiOperation("激活项目-List操作")
    public BizResult activeProjectList(@RequestBody ActiveProjectListRequest request) {
        userService.activeProjectList(request);
        return new BizResult();
    }
}
