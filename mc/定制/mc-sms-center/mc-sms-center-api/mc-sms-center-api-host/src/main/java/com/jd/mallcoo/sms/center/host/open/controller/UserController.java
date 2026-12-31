package com.jd.mallcoo.sms.center.host.open.controller;

import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.*;
import com.jd.mallcoo.sms.center.common.Pager;
import com.jd.mallcoo.sms.center.api.contract.request.CreateUserRequest;
import com.jd.mallcoo.sms.center.api.contract.response.UserDTO;
import com.jd.mallcoo.sms.center.api.core.service.UserMongoService;
import com.jd.mallcoo.sms.center.api.core.service.UserMysqlService;

/**
 * @author mallcoo
 */
@RestController
@Api(tags = "用户")
@RequestMapping("user")
public class UserController {

    @Autowired
    private UserMysqlService userMysqlService;

    @Autowired
    private UserMongoService userMongoService;

    @PostMapping("/mysql/create")
    @ApiOperation("新建用户")
    public BizResult<?> create(@RequestBody @Validated CreateUserRequest request) {
        return userMysqlService.create(request);
    }

    @GetMapping("/mysql/query/name")
    @ApiOperation("按姓名查询用户")
    public BizResult<UserDTO> getByName(@RequestParam("name") String name) {
        return userMysqlService.getByName(name);
    }

    @PostMapping("/mongo/create")
    @ApiOperation("新建用户")
    public BizResult<?> create2Mongo(@RequestBody @Validated CreateUserRequest request) {
        return userMongoService.create(request);
    }

    @GetMapping("/mongo/query/name")
    @ApiOperation("按姓名查询用户")
    public BizResult<UserDTO> getByNameFromMongo(@RequestParam("name") String name) {
        return userMongoService.getByName(name);
    }

    @GetMapping("getPage")
    @ApiOperation("分页查询")
    public BizResult<Pager<UserDTO>> getPage() {
        return userMysqlService.getPage();
    }
}
