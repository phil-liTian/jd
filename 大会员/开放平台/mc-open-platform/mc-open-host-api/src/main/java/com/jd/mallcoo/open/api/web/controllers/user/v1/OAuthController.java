package com.jd.mallcoo.open.api.web.controllers.user.v1;

import com.jd.mallcoo.open.api.web.controllers.BaseController;
import com.jd.mallcoo.open.api.web.filters.OpenAuthCheck;
import com.jd.mallcoo.open.contract.openapi.GetUserByTicketRequest;
import com.jd.mallcoo.open.contract.openapi.res.entity.OpenApiResponse;
import com.jd.mallcoo.open.core.mongo.open.annotation.AddApiLogAspect;
import com.jd.mallcoo.open.core.mongo.open.service.OAuthService;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * @author fanweihua3
 */
@Api(tags = "C端用户授权登录相关接口")
@RestController
@RequestMapping("User/OAuth/V1")
public class OAuthController extends BaseController {

    @Autowired
    private OAuthService oAuthService;

    @ApiOperation("根据Ticket获取UserToken")
    @PostMapping("/GetToken/ByTicket")
    @OpenAuthCheck(clientName = "OpenApi")
    @AddApiLogAspect
    public OpenApiResponse getUserToken(@RequestBody @Validated GetUserByTicketRequest request) {

        var bizResult = oAuthService.getUserByTicket(request.getTicket());
        OpenApiResponse response = new OpenApiResponse(bizResult.getBizCode(), bizResult.getMsg(), bizResult.getData());
        return response;
    }

}
