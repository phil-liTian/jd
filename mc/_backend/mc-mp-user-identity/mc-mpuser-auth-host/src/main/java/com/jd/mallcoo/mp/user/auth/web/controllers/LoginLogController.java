package com.jd.mallcoo.mp.user.auth.web.controllers;

import com.jd.mallcoo.mp.user.contract.auth.GetLoginLogByMIdRequest;
import com.jd.mallcoo.mp.user.contract.auth.dto.LoginLogStaticDto;
import com.jd.mallcoo.mp.user.service.LoginLogService;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import java.util.List;

/**
 * 登录日志控制器
 *
 * @author damon
 * @date 2020-08-14
 */
@RestController
@RequestMapping("/loginLog")
public class LoginLogController {

    @Autowired
    private LoginLogService loginLogService;

    @PostMapping(value = "/getLoginLogStaticByMall")
    public List<LoginLogStaticDto> getLoginLogStaticByMall(@RequestBody GetLoginLogByMIdRequest request) {

        return loginLogService.getLoginLogStaticByMall(request);
    }

}
