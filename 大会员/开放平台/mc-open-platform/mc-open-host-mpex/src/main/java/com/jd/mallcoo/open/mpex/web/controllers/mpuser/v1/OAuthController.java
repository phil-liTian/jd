package com.jd.mallcoo.open.mpex.web.controllers.mpuser.v1;

import com.jd.mallcoo.mp.user.auth.AuthHelper;
import com.jd.mallcoo.open.mpex.web.controllers.BaseController;
import org.springframework.stereotype.Controller;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestParam;

import javax.servlet.http.HttpServletRequest;
import javax.servlet.http.HttpServletResponse;

/**
 * @author fanweihua3
 */
@Controller
@RequestMapping("MpUser/OAuth/v1")
public class OAuthController extends BaseController {

    /**
     * 后台用户基础信息授权
     */
    @RequestMapping("/BaseInfo")
    public void baseInfo(@RequestParam(value = "AppID", required = false) String appId
            , @RequestParam(value = "PublicKey", required = false) String publicKey
            , @RequestParam(value = "CallbackUrl", required = false) String callbackUrl
            , HttpServletRequest request, HttpServletResponse response) throws Exception {

        var url = mpOAuthService.baseInfoV1(appId, publicKey, callbackUrl, AuthHelper.getToken(request));
        response.sendRedirect(url);
    }

    /**
     * 后台用户授权退出
     */
    @RequestMapping("/LogOut")
    public void logOut(@RequestParam(value = "AppID", required = false) String appId
            , @RequestParam(value = "PublicKey", required = false) String publicKey
            , @RequestParam(value = "CallbackUrl", required = false) String callbackUrl
            , HttpServletRequest request, HttpServletResponse response) throws Exception {


        var url = mpOAuthService.logOutV1(appId, publicKey, callbackUrl, AuthHelper.getToken(request));
        response.sendRedirect(url);
    }

}
