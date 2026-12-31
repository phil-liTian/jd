package com.abin.mallchat.common.user.controller;

import com.abin.mallchat.common.common.domain.vo.response.ApiResult;
import com.abin.mallchat.common.common.utils.RequestHolder;
import com.abin.mallchat.common.user.domain.vo.response.user.UserInfoResp;
import com.abin.mallchat.common.user.service.LoginService;
import com.abin.mallchat.common.user.service.UserService;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.context.annotation.Profile;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestParam;
import org.springframework.web.bind.annotation.RestController;

import java.util.HashMap;
import java.util.Map;

@Profile({"test", "dev"})
@RestController
@RequestMapping("/capi/mock/public")
@Api(tags = "本地开发-mock 登录")
public class MockLoginController {

    @Autowired
    private LoginService loginService;
    @Autowired
    private UserService userService;

    @GetMapping("/login")
    @ApiOperation("跳过微信扫码,直接用 uid 换 token(仅 test/dev profile)")
    public ApiResult<Map<String, Object>> mockLogin(@RequestParam(defaultValue = "10001") Long uid) {
        String token = loginService.login(uid);
        UserInfoResp info = userService.getUserInfo(uid);
        Map<String, Object> data = new HashMap<>();
        data.put("token", token);
        data.put("uid", uid);
        data.put("name", info.getName());
        data.put("avatar", info.getAvatar());
        return ApiResult.success(data);
    }
}
