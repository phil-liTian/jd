package com.jd.mallcoo.open.api.web.controllers.mp.v1;

import com.jd.mallcoo.open.api.web.controllers.BaseController;
import io.swagger.annotations.Api;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * 小程序用户控制器
 * 注：原C#代码中所有方法都已注释，此接口暂无实际功能
 */
@Api(tags = "小程序用户接口")
@RestController
@RequestMapping("MpUser/v1")
public class MpUserController extends BaseController {

    // 原C#代码中所有接口都已被注释，暂不实现
    // GetListByMallAsync - 通过商场查询所有用户
    // SearchUser - 模糊搜索用户
}
