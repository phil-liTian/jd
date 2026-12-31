package com.jd.mallcoo.custom.host.open.web.controller;

import com.jd.mallcoo.custom.core.service.custom.UserService;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * @author liuxiaoqing45
 * @date 2023-03-01
 */
@RestController
@RequestMapping("User")
public class UserController extends BaseController {
    @Autowired
    private UserService userService;
}
