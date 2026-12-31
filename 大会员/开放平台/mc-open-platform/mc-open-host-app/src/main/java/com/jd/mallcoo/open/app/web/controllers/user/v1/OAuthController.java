package com.jd.mallcoo.open.app.web.controllers.user.v1;

import com.jd.mallcoo.open.app.web.controllers.BaseController;
import com.jd.mallcoo.open.core.mongo.open.service.CmsUserService;
import com.jd.mallcoo.open.core.mongo.open.service.OAuthService;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Controller;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestParam;

import javax.servlet.http.HttpServletRequest;
import javax.servlet.http.HttpServletResponse;

/**
 * C端用户授权-V1版本
 *
 * @author zhangzhiheng19
 */
@Controller
@RequestMapping("User/OAuth/v1")
public class OAuthController extends BaseController {

    @Autowired
    private OAuthService oAuthService;

    @Autowired
    private CmsUserService cmsUserService;

    /**
     * 后台用户基础信息授权
     */
    @RequestMapping("/BaseInfo")
    public void baseInfo(@RequestParam(value = "AppID", required = false) String appId
            , @RequestParam(value = "PublicKey", required = false) String publicKey
            , @RequestParam(value = "CallbackUrl", required = false) String callbackUrl
            , HttpServletRequest request, HttpServletResponse response) throws Exception {

        var token = getTokenFromCookie(request);
        var mallId = getMallIdFromCookie(request);
        var url = oAuthService.oAuthBaseInfoForClientUser(appId, publicKey, callbackUrl, token, mallId);
        response.sendRedirect(url);
    }

    /**
     * 用户会员卡信息授权页面
     */
    @RequestMapping("/CardInfo")
    public void cardInfo(@RequestParam(value = "AppID", required = false) String appId
            , @RequestParam(value = "PublicKey", required = false) String publicKey
            , @RequestParam(value = "CallbackUrl", required = false) String callbackUrl
            , HttpServletRequest request, HttpServletResponse response) throws Exception {

        var token = getTokenFromCookie(request);
        var mallId = getMallIdFromCookie(request);
        var url = oAuthService.oAuthCardInfoForClientUser(appId, publicKey, callbackUrl, token, mallId);
        response.sendRedirect(url);
    }

}
