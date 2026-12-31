package com.jd.paas.custom.host.open.controller;

import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.paas.custom.api.contract.request.QueryVerifyPageConfigRequest;
import com.jd.paas.custom.api.contract.request.StudentVerifyRequest;
import com.jd.paas.custom.api.contract.response.VerifyPageConfigDTO;
import com.jd.paas.custom.api.contract.response.StudentVerifyResultDTO;
import com.jd.paas.custom.api.core.service.StudentService;
import com.jdd.mallcoo.user.login.AuthenticationModeEnum;
import com.jdd.mallcoo.user.login.UserLoginValidate;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

/**
 * @Author penghaiqing3
 * @Date 2025/3/7 10:54
 * @Desc 学生认证
 */
@RestController
@RequestMapping("student")
@Api(tags = "学生认证C端接口")
public class StudentController {
    @Autowired
    private StudentService studentService;

    @PostMapping("/verifyPageConfig")
    @ApiOperation("查询页面配置")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ON_DEMAND)
    public BizResult<VerifyPageConfigDTO> verifyPageConfig(@RequestBody QueryVerifyPageConfigRequest request) {
        return studentService.verifyPageConfig(request);
    }

    @PostMapping("/studentVerify")
    @ApiOperation("学生认证")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<StudentVerifyResultDTO> studentVerify(@RequestBody StudentVerifyRequest request) {
        return studentService.studentVerify(request);
    }
}
