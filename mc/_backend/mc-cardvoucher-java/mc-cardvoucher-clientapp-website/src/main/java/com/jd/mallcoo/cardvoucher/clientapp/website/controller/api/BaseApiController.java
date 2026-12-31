package com.jd.mallcoo.cardvoucher.clientapp.website.controller.api;

import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * 接口基础控制器
 * 对应C#: Mc.CardVoucher.ClientApp.WebSite.Areas.API.Controllers.BaseApiController
 * 继承自 BasicApiController 提供基础API功能
 *
 * @author mallcoo
 */
//@RestController
//@RequestMapping("api/base-api/")
@Tag(name = "接口基础控制器", description = "接口基础控制器")
public class BaseApiController extends BasicApiController {

}
