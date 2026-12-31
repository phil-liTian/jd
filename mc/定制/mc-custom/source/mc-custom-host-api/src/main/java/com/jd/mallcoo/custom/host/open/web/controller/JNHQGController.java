package com.jd.mallcoo.custom.host.open.web.controller;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.core.service.custom.JNHQGService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jdd.mallcoo.user.login.AuthenticationModeEnum;
import com.jdd.mallcoo.user.login.UserLoginValidate;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestMethod;
import org.springframework.web.bind.annotation.RestController;

/**
 * @author liuxiaoqing45
 * @date 2024-09-19
 */
@RestController
@Api(tags = "江南环球港")
@RequestMapping("JNHQG")
public class JNHQGController extends BaseController{

    @Autowired
    private JNHQGService jnhqgService;
    @RequestMapping(value = "/GetPlateNoByDecrypt", method = RequestMethod.POST)
    @ApiOperation("获取最新绑定的车牌号并加密")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<String> getPlateNo(@RequestBody BaseMallIDRequest request){
        return jnhqgService.getPlateNo(request) ;
    }
}
